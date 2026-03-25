using Avalonia;

namespace Notifier;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        PlatformStartup.Register();

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
