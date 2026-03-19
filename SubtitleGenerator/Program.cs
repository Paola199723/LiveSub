using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace SubtitleGenerator;

public class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder
            .Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
    }
}

public class SkiaOptions
{
    public long? MaxGpuResourceSizeBytes { get; set; }
}

public class Win32PlatformOptions
{
    public bool AllowEglInitFailure { get; set; }
}
