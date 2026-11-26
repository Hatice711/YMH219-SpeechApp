using System.Globalization;
using System.Speech.Recognition;

namespace SpeechApp
{
    // Mikrofondan gelen konuşmayı metne çeviren (Speech-to-Text) sınıf
    public class SpeechToTextService : IDisposable
    {
        private SpeechRecognitionEngine? engine;

        public bool IsListening { get; private set; }
        public string LanguageName { get; private set; } = "";   // kullanılan tanıma dilinin adı

        // Arayüzün dinleyeceği olaylar
        public event Action<string, float>? TextRecognized;   // tanınan metin ve güven oranı (0-1)
        public event Action? ListeningChanged;                  // dinleme başladı / durdu

        public void Start()
        {
            if (IsListening)
                return;

            RecognizerInfo recognizer = FindRecognizer()
                ?? throw new InvalidOperationException(
                    "Bu bilgisayarda yüklü bir konuşma tanıma motoru bulunamadı.");

            engine = new SpeechRecognitionEngine(recognizer);

            try
            {
                engine.LoadGrammar(new DictationGrammar());   // serbest konuşma (dikte) modu
                engine.SetInputToDefaultAudioDevice();         // mikrofon yoksa hata fırlatır
                engine.SpeechRecognized += Engine_SpeechRecognized;
                engine.RecognizeAsync(RecognizeMode.Multiple); // durdurulana kadar sürekli dinle
            }
            catch
            {
                engine.Dispose();
                engine = null;
                throw;   // hatayı arayüze ilet, orada kullanıcıya gösterilecek
            }

            LanguageName = recognizer.Culture.DisplayName;
            IsListening = true;
            ListeningChanged?.Invoke();
        }

        public void Stop()
        {
            if (!IsListening || engine == null)
                return;

            engine.RecognizeAsyncCancel();
            engine.SpeechRecognized -= Engine_SpeechRecognized;
            engine.Dispose();
            engine = null;

            IsListening = false;
            ListeningChanged?.Invoke();
        }

        private void Engine_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            TextRecognized?.Invoke(e.Result.Text, e.Result.Confidence);
        }

        // Önce Türkçe, sonra Windows'un dili, sonra İngilizce, en son ilk bulunan tanıyıcı
        private static RecognizerInfo? FindRecognizer()
        {
            var recognizers = SpeechRecognitionEngine.InstalledRecognizers();

            return recognizers.FirstOrDefault(r => r.Culture.Name == "tr-TR")
                ?? recognizers.FirstOrDefault(r => r.Culture.Name == CultureInfo.CurrentUICulture.Name)
                ?? recognizers.FirstOrDefault(r => r.Culture.Name == "en-US")
                ?? recognizers.FirstOrDefault();
        }

        public void Dispose()
        {
            Stop();
        }
    }
}