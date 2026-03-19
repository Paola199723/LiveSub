using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SubtitleGenerator.Models;
using SubtitleGenerator.Services;
using SubtitleGenerator.ViewModels;

namespace SubtitleGenerator.Views
{
    public partial class SubtitleOverlayWindow : Window
    {
        private readonly Settings _settings;
        private readonly SubtitleViewModel _viewModel;
        private readonly IAudioCaptureService _audioCaptureService;
        private readonly ISpeechToTextService _speechToTextService;
        private Point _lastPointerPosition;

        public SubtitleOverlayWindow(Settings settings)
        {
            InitializeComponent();
            _settings = settings;

            // Obtener servicios del contenedor
            var app = Application.Current as App;
            _viewModel = (SubtitleViewModel)app?.ServiceProvider.GetService(typeof(SubtitleViewModel))!;
            _audioCaptureService = (IAudioCaptureService)app?.ServiceProvider.GetService(typeof(IAudioCaptureService))!;
            _speechToTextService = (ISpeechToTextService)app?.ServiceProvider.GetService(typeof(ISpeechToTextService))!;

            DataContext = _viewModel;
            _viewModel.Initialize(settings);

            // Suscribirse a eventos
            _speechToTextService.TranscriptionCompleted += SpeechToTextService_TranscriptionCompleted;

            // Posición inicial (abajo a la derecha)
            // En Avalonia, establecemos la posición después de que la ventana se carga
            Loaded += (s, e) =>
            {
                var screen = Screens.Primary;
                if (screen != null)
                {
                    var workArea = screen.WorkingArea;
                    Position = new PixelPoint(
                        (int)(workArea.Right - Width - 50),
                        (int)(workArea.Bottom - Height - 50)
                    );
                }
            };
        }

        private async void SpeechToTextService_TranscriptionCompleted(object? sender, TranscriptionResult e)
        {
            await Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await _viewModel.HandleTranscriptionAsync(e);
            });
        }

        private void Window_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            // Permitir mover la ventana al hacer drag
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                _lastPointerPosition = e.GetPosition(null);
                BeginMoveDrag(e);
            }
        }

        private void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _viewModel?.Clear();
        }
    }
}
