using System.Speech.Synthesis;

namespace SpeechApp
{
    // Metin okumanın olası durumları
    public enum TtsState
    {
        Idle,       // boşta
        Speaking,   // okuyor
        Paused      // duraklatıldı
    }

    // Metni sesli okuyan (Text-to-Speech) sınıf
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        private Prompt? currentPrompt;   // şu an okunan metin

        public TtsState State { get; private set; } = TtsState.Idle;
        public event Action? StateChanged;   // durum değişince arayüze haber verir

        public TextToSpeechService()
        {
            synthesizer.SetOutputToDefaultAudioDevice();   // varsayılan hoparlör/kulaklık
            synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;
        }

        // Bilgisayarda yüklü seslerin adları
        public List<string> GetVoiceNames()
        {
            return synthesizer.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public void SelectVoice(string voiceName)
        {
            synthesizer.SelectVoice(voiceName);
        }

        // Okuma hızı: -10 (en yavaş) ile 10 (en hızlı) arası
        public int Rate
        {
            get => synthesizer.Rate;
            set => synthesizer.Rate = Math.Clamp(value, -10, 10);
        }

        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Okunacak metin boş olamaz.");

            Stop();   // önceki okuma varsa durdur
            currentPrompt = synthesizer.SpeakAsync(text);   // arka planda okumaya başla
            SetState(TtsState.Speaking);
        }

        public void Pause()
        {
            if (State != TtsState.Speaking)
                return;

            synthesizer.Pause();
            SetState(TtsState.Paused);
        }

        public void Resume()
        {
            if (State != TtsState.Paused)
                return;

            synthesizer.Resume();
            SetState(TtsState.Speaking);
        }

        public void Stop()
        {
            if (State == TtsState.Idle)
                return;

            if (State == TtsState.Paused)
                synthesizer.Resume();   // duraklatılmış okuma iptal edilebilsin diye önce devam ettir

            currentPrompt = null;
            synthesizer.SpeakAsyncCancelAll();
            SetState(TtsState.Idle);
        }

        // Okuma kendiliğinden bittiğinde çağrılır
        private void Synthesizer_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            if (e.Prompt == currentPrompt)   // iptal edilen eski okumalar durumu bozmasın
            {
                currentPrompt = null;
                SetState(TtsState.Idle);
            }
        }

        private void SetState(TtsState newState)
        {
            State = newState;
            StateChanged?.Invoke();
        }

        public void Dispose()
        {
            synthesizer.Dispose();
        }
    }
}