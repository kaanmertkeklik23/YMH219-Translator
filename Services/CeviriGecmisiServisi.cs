using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services
{
    /// <summary>
    /// Çeviri geçmişini bellekte tutan, yerel JSON dosyasında saklayan ve TXT/CSV/JSON dışa aktarım yapan servis.
    /// </summary>
    public sealed class CeviriGecmisiServisi
    {
        private readonly string _storagePath;
        private readonly List<CeviriKaydi> _kayitlar = new List<CeviriKaydi>();

        public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar.AsReadOnly();

        public CeviriGecmisiServisi(string storagePath)
        {
            _storagePath = storagePath;
            Yukle();
        }

        public CeviriKaydi Ekle(CeviriSonucu sonuc)
        {
            if (sonuc == null) throw new ArgumentNullException(nameof(sonuc));

            var kayit = new CeviriKaydi
            {
                KaynakDilKodu = sonuc.KaynakDilKodu,
                HedefDilKodu = sonuc.HedefDilKodu,
                KaynakMetin = sonuc.KaynakMetin,
                CevrilenMetin = sonuc.CevrilenMetin,
                GuvenSkoru = sonuc.GuvenSkoru,
                GecikmeMs = sonuc.GecikmeMs,
                Zaman = sonuc.Zaman,
                Alternatifler = sonuc.Alternatifler ?? new List<AlternatifCeviri>()
            };

            _kayitlar.Insert(0, kayit);
            if (_kayitlar.Count > 200)
                _kayitlar.RemoveAt(_kayitlar.Count - 1);

            KaydetSessiz();
            return kayit;
        }

        public void Temizle()
        {
            _kayitlar.Clear();
            KaydetSessiz();
        }

        public bool FavoriDegistir(Guid id)
        {
            var kayit = _kayitlar.FirstOrDefault(k => k.Id == id);
            if (kayit == null) return false;
            kayit.Favori = !kayit.Favori;
            KaydetSessiz();
            return kayit.Favori;
        }

        public int FavoriSayisi => _kayitlar.Count(k => k.Favori);

        public void DisaAktarTxt(string dosyaYolu)
        {
            if (_kayitlar.Count == 0)
                throw new InvalidOperationException("Dışa aktarılacak çeviri geçmişi bulunmuyor.");

            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("  YMH219-Translator — Çeviri Geçmişi Raporu");
            sb.AppendLine($"  Oluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss} | Toplam: {_kayitlar.Count}");
            sb.AppendLine("============================================================");
            sb.AppendLine();

            foreach (var k in _kayitlar)
            {
                sb.AppendLine($"[{k.Zaman:dd.MM.yyyy HH:mm:ss}] {k.DilCiftiEtiketi} (Eşleşme: %{k.GuvenSkoru * 100:F0} · {k.GecikmeMs} ms)");
                sb.AppendLine($"  Kaynak : {k.KaynakMetin}");
                sb.AppendLine($"  Çeviri : {k.CevrilenMetin}");
                sb.AppendLine("------------------------------------------------------------");
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(true));
        }

        public void DisaAktarCsv(string dosyaYolu)
        {
            if (_kayitlar.Count == 0)
                throw new InvalidOperationException("Dışa aktarılacak çeviri geçmişi bulunmuyor.");

            var sb = new StringBuilder();
            sb.AppendLine("Zaman;KaynakDil;HedefDil;KaynakMetin;CevrilenMetin;EslesmeYuzde;GecikmeMs");

            foreach (var k in _kayitlar)
            {
                string src = (k.KaynakMetin ?? string.Empty).Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ");
                string dst = (k.CevrilenMetin ?? string.Empty).Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ");
                sb.AppendLine(
                    $"{k.Zaman:yyyy-MM-dd HH:mm:ss};{k.KaynakDilKodu};{k.HedefDilKodu};\"{src}\";\"{dst}\";{(k.GuvenSkoru * 100).ToString("F1", CultureInfo.InvariantCulture)};{k.GecikmeMs}");
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(true));
        }

        public void DisaAktarJson(string dosyaYolu)
        {
            if (_kayitlar.Count == 0)
                throw new InvalidOperationException("Dışa aktarılacak çeviri geçmişi bulunmuyor.");

            string json = JsonSerializer.Serialize(_kayitlar, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dosyaYolu, json, new UTF8Encoding(false));
        }

        private void Yukle()
        {
            if (string.IsNullOrWhiteSpace(_storagePath) || !File.Exists(_storagePath))
                return;

            try
            {
                string json = File.ReadAllText(_storagePath, Encoding.UTF8);
                var items = JsonSerializer.Deserialize<List<CeviriKaydi>>(json);
                if (items != null)
                {
                    _kayitlar.Clear();
                    _kayitlar.AddRange(items);
                }
            }
            catch
            {
                // Bozuk yerel geçmiş dosyası uygulamanın açılışını engellememeli
            }
        }

        private void KaydetSessiz()
        {
            if (string.IsNullOrWhiteSpace(_storagePath))
                return;

            try
            {
                string json = JsonSerializer.Serialize(_kayitlar, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_storagePath, json, new UTF8Encoding(false));
            }
            catch
            {
                // Yazma izni yoksa sessizce devam et
            }
        }
    }
}
