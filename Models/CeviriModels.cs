using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace YMH219_Translator.Models
{
    public sealed class DilSecenegi
    {
        public string Kod { get; }
        public string Ad { get; }
        public string KulturKodu { get; }
        public string KisaEtiket { get; }

        public DilSecenegi(string kod, string ad, string kulturKodu, string kisaEtiket)
        {
            Kod = kod;
            Ad = ad;
            KulturKodu = kulturKodu;
            KisaEtiket = kisaEtiket;
        }

        public override string ToString() => $"{KisaEtiket} · {Ad}";
    }

    public static class DilKatalogu
    {
        public static readonly IReadOnlyList<DilSecenegi> Diller = new List<DilSecenegi>
        {
            new DilSecenegi("tr", "Türkçe", "tr-TR", "TR"),
            new DilSecenegi("en", "İngilizce", "en-US", "EN"),
            new DilSecenegi("de", "Almanca", "de-DE", "DE"),
            new DilSecenegi("fr", "Fransızca", "fr-FR", "FR"),
            new DilSecenegi("es", "İspanyolca", "es-ES", "ES"),
            new DilSecenegi("it", "İtalyanca", "it-IT", "IT"),
            new DilSecenegi("ru", "Rusça", "ru-RU", "RU"),
            new DilSecenegi("ar", "Arapça", "ar-SA", "AR"),
            new DilSecenegi("ja", "Japonca", "ja-JP", "JA"),
            new DilSecenegi("ko", "Korece", "ko-KR", "KO"),
            new DilSecenegi("zh-CN", "Çince", "zh-CN", "ZH"),
            new DilSecenegi("pt", "Portekizce", "pt-PT", "PT")
        };

        public static DilSecenegi Bul(string kod)
        {
            foreach (var d in Diller)
            {
                if (string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase))
                    return d;
            }
            return Diller[0];
        }
    }

    public sealed class AlternatifCeviri
    {
        public string KaynakIfade { get; set; } = string.Empty;
        public string CeviriMetni { get; set; } = string.Empty;
        public double EslesmeOrani { get; set; }
        public string KaynakTur { get; set; } = string.Empty;
    }

    public sealed class CeviriSonucu
    {
        public string KaynakMetin { get; set; } = string.Empty;
        public string CevrilenMetin { get; set; } = string.Empty;
        public string KaynakDilKodu { get; set; } = "tr";
        public string HedefDilKodu { get; set; } = "en";
        public double GuvenSkoru { get; set; }
        public long GecikmeMs { get; set; }
        public string Saglayici { get; set; } = "MyMemory REST API";
        public DateTime Zaman { get; set; } = DateTime.Now;
        public List<AlternatifCeviri> Alternatifler { get; set; } = new List<AlternatifCeviri>();
    }

    public sealed class CeviriKaydi
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string KaynakDilKodu { get; set; } = string.Empty;
        public string HedefDilKodu { get; set; } = string.Empty;
        public string KaynakMetin { get; set; } = string.Empty;
        public string CevrilenMetin { get; set; } = string.Empty;
        public double GuvenSkoru { get; set; }
        public long GecikmeMs { get; set; }
        public DateTime Zaman { get; set; } = DateTime.Now;
        public bool Favori { get; set; }
        public List<AlternatifCeviri> Alternatifler { get; set; } = new List<AlternatifCeviri>();

        public string DilCiftiEtiketi => $"{DilKatalogu.Bul(KaynakDilKodu).KisaEtiket} → {DilKatalogu.Bul(HedefDilKodu).KisaEtiket}";
    }

    // --- MyMemory REST API JSON DTO Sınıfları (System.Text.Json) ---

    internal sealed class MyMemoryResponseDto
    {
        [JsonPropertyName("responseData")]
        public MyMemoryResponseDataDto ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public System.Text.Json.JsonElement ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string ResponseDetails { get; set; }

        [JsonPropertyName("quotaFinished")]
        public bool? QuotaFinished { get; set; }

        [JsonPropertyName("matches")]
        public List<MyMemoryMatchDto> Matches { get; set; }
    }

    internal sealed class MyMemoryResponseDataDto
    {
        [JsonPropertyName("translatedText")]
        public string TranslatedText { get; set; }

        [JsonPropertyName("match")]
        public double? Match { get; set; }
    }

    internal sealed class MyMemoryMatchDto
    {
        [JsonPropertyName("segment")]
        public string Segment { get; set; }

        [JsonPropertyName("translation")]
        public string Translation { get; set; }

        [JsonPropertyName("match")]
        public double? Match { get; set; }

        [JsonPropertyName("created-by")]
        public string CreatedBy { get; set; }

        [JsonPropertyName("subject")]
        public string Subject { get; set; }
    }
}
