using SubtitleGenerator.Models;

namespace SubtitleGenerator.Services
{
    public interface IAudioCaptureService
    {
        event EventHandler<AudioDataEventArgs>? AudioDataCaptured;
        event EventHandler<string>? ErrorOccurred;

        Task StartCapturingAsync();
        Task StopCapturingAsync();
        bool IsCapturing { get; }
        List<string> GetAvailableDevices();
        void SelectDevice(int deviceIndex);
    }

    public class AudioDataEventArgs : EventArgs
    {
        public byte[] Data { get; set; } = Array.Empty<byte>();
        public int SampleRate { get; set; }
        public int ChannelCount { get; set; }
    }

    public interface ISpeechToTextService
    {
        event EventHandler<TranscriptionResult>? TranscriptionCompleted;
        event EventHandler<string>? ErrorOccurred;

        Task TranscribeAudioAsync(byte[] audioData, int sampleRate);
        Task StartContinuousTranscriptionAsync();
        Task StopContinuousTranscriptionAsync();
        bool IsRunning { get; }
    }

    public interface ITranslationService
    {
        Task<TranslationResult> TranslateAsync(string text, string targetLanguage);
        Task<List<TranslationResult>> TranslateBatchAsync(List<string> texts, string targetLanguage);
        List<string> GetSupportedLanguages();
    }

    public interface ILanguageDetectionService
    {
        Task<string> DetectLanguageAsync(string text);
        Task<(string Language, float Confidence)> DetectLanguageWithConfidenceAsync(string text);
    }
}
