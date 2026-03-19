using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SubtitleGenerator.Services;
using SubtitleGenerator.ViewModels;
using SubtitleGenerator.Views;

namespace SubtitleGenerator
{
    public partial class App : Application
    {
        public IServiceProvider ServiceProvider { get; private set; } = null!;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.DataContext = ServiceProvider.GetRequiredService<MainWindowViewModel>();
            
            // Mostrar la ventana principal
            mainWindow.Show();

            base.OnFrameworkInitializationCompleted();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Registrar ViewModels
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient<SubtitleViewModel>();

            // Registrar Servicios
            services.AddSingleton<IAudioCaptureService, AudioCaptureService>();
            services.AddSingleton<ISpeechToTextService, SpeechToTextService>();
            services.AddSingleton<ITranslationService, TranslationService>();
            services.AddSingleton<ILanguageDetectionService, LanguageDetectionService>();
            services.AddSingleton<IAudioDeviceService, AudioDeviceService>();

            // Registrar Vistas
            services.AddSingleton<MainWindow>();
            services.AddTransient<SubtitleOverlayWindow>();
        }
    }
}
