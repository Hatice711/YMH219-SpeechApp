# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms ile geliştirilmiş, ses ile metin arasında çift yönlü dönüşüm yapan bir masaüstü uygulamasıdır. Kullanıcı yazdığı metni sesli okutabilir ve mikrofondan alınan konuşmayı metne dönüştürebilir.

## Geliştirici
- **Ad Soyad:** Hatice Kırmızıgül
- **Öğrenci No:** 250541102

## Kullanılan Teknolojiler
- C#
- .NET 10 (Windows Forms)
- **NuGet paketi:** [System.Speech](https://www.nuget.org/packages/System.Speech) (Microsoft)
  - `System.Speech.Synthesis.SpeechSynthesizer` → metni sese çevirme
  - `System.Speech.Recognition.SpeechRecognitionEngine` → sesi metne çevirme
- `StreamWriter` ile dosya işlemleri
- Visual Studio

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   `git clone https://github.com/Hatice711/YMH219-SpeechApp.git`
2. `SpeechApp.slnx` dosyasını Visual Studio ile açın. System.Speech paketi ilk derlemede otomatik olarak geri yüklenir.
3. **F5** tuşuna basarak projeyi çalıştırın.
4. Konuşma tanıma için bilgisayarda çalışan bir mikrofon bulunmalı ve **Windows Ayarları > Gizlilik ve güvenlik > Mikrofon** bölümünde masaüstü uygulamalarının mikrofona erişimine izin verilmiş olmalıdır.

> Gereksinim: Windows işletim sistemi ve .NET 10 SDK.

## Özellikler
**Metni Sese Çevirme (Text-to-Speech)**
- Metin kutusundaki metnin sesli okunması
- **Oku**, **Duraklat / Devam Et**, **Durdur** ve **Temizle** işlevleri
- Bilgisayarda yüklü sesler arasından ses seçimi (ör. Türkçe *Microsoft Tolga*)
- Okuma hızı ayarı (-10 ile +10 arası)

**Sesi Metne Çevirme (Speech-to-Text)**
- Mikrofondan alınan konuşmanın sürekli (dikte modu) metne dönüştürülmesi
- **Dinlemeyi Başlat**, **Durdur**, **Temizle** işlevleri
- Bilgisayarda yüklü tanıma dilleri arasından dil seçimi
- Tanınan her cümlenin **zaman damgası** ve **güven oranı** ile listelenmesi
- Dönüştürülen metnin `.txt` dosyasına kaydedilmesi

**Kullanıcı Geri Bildirimi ve Hata Yönetimi**
- Alt durum çubuğunda o an aktif olan işlemin gösterilmesi (*Metin okunuyor*, *Okuma duraklatıldı*, *Mikrofon dinleniyor*)
- Düğmelerin duruma göre aktif / pasif olması
- Mikrofon veya konuşma tanıma motoru bulunamadığında anlaşılır hata mesajı
- Ses çıkış aygıtı veya okuma sesi bulunamadığında uyarı
- Boş metin okutulmaya çalışıldığında uyarı

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `TextToSpeechService` | `SpeechSynthesizer` ile okuma, duraklatma, devam, durdurma; ses ve hız ayarı; okuma durumu (`TtsState`) |
| `SpeechToTextService` | `SpeechRecognitionEngine` ile mikrofonu dinleme, tanıma dilini seçme, tanınan metni olayla bildirme |
| `TranscriptFileService` | Dönüştürülen metnin ve zaman damgalı kayıtların `.txt` dosyasına yazılması |
| `Form1` | Arayüz, düğme olayları ve aktif işlem göstergesi |

## Ekran Görüntüleri
### Metin Okunurken (Text-to-Speech)
![Metin okuma ekranı](SpeechApp/screenshots/metin_okuma.png)

### Mikrofon Dinlenirken (Speech-to-Text)
![Konuşma tanıma ekranı](SpeechApp/screenshots/konusma_tanima.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Windows'un yerleşik konuşma motoru (System.Speech) **Türkçe konuşma tanımayı desteklemez**. Uygulama bilgisayarda yüklü tanıma dillerini listeler ve Türkçe varsa onu tercih eder; geliştirme yapılan bilgisayarda yalnızca **Almanca** tanıyıcı yüklü olduğu için tanıma Almanca yapılmıştır. Türkçe konuşulduğunda motor sesleri Almanca kelimelere benzetmeye çalışır ve düşük güven oranıyla yanlış sonuç verir.
- Metin okuma tarafında Türkçe ses (*Microsoft Tolga*) yüklü olduğunda Türkçe metinler doğru okunur.
- Türkçe konuşma tanıma için ileride Vosk veya Whisper gibi Türkçe model destekleyen kütüphaneler ya da bulut tabanlı konuşma servisleri kullanılabilir.
- Okuma hızı değişikliği bir sonraki okumada geçerli olur.
