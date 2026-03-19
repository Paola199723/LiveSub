using SubtitleGenerator.Models;
using SubtitleGenerator.Services;
using SubtitleGenerator.Utilities;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Linq;

namespace SubtitleGenerator.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IAudioCaptureService _audioCaptureService;
        private readonly ISpeechToTextService _speechToTextService;
        private readonly ITranslationService _translationService;
        private readonly ILanguageDetectionService _languageDetectionService;
        private readonly IAudioDeviceService _audioDeviceService;

        private Language _selectedLanguage = Language.Auto;
        private TranslationMode _selectedMode = TranslationMode.Original;
        private int _updateInterval = 500;
        private int _floatingWindowWidth = 800;
        private int _floatingWindowHeight = 100;
        private double _opacityLevel = 0.9;
        private bool _isCapturing;
        private string _statusMessage = "Listo";
        private ObservableCollection<AudioDevice> _devices = new();
        private AudioDevice? _selectedDevice;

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

        public ObservableCollection<AudioDevice> Devices
        {
            get => _devices;
            set => SetProperty(ref _devices, value);
        }

        public AudioDevice? SelectedDevice
        {
            get => _selectedDevice;
            set => SetProperty(ref _selectedDevice, value);
        }

        public MainWindowViewModel(
            IAudioCaptureService audioCaptureService,
            ISpeechToTextService speechToTextService,
            ITranslationService translationService,
            ILanguageDetectionService languageDetectionService,
            IAudioDeviceService audioDeviceService)
        {
            _audioCaptureService = audioCaptureService;
            _speechToTextService = speechToTextService;
            _translationService = translationService;
            _languageDetectionService = languageDetectionService;
            _audioDeviceService = audioDeviceService;

            StartSubtitlesCommand = new RelayCommand(_ => StartSubtitles(), _ => !IsCapturing);
            StopSubtitlesCommand = new RelayCommand(_ => StopSubtitles(), _ => IsCapturing);
            RefreshDevicesCommand = new RelayCommand(async _ => await RefreshDevicesAsync());

            // Cargar dispositivos al iniciar
            Task.Run(async () => await LoadDevicesAsync());
        }

        private void StartSubtitles()
        {
            try
            {
                if (SelectedDevice != null)
                {
                    _audioCaptureService.SelectDevice(SelectedDevice.Id);
                }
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

    private async Task LoadDevicesAsync()
    {
        try
        {
            var devices = await _audioDeviceService.GetAudioDevicesAsync();

            Devices.Clear();

            foreach (var d in devices)
            {
                Devices.Add(d);
            }

            if (Devices.Any())
            {
                SelectedDevice = Devices.First();
            }

            StatusMessage = "Dispositivos cargados";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar dispositivos: {ex.Message}";
        }
    }

        private async Task RefreshDevicesAsync()
        {
            await LoadDevicesAsync();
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
