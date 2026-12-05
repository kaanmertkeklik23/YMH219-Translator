using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using YMH219_Translator.Exceptions;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services
{
    /// <summary>
    /// MyMemory ücretsiz REST API üzerinden HttpClient + async/await + System.Text.Json
    /// kullanarak çok dilli çeviri ve sözlük eşleşmeleri sağlayan servis sınıfı.
    /// API anahtarı gerektirmez.
    /// </summary>
    public sealed class CeviriServisi : ICeviriServisi
    {
        private const string BaseEndpoint = "https://api.mymemory.translated.net/get";
        private const int MaksimumKarakter = 500;

        private readonly HttpClient _httpClient;
        private readonly bool _ownsHttpClient;

        public bool CevrimdisiTestModu { get; set; }

        public CeviriServisi(HttpClient httpClient = null)
        {
            if (httpClient != null)
            {
                _httpClient = httpClient;
                _ownsHttpClient = false;
            }
            else
            {
                _httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(12)
                };
                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0 (.NET 10 WinForms)");
                _ownsHttpClient = true;
            }
        }

        public async Task<CeviriSonucu> CevirAsync(
            string metin,
            string kaynakDilKodu,
            string hedefDilKodu,
            CancellationToken cancellationToken = default)
        {
            string temizMetin = (metin ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(temizMetin))
                throw new GecersizGirdiException("Çeviri yapmak için lütfen bir metin girin.");

            if (temizMetin.Length > MaksimumKarakter)
                throw new GecersizGirdiException($"Ücretsiz API tek seferde en fazla {MaksimumKarakter} karakter destekler (girilen: {temizMetin.Length}).");

            if (string.Equals(kaynakDilKodu, hedefDilKodu, StringComparison.OrdinalIgnoreCase))
                throw new GecersizGirdiException("Kaynak dil ile hedef dil aynı olamaz. Lütfen farklı bir hedef dil seçin.");

            if (CevrimdisiTestModu)
            {
                await Task.Delay(180, cancellationToken).ConfigureAwait(false);
                throw new AgBaglantiHatasiException(
                    "İnternet bağlantısı kurulamadı (Çevrimdışı). Lütfen ağ bağlantınızı kontrol edip tekrar deneyin.");
            }

            var sw = Stopwatch.StartNew();
            string encodedQuery = Uri.EscapeDataString(temizMetin);
            string encodedPair = Uri.EscapeDataString($"{kaynakDilKodu}|{hedefDilKodu}");
            string requestUrl = $"{BaseEndpoint}?q={encodedQuery}&langpair={encodedPair}";

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(requestUrl, cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                string detay = ex.InnerException is SocketException
                    ? "Sunucuya ulaşılamıyor (DNS/Ağ bağlantısı yok)."
                    : "Çeviri sunucusuna bağlanılamadı.";
                throw new AgBaglantiHatasiException(
                    $"{detay} İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new AgBaglantiHatasiException(
                    "Çeviri sunucusu zaman aşımına uğradı (12 sn). İnternet bağlantınızı kontrol edin.", ex);
            }

            using (response)
            {
                string rawJson = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    int code = (int)response.StatusCode;
                    string msg = code == 429
                        ? "Günlük ücretsiz API istek limiti aşıldı (HTTP 429). Bir süre sonra tekrar deneyin."
                        : $"Çeviri servisi hata döndürdü (HTTP {code}).";
                    throw new CeviriApiHatasiException(msg, code);
                }

                JsonDocument doc;
                try
                {
                    doc = JsonDocument.Parse(rawJson);
                }
                catch (JsonException ex)
                {
                    throw new CeviriApiHatasiException("API yanıtı geçerli JSON formatında çözümlenemedi.", (int)response.StatusCode, ex);
                }

                using (doc)
                {
                    JsonElement root = doc.RootElement;
                    if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("responseData", out JsonElement respData) || respData.ValueKind != JsonValueKind.Object)
                        throw new CeviriApiHatasiException("Çeviri servisinden boş veya beklenmeyen yanıt döndü.", (int)response.StatusCode);

                    if (root.TryGetProperty("quotaFinished", out JsonElement quotaEl) && quotaEl.ValueKind == JsonValueKind.True)
                        throw new CeviriApiHatasiException("MyMemory günlük ücretsiz kota doldu.", 429);

                    int apiStatus = root.TryGetProperty("responseStatus", out JsonElement statusEl) ? ReadIntSafe(statusEl, 200) : 200;
                    if (apiStatus != 200 && apiStatus != 0)
                    {
                        string reason = root.TryGetProperty("responseDetails", out JsonElement detEl)
                            ? ReadStringSafe(detEl)
                            : $"API durum kodu: {apiStatus}";
                        throw new CeviriApiHatasiException($"Çeviri gerçekleştirilemedi: {reason}", apiStatus);
                    }

                    sw.Stop();

                    string rawTranslated = respData.TryGetProperty("translatedText", out JsonElement trEl) ? ReadStringSafe(trEl) : string.Empty;
                    string cevrilen = WebUtility.HtmlDecode(rawTranslated).Trim();
                    double skor = respData.TryGetProperty("match", out JsonElement mEl) ? Math.Clamp(ReadDoubleSafe(mEl, 0.85), 0.0, 1.0) : 0.85;

                    var alternatifler = BuildAlternatives(root, cevrilen);

                    return new CeviriSonucu
                    {
                        KaynakMetin = temizMetin,
                        CevrilenMetin = cevrilen,
                        KaynakDilKodu = kaynakDilKodu,
                        HedefDilKodu = hedefDilKodu,
                        GuvenSkoru = skor,
                        GecikmeMs = Math.Max(1, sw.ElapsedMilliseconds),
                        Saglayici = "MyMemory REST API (Ücretsiz)",
                        Zaman = DateTime.Now,
                        Alternatifler = alternatifler
                    };
                }
            }
        }

        private static int ReadIntSafe(JsonElement el, int fallback)
        {
            if (el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out int n)) return n;
            if (el.ValueKind == JsonValueKind.String && int.TryParse(el.GetString(), out int s)) return s;
            return fallback;
        }

        private static double ReadDoubleSafe(JsonElement el, double fallback)
        {
            if (el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out double d)) return d;
            if (el.ValueKind == JsonValueKind.String &&
                double.TryParse(el.GetString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double s))
                return s;
            return fallback;
        }

        private static string ReadStringSafe(JsonElement el)
        {
            return el.ValueKind switch
            {
                JsonValueKind.String => el.GetString() ?? string.Empty,
                JsonValueKind.Number => el.GetRawText(),
                _ => string.Empty
            };
        }

        private static List<AlternatifCeviri> BuildAlternatives(JsonElement root, string anaCeviri)
        {
            var rawList = new List<AlternatifCeviri>();
            if (!root.TryGetProperty("matches", out JsonElement matchesEl) || matchesEl.ValueKind != JsonValueKind.Array)
                return rawList;

            foreach (JsonElement item in matchesEl.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) continue;

                string tr = item.TryGetProperty("translation", out JsonElement trEl) ? WebUtility.HtmlDecode(ReadStringSafe(trEl)).Trim() : string.Empty;
                string seg = item.TryGetProperty("segment", out JsonElement segEl) ? WebUtility.HtmlDecode(ReadStringSafe(segEl)).Trim() : string.Empty;
                double match = item.TryGetProperty("match", out JsonElement mEl) ? Math.Clamp(ReadDoubleSafe(mEl, 0.70), 0.0, 1.0) : 0.70;
                string subject = item.TryGetProperty("subject", out JsonElement subEl) ? ReadStringSafe(subEl).Trim() : string.Empty;
                string createdBy = item.TryGetProperty("created-by", out JsonElement cbEl) ? ReadStringSafe(cbEl).Trim() : string.Empty;

                if (string.IsNullOrWhiteSpace(tr)) continue;

                string kaynakTur = (!string.IsNullOrWhiteSpace(subject) && !string.Equals(subject, "All", StringComparison.OrdinalIgnoreCase))
                    ? subject
                    : (!string.IsNullOrWhiteSpace(createdBy) ? createdBy : "Genel Sözlük");

                rawList.Add(new AlternatifCeviri
                {
                    KaynakIfade = seg,
                    CeviriMetni = tr,
                    EslesmeOrani = match,
                    KaynakTur = kaynakTur
                });
            }

            var result = new List<AlternatifCeviri>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var alt in rawList.OrderByDescending(x => x.EslesmeOrani))
            {
                if (!seen.Add(alt.CeviriMetni)) continue;
                result.Add(alt);
                if (result.Count >= 6) break;
            }

            return result;
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
                _httpClient.Dispose();
        }
    }
}
