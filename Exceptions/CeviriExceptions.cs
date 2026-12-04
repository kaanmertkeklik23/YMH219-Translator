using System;

namespace YMH219_Translator.Exceptions
{
    /// <summary>
    /// Çeviri uygulamasındaki tüm alan (domain) istisnalarının temel sınıfı.
    /// </summary>
    public class CeviriException : Exception
    {
        public string HataKodu { get; }

        public CeviriException(string hataKodu, string mesaj, Exception innerException = null)
            : base(mesaj, innerException)
        {
            HataKodu = hataKodu;
        }
    }

    /// <summary>
    /// Kullanıcı geçersiz veya boş metin ya da aynı kaynak/hedef dil seçtiğinde fırlatılır.
    /// </summary>
    public class GecersizGirdiException : CeviriException
    {
        public GecersizGirdiException(string mesaj)
            : base("ERR_INVALID_INPUT", mesaj) { }
    }

    /// <summary>
    /// İnternet bağlantısı yokken veya DNS/ağ zaman aşımı oluştuğunda fırlatılır.
    /// </summary>
    public class AgBaglantiHatasiException : CeviriException
    {
        public AgBaglantiHatasiException(string mesaj, Exception innerException = null)
            : base("ERR_NETWORK_OFFLINE", mesaj, innerException) { }
    }

    /// <summary>
    /// Çeviri API'si hata kodu döndürdüğünde veya beklenmeyen JSON ürettiğinde fırlatılır.
    /// </summary>
    public class CeviriApiHatasiException : CeviriException
    {
        public int? HttpStatusCode { get; }

        public CeviriApiHatasiException(string mesaj, int? statusCode = null, Exception innerException = null)
            : base("ERR_API_RESPONSE", mesaj, innerException)
        {
            HttpStatusCode = statusCode;
        }
    }
}
