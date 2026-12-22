// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The checks before a start (Linux): a button on the Launch and Darner pages that says how they stand and opens
/// their list with a fix for each one the launcher can fix, and the question at a start that has a problem.
/// Also: starting a runner right away from the command line (--launch).
/// </summary>
public partial class MainWindow
{
    private List<PreflightCheck> _checks = new();

    /// <summary>The exe names of every runner, to see whether one is still open.</summary>
    private IReadOnlyCollection<string> RunnerExeNames() =>
        _profiles.Select(p => Path.GetFileName((p.Exe ?? "").Replace('\\', '/')))
            .Append("darner.exe").Append("leila.exe")
            .Where(n => n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    private bool GameRunningHere => _nvidiaRunning || _launchCts != null;

    /// <summary>Runs the checks and shows how they stand on the two buttons. Empty on Windows.</summary>
    private async Task<List<PreflightCheck>> RefreshChecksAsync()
    {
        if (Linux is not { } linux) return _checks = new();
        var names = RunnerExeNames();
        var ownGame = GameRunningHere;
        var checks = await Task.Run(() => LinuxPreflight.RunAsync(linux, names));
        // The game this launcher started is not "another runner".
        if (ownGame || GameRunningHere) checks.RemoveAll(c => c.Id == "runners");
        _checks = checks;

        var problems = checks.Count(c => c.State == CheckState.Problem);
        var warnings = checks.Count(c => c.State == CheckState.Warning);
        var (text, color) = problems > 0 ? ($"✕  Checks: {problems} problem" + (problems == 1 ? "" : "s"), "#F87171")
            : warnings > 0 ? ($"!  Checks: {warnings} to know", "#FBBF24")
            : ("✓  Checks passed", "#86EFAC");
        foreach (var button in new[] { LaunchChecksButton, NvChecksButton })
        {
            button.IsVisible = true;
            button.Content = text;
            button.Foreground = Dialogs.Hex(color);
        }
        UpdateHomePlayTime();   // Home's "Launcher health" shows these checks: never an older run of them
        return checks;
    }

    internal async void Checks_Click(object? sender, RoutedEventArgs e)
    {
        Action<string> log = ReferenceEquals(sender, NvChecksButton) ? NvidiaLog : Log;
        await ShowChecksAsync(log);
    }

    private async Task ShowChecksAsync(Action<string> log)
    {
        var win = NewDialog("Checks before a start", 640, 560);
        var rows = new StackPanel();
        var close = new Button { Content = "Close", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var again = new Button { Content = "Check again", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        close.Click += (_, _) => win.Close();

        async Task Rebuild(bool rerun)
        {
            again.IsEnabled = false;
            if (rerun) await RefreshChecksAsync();
            rows.Children.Clear();
            foreach (var check in _checks.OrderBy(c => c.State == CheckState.Problem ? 0 : c.State == CheckState.Warning ? 1 : 2))
                rows.Children.Add(CheckRow(check, async fixButton =>
                {
                    fixButton.IsEnabled = false;
                    fixButton.Content = "Working...";
                    await RunFixAsync(check, log);
                    await Rebuild(true);
                }));
            again.IsEnabled = true;
        }
        again.Click += async (_, _) => await Rebuild(true);

        var scroll = new ScrollViewer { Content = rows, Height = 410, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        win.Content = DialogLayout(new Control[] { scroll }, again, close);
        win.Opened += async (_, _) => await Rebuild(true);
        await Dialogs.ShowAsync(win, this);
    }

    private static Control CheckRow(PreflightCheck check, Func<Button, Task> fix)
    {
        var (glyph, color) = check.State switch
        {
            CheckState.Problem => ("✕", "#EF4444"),
            CheckState.Warning => ("!", "#EAB308"),
            _ => ("✓", "#22C55E")
        };
        var mark = new Border
        {
            Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Background = Dialogs.Hex(color),
            Margin = new Thickness(0, 1, 12, 0), VerticalAlignment = VerticalAlignment.Top,
            Child = new TextBlock
            {
                Text = glyph, FontSize = 12, FontWeight = FontWeight.Bold, Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            }
        };
        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = check.Title, FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#F8FAFC") });
        text.Children.Add(new TextBlock { Text = check.Detail, FontSize = 12, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        grid.Children.Add(mark);
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);
        if (check.FixId != null && check.State != CheckState.Ok)
        {
            var button = new Button
            {
                Content = check.FixLabel ?? "Fix", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(14, 6, 14, 6),
                Margin = new Thickness(12, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center
            };
            button.Click += async (_, _) => await fix(button);
            Grid.SetColumn(button, 2);
            grid.Children.Add(button);
        }
        return new Border
        {
            Background = Dialogs.Hex("#141822"), BorderBrush = Dialogs.Hex("#273145"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 9), Margin = new Thickness(0, 0, 0, 6), Child = grid
        };
    }

    private async Task RunFixAsync(PreflightCheck check, Action<string> log)
    {
        if (Linux is not { } linux) return;
        try
        {
            switch (check.FixId)
            {
                case LinuxPreflight.FixDxc:
                    await DownloadDxcAsync();
                    log(linux.HasDxc ? "[ok] DXC is installed." : "[!!] DXC could not be downloaded (Settings > Linux says why).");
                    break;
                case LinuxPreflight.FixD3dCompiler:
                    log("Installing Microsoft's d3dcompiler_47 in the Wine prefix (from Microsoft's Windows SDK on nuget.org)...");
                    log(await linux.InstallD3dCompilerAsync(log, CancellationToken.None)
                        ? "[ok] d3dcompiler_47 is installed."
                        : "[!!] d3dcompiler_47 could not be installed.");
                    break;
                case LinuxPreflight.FixShaderCache:
                    if (GameRunningHere)
                    {
                        await LocBox.Show("Stop the game first: the driver is using its shader cache.", "Checks", MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                    }
                    if (await LocBox.Show(
                            "Empty the NVIDIA shader cache?\n\nThe next start of the game is slow once, while the driver fills it again. Nothing else is lost.",
                            "Checks", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) break;
                    var freed = await Task.Run(() => LinuxPreflight.EmptyFolder(LinuxPlatform.NvidiaShaderCacheDir));
                    log($"[ok] The NVIDIA shader cache is empty: {(freed / 1073741824.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} GB freed. The next start is slow once.");
                    break;
                case LinuxPreflight.FixHelperProfile:
                    if (await LocBox.Show(
                            "Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe?\n\nWhat is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game.",
                            "Checks", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) break;
                    log(await Task.Run(NvidiaAppProfile.Apply)
                        ? "[ok] NVIDIA's settings file has the profile for Wine's helper programs. It applies from the next start."
                        : "[!!] NVIDIA's settings file could not be read as JSON, so it was left alone.");
                    break;
                case LinuxPreflight.FixGameMode:
                    if (await LocBox.Show(
                            $"Let GameMode switch the CPU to its performance governor while you play?\n\nThis adds a polkit rule for your user ({GameModeAccess.RuleFile}) that lets GameMode's helpers run without a password. Your system asks for your password once to write it. It works at once, without logging out.",
                            "Checks", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) break;
                    log(await GameModeAccess.InstallRuleAsync(log)
                        ? "[ok] GameMode may now switch the CPU to performance. It applies from the next start of the game."
                        : "[!!] GameMode is still not allowed to switch the CPU governor (see above).");
                    await RefreshChecksAsync();
                    break;
                case LinuxPreflight.FixStopRunners:
                    await Task.Run(() => linux.AfterStop(log));
                    log("Stopped what was running in the Wine prefix.");
                    break;
            }
        }
        catch (Exception ex)
        {
            log("[!!] " + ex.Message);
        }
    }

    /// <summary>
    /// Before a start: the checks are run, what there is to know goes to the log, and a problem asks whether to
    /// start anyway. False: do not start.
    /// </summary>
    private async Task<bool> ChecksAllowStartAsync(Action<string> log)
    {
        var checks = await RefreshChecksAsync();
        foreach (var check in checks.Where(c => c.State == CheckState.Warning))
            log($"[check] {check.Title}: {check.Detail}");
        var problems = checks.Where(c => c.State == CheckState.Problem).ToList();
        if (problems.Count == 0) return true;
        foreach (var check in problems) log($"[check] PROBLEM: {check.Title}: {check.Detail}");
        ShowWindowAgain();
        var answer = await LocBox.Show(
            "The checks found " + (problems.Count == 1 ? "a problem" : $"{problems.Count} problems") + ":\n\n" +
            string.Join("\n\n", problems.Select(c => $"• {c.Title}: {c.Detail}")) +
            "\n\nThe Checks button has a fix for the ones the launcher can fix. Start anyway?",
            "Checks before a start", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        return answer == MessageBoxResult.Yes;
    }

    // ---- --launch: start a runner right away ------------------------------------------------------------------

    /// <summary>
    /// "--launch darner" or "--launch RUNNER-ID" (revictory, sandbar, ...; no id: the runner chosen on the Launch page):
    /// the launcher opens on that runner's page and starts the game at once, steps out of the way while it runs,
    /// and closes when the game ended well. For a desktop shortcut or a Steam entry.
    /// </summary>
    private string? _autoLaunch = AutoLaunchArgument(Environment.GetCommandLineArgs())
                                  ?? (PlayProfile.Argument(Environment.GetCommandLineArgs()) != null ? "" : null);

    internal static string? AutoLaunchArgument(string[] args)
    {
        var i = Array.IndexOf(args, "--launch");
        if (i < 0) return null;
        return i + 1 < args.Length && !args[i + 1].StartsWith('-') ? args[i + 1].Trim().ToLowerInvariant() : "";
    }

    private async Task StartAutoLaunchAsync()
    {
        if (_autoLaunch is not { } id) return;
        // "--profile NAME": the profile is put in place, then its runner starts like "--launch" starts one.
        if (PlayProfile.Argument(Environment.GetCommandLineArgs()) is { } wanted)
        {
            var saved = PlayProfile.Find(_config.Profiles, wanted);
            var problem = saved == null
                ? "There is no profile with this name. The profiles are: " + string.Join(", ", _config.Profiles.Select(p => p.Name)) + "."
                : await ApplyProfileAsync(saved);
            if (saved == null || problem != null)
            {
                _autoLaunch = null;
                LaunchNavButton.IsChecked = true;
                Log($"--profile {wanted}: {problem}");
                return;
            }
            StartProfile(saved);
            return;
        }
        if (id is "darner" or "nvidia")
        {
            NvidiaNavButton.IsChecked = true;
            if (!NvidiaInstalled)
            {
                _autoLaunch = null;
                NvidiaLog("--launch darner: darner.exe is not installed yet. Click Install.");
                return;
            }
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        if (LarpLaunchRunner(id) is { } larp)
        {
            await AutoLaunchLarpAsync(id, larp);
            return;
        }
        var profile = id.Length == 0 ? Selected : _launchProfiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        LaunchNavButton.IsChecked = true;
        if (profile == null)
        {
            _autoLaunch = null;
            Log($"--launch {id}: there is no runner with this id. The ids are: darner, " + string.Join(", ", _launchProfiles.Select(p => p.Id)) + ".");
            return;
        }
        RunnerBox.SelectedItem = profile;
        await LaunchGameAsync();
        if (_launchCts == null) _autoLaunch = null;   // it did not start (the log says why): the launcher stays open
    }

    /// <summary>The larp-based runners --launch can start (upstream v3.4.9 "--play lmb"), by the ids of their pages.</summary>
    private static CnfRunner? LarpLaunchRunner(string id) => id switch
    {
        "lmb" or "larp-more-better" => CnfRunner.Lmb, "vodka" => CnfRunner.Vodka, "vodka-rdna" => CnfRunner.VodkaRdna,
        "larpcity" or "community" => CnfRunner.Community, "gimzzy" => CnfRunner.Gimzzy, "victory-bogdy" or "bogdy" => CnfRunner.Bogdy,
        "minixs" => CnfRunner.MiniXs, "cnf" or "original" => CnfRunner.Original, _ => null,
    };

    /// <summary>"--console s|x|ps5p|lowspec|hepc" after --launch; Series S when it is not given.</summary>
    internal static string ConsoleArgument(string[] args)
    {
        var i = Array.IndexOf(args, "--console");
        return i >= 0 && i + 1 < args.Length ? args[i + 1].Trim().ToLowerInvariant() : "s";
    }

    /// <summary>
    /// --launch for a larp-based runner: its page opens and it starts with the console of --console (Larp More Better
    /// 0.8+ also takes lowspec and hepc). The launcher is minimized while it runs and comes back when it ends.
    /// </summary>
    private async Task AutoLaunchLarpAsync(string id, CnfRunner runner)
    {
        CnfNavButton.IsChecked = true;
        CnfSelectRunner(runner);
        if (!CnfInstalled)
        {
            _autoLaunch = null;
            CnfLog($"--launch {id}: {CnfRunnerName} is not installed yet. Click Install.");
            return;
        }
        var console = ConsoleArgument(Environment.GetCommandLineArgs());
        Dispatcher.UIThread.Post(() => WindowState = WindowState.Minimized);
        try
        {
            await (console switch
            {
                "x" => CnfRunAsync(seriesS: false),
                "ps5p" or "pro" => CnfRunAsync(seriesS: false, ps5Pro: true),
                "lowspec" or "low" when runner == CnfRunner.Lmb => CnfRunAsync(seriesS: true, lmbProfile: "Low-Spec 8GB"),
                "hepc" when runner == CnfRunner.Lmb => CnfRunAsync(seriesS: false, lmbProfile: "High-End PC"),
                _ => CnfRunAsync(seriesS: true),
            });
        }
        finally
        {
            _autoLaunch = null;
            ShowWindowAgain();
        }
    }

    /// <summary>--launch: the game is running, the launcher steps out of the way.</summary>
    private void AutoLaunchStarted()
    {
        if (_autoLaunch == null) return;
        Dispatcher.UIThread.Post(() => WindowState = WindowState.Minimized);
    }

    /// <summary>--launch: the game ended. Well: the launcher closes too. Not well: it comes back with its log.</summary>
    private void AutoLaunchEnded(bool endedWell)
    {
        if (_autoLaunch == null) return;
        _autoLaunch = null;
        if (endedWell) Close();
        else ShowWindowAgain();
    }

    private void ShowWindowAgain()
    {
        if (WindowState != WindowState.Minimized) return;
        WindowState = WindowState.Normal;
        Activate();
    }
}
