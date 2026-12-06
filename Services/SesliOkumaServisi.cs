using System;
using System.Globalization;
using System.Linq;
using System.Speech.Synthesis;

namespace YMH219_Translator.Services
{
    /// <summary>
    /// Windows SAPI (System.Speech) üzerinden çevrilen metni asenkron sesli okutan servis.
    /// </summary>
    public sealed class SesliOkumaServisi : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private readonly bool _available;

        public bool Hazir => _available;
        public bool OkuyorMu => _available && _synthesizer.State == SynthesizerState.Speaking;

        public event EventHandler OkumaTamamlandi;

        public SesliOkumaServisi()
        {
            try
            {
                _synthesizer = new SpeechSynthesizer();
                _synthesizer.SetOutputToDefaultAudioDevice();
                _synthesizer.Rate = 0;
                _synthesizer.Volume = 100;
                _synthesizer.SpeakCompleted += (_, __) => OkumaTamamlandi?.Invoke(this, EventArgs.Empty);
                _available = true;
            }
            catch
            {
                _available = false;
            }
        }

        public string SesliOku(string metin, string kulturKodu)
        {
            if (!_available)
                throw new InvalidOperationException("Sistemde kullanılabilir bir sesli okuma (SAPI) motoru bulunamadı.");

            if (string.IsNullOrWhiteSpace(metin))
                throw new InvalidOperationException("Sesli okunacak bir metin bulunmuyor.");

            _synthesizer.SpeakAsyncCancelAll();

            string secilenSes = VarsayilanSesiSec(kulturKodu);
            _synthesizer.SpeakAsync(metin.Trim());
            return secilenSes;
        }

        public void Durdur()
        {
            if (_available)
                _synthesizer.SpeakAsyncCancelAll();
        }

        private string VarsayilanSesiSec(string kulturKodu)
        {
            try
            {
                var kuruluSesler = _synthesizer.GetInstalledVoices()
                    .Where(v => v.Enabled)
                    .ToList();

                if (kuruluSesler.Count == 0)
                    return "Sistem Varsayılanı";

                string kisaDil = (kulturKodu ?? "en-US").Split('-')[0];

                var tamEslesme = kuruluSesler.FirstOrDefault(v =>
                    string.Equals(v.VoiceInfo.Culture.Name, kulturKodu, StringComparison.OrdinalIgnoreCase));
                if (tamEslesme != null)
                {
                    _synthesizer.SelectVoice(tamEslesme.VoiceInfo.Name);
                    return tamEslesme.VoiceInfo.Name;
                }

                var dilEslesmesi = kuruluSesler.FirstOrDefault(v =>
                    string.Equals(v.VoiceInfo.Culture.TwoLetterISOLanguageName, kisaDil, StringComparison.OrdinalIgnoreCase));
                if (dilEslesmesi != null)
                {
                    _synthesizer.SelectVoice(dilEslesmesi.VoiceInfo.Name);
                    return dilEslesmesi.VoiceInfo.Name;
                }

                _synthesizer.SelectVoice(kuruluSesler[0].VoiceInfo.Name);
                return kuruluSesler[0].VoiceInfo.Name;
            }
            catch
            {
                return "Sistem Varsayılanı";
            }
        }

        public void Dispose()
        {
            if (_available)
            {
                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.Dispose();
            }
        }
    }
}
