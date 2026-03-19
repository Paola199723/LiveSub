using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using SubtitleGenerator.ViewModels;

namespace SubtitleGenerator.Views
{
    public partial class MainWindow : Window
    {
        private SubtitleOverlayWindow? _overlayWindow;
        private readonly MainWindowViewModel _viewModel;

        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.SubtitlesStartRequested += ViewModel_SubtitlesStartRequested;
            _viewModel.SubtitlesStopRequested += ViewModel_SubtitlesStopRequested;
        }

        private void ViewModel_SubtitlesStartRequested(object? sender, EventArgs e)
        {
            if (_overlayWindow != null && _overlayWindow.IsVisible)
                return;

            var settings = _viewModel.GetCurrentSettings();
            _overlayWindow = new SubtitleOverlayWindow(settings)
            {
                Width = settings.FloatingWindowWidth,
                Height = settings.FloatingWindowHeight,
                Opacity = settings.OpacityLevel
            };

            _overlayWindow.Show();
        }

        private void ViewModel_SubtitlesStopRequested(object? sender, EventArgs e)
        {
            _overlayWindow?.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _overlayWindow?.Close();
            
            // En Avalonia, cierra la aplicación
            Environment.Exit(0);
        }
    }
}
