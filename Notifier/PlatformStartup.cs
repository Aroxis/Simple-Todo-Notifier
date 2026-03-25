using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Notifier;

internal static class PlatformStartup
{
    public static void Register()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            RegisterWindows();
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            RegisterLinux();
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            RegisterMacOS();
    }

    private static void RegisterWindows()
    {
        try
        {
            string exePath = Environment.ProcessPath ?? "";
            if (string.IsNullOrEmpty(exePath)) return;

            // Use reg.exe to avoid requiring Microsoft.Win32.Registry package
            Process.Start(new ProcessStartInfo
            {
                FileName = "reg",
                Arguments = $"add HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run /v Notifier /d \"\\\"{exePath}\\\"\" /f",
                UseShellExecute = false,
                CreateNoWindow = true
            })?.WaitForExit(5000);
        }
        catch
        {
            // Startup registration is best-effort
        }
    }

    private static void RegisterLinux()
    {
        try
        {
            string exePath = Environment.ProcessPath ?? "";
            if (string.IsNullOrEmpty(exePath)) return;

            string autostartDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".config", "autostart");
            Directory.CreateDirectory(autostartDir);

            string desktopEntry = $"""
                [Desktop Entry]
                Type=Application
                Name=Notifier
                Exec={exePath}
                X-GNOME-Autostart-enabled=true
                """;

            File.WriteAllText(Path.Combine(autostartDir, "notifier.desktop"), desktopEntry);
        }
        catch
        {
            // Startup registration is best-effort
        }
    }

    private static void RegisterMacOS()
    {
        try
        {
            string exePath = Environment.ProcessPath ?? "";
            if (string.IsNullOrEmpty(exePath)) return;

            string launchAgentsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Library", "LaunchAgents");
            Directory.CreateDirectory(launchAgentsDir);

            string plist = $"""
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
                <plist version="1.0">
                <dict>
                    <key>Label</key>
                    <string>com.notifier.app</string>
                    <key>ProgramArguments</key>
                    <array>
                        <string>{exePath}</string>
                    </array>
                    <key>RunAtLoad</key>
                    <true/>
                </dict>
                </plist>
                """;

            File.WriteAllText(Path.Combine(launchAgentsDir, "com.notifier.app.plist"), plist);
        }
        catch
        {
            // Startup registration is best-effort
        }
    }
}
