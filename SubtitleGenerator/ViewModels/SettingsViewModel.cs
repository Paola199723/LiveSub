using SubtitleGenerator.Models;
using SubtitleGenerator.Services;
using SubtitleGenerator.Utilities;
using System.Windows.Input;

namespace SubtitleGenerator.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly IAudioCaptureService _audioCaptureService;
        private readonly ISpeechToTextService _speechToTextService;
        private readonly ITranslationService _translationService;
        private readonly ILanguageDetectionService _languageDetectionService;

        private Language _selectedLanguage = Language.Auto;
        private TranslationMode _selectedMode = TranslationMode.Original;
        private int _updateInterval = 500;
        private int _floatingWindowWidth = 800;
        private int _floatingWindowHeight = 100;
        private double _opacityLevel = 0.9;
        private bool _isCapturing;
        private string _statusMessage = "Listo";
        private List<string> _availableDevices;
        private int _selectedDeviceIndex = 0;

        public event EventHandler? SubtitlesStartRequested;
        public event EventHandler? SubtitlesStopRequested;

        public ICommand StartSubtitlesCommand { get; }
        public ICommand StopSubtitlesCommand { get; }
        public ICommand RefreshDevicesCommand { get; }

        public Language SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        public TranslationMode SelectedMode
        {
            get => _selectedMode;
            set => SetProperty(ref _selectedMode, value);
        }

        public int UpdateInterval
        {
            get => _updateInterval;
            set => SetProperty(ref _updateInterval, value);
        }

        public int FloatingWindowWidth
        {
            get => _floatingWindowWidth;
            set => SetProperty(ref _floatingWindowWidth, value);
        }

        public int FloatingWindowHeight
        {
            get => _floatingWindowHeight;
            set => SetProperty(ref _floatingWindowHeight, value);
        }

        public double OpacityLevel
        {
            get => _opacityLevel;
            set => SetProperty(ref _opacityLevel, value);
        }

        public bool IsCapturing
        {
            get => _isCapturing;
            set => SetProperty(ref _isCapturing, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public List<string> AvailableDevices
        {
            get => _availableDevices;
            set => SetProperty(ref _availableDevices, value);
        }

        public int SelectedDeviceIndex
        {
            get => _selectedDeviceIndex;
            set => SetProperty(ref _selectedDeviceIndex, value);
        }

        public SettingsViewModel(
            IAudioCaptureService audioCaptureService,
            ISpeechToTextService speechToTextService,
            ITranslationService translationService,
            ILanguageDetectionService languageDetectionService)
        {
            _audioCaptureService = audioCaptureService;
            _speechToTextService = speechToTextService;
            _translationService = translationService;
            _languageDetectionService = languageDetectionService;
            _availableDevices = _audioCaptureService.GetAvailableDevices();

            StartSubtitlesCommand = new RelayCommand(_ => StartSubtitles(), _ => !IsCapturing);
            StopSubtitlesCommand = new RelayCommand(_ => StopSubtitles(), _ => IsCapturing);
            RefreshDevicesCommand = new RelayCommand(_ => RefreshDevices());
        }

        private void StartSubtitles()
        {
            try
            {
                _audioCaptureService.SelectDevice(SelectedDeviceIndex);
                IsCapturing = true;
                StatusMessage = "Capturando audio...";
                SubtitlesStartRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private void StopSubtitles()
        {
            try
            {
                IsCapturing = false;
                StatusMessage = "Detenido";
                SubtitlesStopRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private void RefreshDevices()
        {
            AvailableDevices = _audioCaptureService.GetAvailableDevices();
            StatusMessage = "Dispositivos actualizados";
        }

        public Settings GetCurrentSettings()
        {
            return new Settings
            {
                SourceLanguage = SelectedLanguage,
                Mode = SelectedMode,
                UpdateIntervalMs = UpdateInterval,
                FloatingWindowWidth = FloatingWindowWidth,
                FloatingWindowHeight = FloatingWindowHeight,
                OpacityLevel = OpacityLevel
            };
        }
    }
}
