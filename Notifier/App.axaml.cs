using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace Notifier;

public class App : Application
{
    private DispatcherTimer? _timer;
    private string _lastShownDate = "";

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            string marker = GetMarkerPath();
            if (File.Exists(marker))
                _lastShownDate = File.ReadAllText(marker).Trim();

            TryShow(desktop);

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
            _timer.Tick += (s, e) => TryShow(desktop);
            _timer.Start();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void TryShow(IClassicDesktopStyleApplicationLifetime desktop)
    {
        string today = DateTime.Today.ToString("yyyy-MM-dd");

        if (DateTime.Now.Hour < 5)
            return;

        if (_lastShownDate == today)
            return;

        _lastShownDate = today;
        string marker = GetMarkerPath();
        Directory.CreateDirectory(Path.GetDirectoryName(marker)!);
        File.WriteAllText(marker, today);

        var window = new MainWindow();
        window.Show();
    }

    private static string GetMarkerPath()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Notifier",
            "lastshown.txt");
    }
}
