// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            // A log list whose layout failed is emptied and the launcher goes on: stopping would end the game too.
            // (Avalonia's virtualizing list can lose its place when lines of different heights come and go.)
            if (e.Exception.StackTrace?.Contains("Avalonia.Controls.VirtualizingStackPanel", StringComparison.Ordinal) == true &&
                Controls.AnsiLogBox.TryRecover())
            {
                LauncherUpdateService.LogProblem("log view reset after: " + e.Exception.Message);
                e.Handled = true;
                return;
            }
            ReportCrash(e.Exception);
            // A bug in one click or page handler must not close the whole launcher (and a game it is running):
            // it is logged to crash.log and the UI goes on, as the launcher did before the Avalonia port.
            if (!_shuttingDown) e.Handled = true;
        };
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Started by the self-updater: wait for the old version to exit, then delete the files it left behind.
            LauncherUpdateService.FinishUpdate(desktop.Args ?? []);
            desktop.ShutdownRequested += (_, _) => _shuttingDown = true;
            desktop.Exit += (_, _) => _shuttingDown = true;
            desktop.MainWindow = new MainWindow();
            desktop.MainWindow.Closed += (_, _) => _shuttingDown = true;
        }
        base.OnFrameworkInitializationCompleted();
    }

    private static volatile bool _shuttingDown;

    /// <summary>The launcher is closing (window closed, or SIGTERM e.g. at logout): late cancellations are not crashes.</summary>
    internal static void MarkShuttingDown() => _shuttingDown = true;

    internal static void ReportCrash(Exception? ex)
    {
        // Closing the launcher while a check is still running cancels it; that is not a crash.
        if (ex is OperationCanceledException && _shuttingDown) return;
        var text = ex?.ToString() ?? "Unknown error";
        try
        {
            Directory.CreateDirectory(Paths.Root);
            File.WriteAllText(Path.Combine(Paths.Root, "crash.log"), DateTime.Now + Environment.NewLine + text);
        }
        catch { /* logging must never crash the app */ }
        Console.Error.WriteLine("Americas Launcher crashed: " + text);
    }
}
