# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında **C# / .NET 10 (Windows Forms)**, `HttpClient`, `async/await` ve `System.Text.Json` kullanılarak geliştirilen asenkron çok dilli sözlük ve çeviri uygulamasıdır.

Uygulama, ücretsiz ve API anahtarı gerektirmeyen **MyMemory Translation REST API** servisine asenkron istek gönderir; arayüzü bloklamadan çeviri metnini ve alternatif sözlük eşleşmelerini JSON yanıtından çözümler, çeviri geçmişini yönetir ve çevrilen metni Windows SAPI (`System.Speech`) üzerinden sesli okutur.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
|---|---|
| **Adı Soyadı** | Kaan Mert KEKLİK |
| **Öğrenci Numarası** | 250541053 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Depo Adı** | `YMH219-Translator` |

---

## Kullanılan Teknoloji, API ve NuGet Paketleri

- **Programlama Dili & Platform:** C# 13 · .NET 10 (`net10.0-windows`) · Windows Forms
- **Ağ & Asenkron Programlama:** `System.Net.Http.HttpClient`, `async / await`, `CancellationTokenSource`
- **JSON Çözümleme:** `System.Text.Json` (güçlü tipli DTO sınıfları ile yanıt ve sözlük eşleşmesi çözümleme)
- **Çeviri Web Servisi (API Tercihi):** **MyMemory Translation API** (`https://api.mymemory.translated.net/get`) — ücretsizdir ve **API anahtarı gerektirmez**. Kaynak kod içerisinde hiçbir gizli anahtar bulunmaz; olası yerel yapılandırma dosyaları (`appsettings.local.json`, `.env`, `*.key`) `.gitignore` ile hariç tutulmuştur.
- **NuGet Paketi:** `System.Speech` (`v9.0.0`) — çevrilen metnin ve kaynak metnin sesli okutulması (Text-to-Speech)
- **Arayüz Mimarisi:** Dil öğrenmeye odaklı sıcak pastel tema, yumuşak 3D butonlar, vektörel konuşma balonu maskotu ve `Candara` + `Segoe UI Variable Text` tipografisiyle özel GDI+ bileşenleri (`UI/EliteUi.cs`)

---

## Uygulamanın Temel Özellikleri

- **12 Hazır Dil ve Hızlı Dil Çifti Seçimi:** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca, Korece, Çince, Portekizce desteklenir. Özel açılır dil menüsü (`EliteSelect`), tek tıkla dil takası (`⇄`) ve hazır kısayol butonları (`TR → EN`, `EN → TR`, `TR → DE`, `TR → FR`, `TR → ES`) içerir.
- **Asenkron API İsteği (Donmayan Arayüz):** `CeviriServisi.CevirAsync(...)` metodu tüm ağ ve JSON işlemlerini `async/await` ile arka planda yürütür; işlem sırasında arayüz tamamen duyarlı kalır.
- **Sözlük & Alternatif Çeviri Eşleşmeleri:** MyMemory API yanıtındaki `matches` dizisi çözümlenerek alternatif çeviriler ve eşleşme yüzdeleri listelenir; bir alternatife tıklandığında çeviri alanına uygulanır.
- **Dil Öğrenme Pratiği & Yıldızlı Kelime Defteri:** Tek tıkla denenebilen hazır pratik ifadeleri, beğenilen çevirileri yıldızlayarak (`★`) kelime defterinde öne çıkarma ve öğrenme sayacı rozetleri içerir.
- **Çeviri Geçmişi ve Dosyaya Kaydetme:** Yapılan her çeviri zaman damgası, dil çifti ve API gecikme süresiyle geçmiş listesine eklenir, satıra tıklandığında ekrana geri yüklenir ve **TXT / CSV / JSON** formatlarında dışa aktarılabilir.
- **Sesli Okuma (Text-to-Speech):** `SesliOkumaServisi` (`System.Speech`) ile hem çeviri sonucu hem de kaynak metin hedef dil kültürüne uygun sesle asenkron olarak sesli okunabilir ve istenildiğinde durdurulabilir.
- **Çevrimdışı & Ağ Hatası Yönetimi:** `CeviriServisi` katmanında `GecersizGirdiException`, `AgBaglantiHatasiException` ve `CeviriApiHatasiException` özel istisnaları fırlatılır; internet bağlantısı yokken veya sunucu zaman aşımında uygulama kapanmadan kullanıcıya anlaşılır bir hata uyarısı (`EliteAlertBanner`) gösterir.

---

## Proje Klasör ve Sınıf Yapısı

```text
YMH219-Translator/
├── Exceptions/
│   └── CeviriExceptions.cs        # Özel alan istisnaları (GecersizGirdi, AgBaglantiHatasi, CeviriApiHatasi)
├── Models/
│   └── CeviriModels.cs            # DilSecenegi, DilKatalogu, CeviriSonucu, CeviriKaydi ve MyMemory JSON DTO'ları
├── Services/
│   ├── ICeviriServisi.cs          # Asenkron çeviri servisi arayüzü
│   ├── CeviriServisi.cs           # HttpClient + System.Text.Json + MyMemory API istemcisi
│   ├── CeviriGecmisiServisi.cs    # Çeviri geçmişi yönetimi ve TXT/CSV/JSON dışa aktarım
│   └── SesliOkumaServisi.cs       # System.Speech (SAPI) sesli okuma servisi
├── UI/
│   └── EliteUi.cs                 # Koyu tema özel GDI+ kontrolleri (EliteSelect, EliteVirtualList, EliteAlertBanner)
├── screenshots/                   # Uygulama ekran görüntüleri
├── MainForm.cs                    # Ana Windows Forms arayüzü
├── Program.cs                     # Giriş noktası
└── YMH219-Translator.csproj
```

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 / 11 ve aktif internet bağlantısı
- [.NET 10 SDK](https://dotnet.microsoft.com/download) veya Visual Studio 2026

### Çalıştırma

```bash
# 1. Depoyu klonlayın
git clone https://github.com/kaanmertkeklik23/YMH219-Translator.git
cd YMH219-Translator

# 2. NuGet paketlerini geri yükleyin
dotnet restore

# 3. Uygulamayı derleyin ve çalıştırın
dotnet run
```

---

## Ekran Görüntüleri

### 1. Canlı API Çevirisi (`TR → EN`) ve Sözlük Alternatifleri
![Canlı TR-EN Çeviri ve Sözlük Eşleşmeleri](screenshots/ekran1.png)

### 2. Çoklu Dil Çevirisi (`EN → TR`) ve Çeviri Geçmişi Listesi
![Çoklu Dil Çeviri Geçmişi](screenshots/ekran2.png)

### 3. Çevrimdışı / Ağ Bağlantısı Hatası Yönetimi
![Çevrimdışı Ağ Hatası Yönetimi](screenshots/ekran3.png)

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- **MyMemory Ücretsiz Kota ve Karakter Sınırı:** Anonim (anahtarsız) kullanımda tek istekte en fazla **500 karakter** ve günlük adil kullanım kotası bulunur; kota dolduğunda uygulama HTTP 429 hatasını yakalayarak kullanıcıyı bilgilendirir.
- **Sesli Okuma Dilleri:** `System.Speech` (Windows SAPI) yalnızca işletim sisteminde kurulu dil ses paketleriyle telaffuz yapabilir; hedef dilin ses paketi sistemde yoksa varsayılan Windows sesine zarifçe geri dönüş yapılır.
- **Geliştirme Önerisi:** `ICeviriServisi` arayüzü sayesinde ileride DeepL veya Google Cloud Translation sağlayıcıları mevcut arayüz kodu değiştirilmeden sisteme eklenebilir.
