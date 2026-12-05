using System;
using System.Threading;
using System.Threading.Tasks;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services
{
    /// <summary>
    /// Asenkron web API çeviri servisi sözleşmesi.
    /// </summary>
    public interface ICeviriServisi : IDisposable
    {
        bool CevrimdisiTestModu { get; set; }
        Task<CeviriSonucu> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu, CancellationToken cancellationToken = default);
    }
}
