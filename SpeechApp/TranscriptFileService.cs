using System.Text;

namespace SpeechApp
{
    // Konuşmadan dönüştürülen metni .txt dosyasına yazan sınıf
    public class TranscriptFileService
    {
        public void Save(string filePath, string fullText, IEnumerable<string> timedLines, string language)
        {
            // using: iş bitince dosya otomatik kapatılır
            using StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8);

            writer.WriteLine("Speech-to-Text - Dönüştürülen Metin");
            writer.WriteLine($"Kaydedilme: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine($"Tanıma dili: {language}");
            writer.WriteLine(new string('-', 50));
            writer.WriteLine(fullText.Trim());
            writer.WriteLine();
            writer.WriteLine("Zaman damgalı kayıtlar:");

            foreach (string line in timedLines)
                writer.WriteLine(line);
        }
    }
}