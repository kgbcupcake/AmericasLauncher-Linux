// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Media;

namespace AmericasLauncher;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        // From a Steam shortcut: Steam's shader cache settings would hide the caches Play fills (Services/SteamDirect.cs).
        AmericasLauncher.Services.SteamDirect.DropSteamShaderCache();
        AppDomain.CurrentDomain.UnhandledException += (_, e) => App.ReportCrash(e.ExceptionObject as Exception);
        // Ended by a signal (logout, kill): Avalonia's D-Bus connection still reports its own cancellation then.
        using var sigterm = System.Runtime.InteropServices.PosixSignalRegistration.Create(
            System.Runtime.InteropServices.PosixSignal.SIGTERM, _ => App.MarkShuttingDown());
        try
        {
            return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            App.ReportCrash(ex);
            return 1;
        }
    }

    // Also used by the Avalonia previewer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont()
            // The pictures (house, gear, check mark, ...) are not in the text font. Left to the system, each one came
            // from whatever font happened to have it, or from none: they come from the font the launcher brings along.
            .With(new FontManagerOptions
            {
                FontFallbacks = [new FontFallback { FontFamily = new FontFamily(IconFont) }]
            })
            .LogToTrace();

    public const string IconFont = "avares://AmericasLauncher/assets/fonts#Font Awesome 6 Free";
}
