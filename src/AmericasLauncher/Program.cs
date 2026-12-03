// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;

namespace AmericasLauncher;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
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
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
