using SubtitleGenerator.Models;
using SubtitleGenerator.Services;
using SubtitleGenerator.Utilities;

namespace SubtitleGenerator.ViewModels
{
    public class SubtitleOverlayViewModel : ViewModelBase
    {
        private readonly ISpeechToTextService _speechToTextService;
        private readonly ITranslationService _translationService;
        private readonly ILanguageDetectionService _languageDetectionService;

        private string _currentSubtitle = "Esperando audio...";
        private string _detectedLanguage = "---";
        private Settings _settings;

        public string CurrentSubtitle
        {
            get => _currentSubtitle;
            set => SetProperty(ref _currentSubtitle, value);
        }

        public string DetectedLanguage
        {
            get => _detectedLanguage;
            set => SetProperty(ref _detectedLanguage, value);
        }

        public SubtitleOverlayViewModel(
            ISpeechToTextService speechToTextService,
            ITranslationService translationService,
            ILanguageDetectionService languageDetectionService)
        {
            _speechToTextService = speechToTextService;
            _translationService = translationService;
            _languageDetectionService = languageDetectionService;
            _settings = new Settings();
        }

        public void Initialize(Settings settings)
        {
            _settings = settings;
        }

        public async Task HandleTranscriptionAsync(TranscriptionResult transcription)
        {
            try
            {
                string textToDisplay = transcription.Text;
                string displayLanguage = transcription.DetectedLanguage;

                // Si está en modo traducción
                if (_settings.Mode == TranslationMode.Translate)
                {
                    string targetLanguage = _settings.SourceLanguage switch
                    {
                        Language.English => "en",
                        Language.Spanish => "es",
                        _ => transcription.DetectedLanguage == "es" ? "en" : "es"
                    };

                    if (targetLanguage != transcription.DetectedLanguage)
                    {
                        var translationResult = await _translationService.TranslateAsync(transcription.Text, targetLanguage);
                        textToDisplay = translationResult.TranslatedText;
                        displayLanguage = targetLanguage;
                    }
                }

                CurrentSubtitle = textToDisplay;
                DetectedLanguage = displayLanguage;
            }
            catch (Exception ex)
            {
                CurrentSubtitle = $"Error: {ex.Message}";
            }
        }

        public void Clear()
        {
            CurrentSubtitle = "---";
            DetectedLanguage = "---";
        }
    }
}
