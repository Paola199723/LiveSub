using System.Text.Json.Serialization;
namespace SubtitleGenerator.Models
{
    public enum Language
    {
        Auto,
        Spanish,
        English
    }

    public enum TranslationMode
    {
        Original,
        Translate
    }

    public class Settings
    {
        public Language SourceLanguage { get; set; } = Language.Auto;
        public TranslationMode Mode { get; set; } = TranslationMode.Original;
        public int UpdateIntervalMs { get; set; } = 500;
        public int FloatingWindowWidth { get; set; } = 800;
        public int FloatingWindowHeight { get; set; } = 100;
        public double OpacityLevel { get; set; } = 0.9;
    }

    public class Subtitle
    {
        public string Text { get; set; } = string.Empty;
        public string OriginalLanguage { get; set; } = "unknown";
        public string DisplayLanguage { get; set; } = "unknown";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class TranscriptionResult
    {
        public string Text { get; set; } = string.Empty;
        public string DetectedLanguage { get; set; } = "unknown";
        public float Confidence { get; set; }
        public TimeSpan Duration { get; set; }
    }

    public class TranslationResult
    {
        public string OriginalText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public string SourceLanguage { get; set; } = string.Empty;
        public string TargetLanguage { get; set; } = string.Empty;
    }
    public class AudioDevice
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("input")]
        public int InputChannels { get; set; }

        [JsonPropertyName("output")]
        public int OutputChannels { get; set; }
    }
}
