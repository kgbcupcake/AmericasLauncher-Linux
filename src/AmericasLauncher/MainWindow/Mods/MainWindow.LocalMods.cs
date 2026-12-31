// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Library > Mods > Folders: on each runner, Install local mod (a mod file the player has) and Build from source (a source
/// zip or folder the player has, built with the Rust toolchain on this PC). Both use the checks of a Portwatch install
/// (<see cref="PortwatchPackage"/>): each file goes where the runner loads it, nothing existing is replaced, loader and
/// proxy DLLs are refused, and the player sees the exact files before anything is written. Each install is recorded in
/// <see cref="PortwatchInstalls"/>, so the Portwatch page and a later removal know it. A build accepts only a plain Rust
/// library (<see cref="PortwatchSource.Check"/>), so nothing from the project runs on this PC while it builds.
/// VODKA, Vodka-RDNA, Gimzzy and MiniXS have their cards built here; the other runners' cards are in FoldersPage.axaml.
/// </summary>
public partial class MainWindow
{
    private sealed class RunnerModsCard
    {
        public required Border Card;
        public required TextBox PathBox;
        public required Control Install, Run;
        public required Button Build, Open, CountBadge;
        public required TextBlock CountText;
        public required TextBox List;
    }

    private static readonly (string Build, string Title)[] CodeRunnerCards =
        [("vodka", "VODKA"), ("vodka-rdna", "Vodka-RDNA"), ("gimmzy", "Gimzzy"), ("minixs", "MiniXS"), ("lmb", "Larp More Better")];

    private readonly Dictionary<string, RunnerModsCard> _runnerModCards = new();
    private readonly HashSet<string> _localModBusy = new();

    private static string RunnerTitle(string build) => build switch
    {
        "victory-bogdy" => "VIctory - Bogdy", "cnf-original" => "Original CNF", "cnf" => "LarpCity (Community)",
        _ => CodeRunnerCards.FirstOrDefault(c => c.Build == build).Title ?? build
    };

    // ---- The cards built in code ----------------------------------------------------------------------------------

    private void RefreshRunnerModCards()
    {
        if (ModsFoldersPanel == null) return;
        ApplyModFolderArt();
        if (_runnerModCards.Count == 0)
            foreach (var (build, title) in CodeRunnerCards)
            {
                var card = NewRunnerModsCard(build, title);
                _runnerModCards[build] = card;
                ModsFoldersPanel.Children.Add(card.Card);
            }
        var runners = PortwatchRunners();
        foreach (var (build, card) in _runnerModCards)
        {
            var runner = runners.FirstOrDefault(r => r.Build == build);
            // A runner that is not installed has nothing to show; its card comes back once it is installed.
            card.Card.IsVisible = runner != null;
            if (runner == null) continue;
            var folder = runner.Mods ?? Path.Combine(Path.GetDirectoryName(runner.Exe)!, "plugins");
            card.PathBox.Text = Win(folder);
            var count = 0;
            var text = Directory.Exists(folder) ? FileListText(folder, out count, filesOnly: false) : "";
            SetFolderCount(card.CountBadge, card.CountText, card.List, count, text);
            card.Install.IsEnabled = card.Build.IsEnabled = card.Run.IsEnabled = !_localModBusy.Contains(build);
        }
    }

    /// <summary>A runner's card, laid out as the XAML cards of FoldersPage (whose styles it uses).</summary>
    private RunnerModsCard NewRunnerModsCard(string build, string title)
    {
        static TextBlock Glyph(string glyph, params string[] classes)
        {
            var t = new TextBlock { Text = glyph };
            t.Classes.Add("Fa");
            foreach (var c in classes) t.Classes.Add(c);
            return t;
        }
        static StackPanel IconText(string glyph, string text, bool chevron = false)
        {
            var row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
            row.Children.Add(Glyph(glyph));
            row.Children.Add(new TextBlock { Text = Localizer.T(text) });
            if (chevron) row.Children.Add(Glyph("\uF078", "Chevron"));
            return row;
        }
        static TextBlock Text(string text, string cls)
        {
            var t = new TextBlock { Text = text };
            t.Classes.Add(cls);
            return t;
        }

        // Header: icon, title and kind, file-count badge (its flyout lists the files).
        var icon = new Border { Child = new TextBlock { Text = title.Length > 0 ? title[..1] : "M" } };
        icon.Classes.Add("FolderIcon");
        var art = new Border();
        art.Classes.Add("FolderArt");
        SetModFolderArt(icon, art, build);
        var heading = new StackPanel { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
        heading.Children.Add(Text(title, "FolderTitle"));
        heading.Children.Add(Text(Localizer.T("Runner mods folder"), "FolderKind"));
        var countText = new TextBlock();
        var countRow = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 7 };
        countRow.Children.Add(Glyph("\uF15B"));
        countRow.Children.Add(countText);
        var list = new TextBox { IsReadOnly = true };
        list.Classes.Add("ModList");
        var listBorder = new Border { Child = list };
        listBorder.Classes.Add("FolderList");
        var countBadge = new Button { Content = countRow, IsVisible = false, Flyout = new Flyout { Content = listBorder, Placement = PlacementMode.BottomEdgeAlignedRight } };
        countBadge.Classes.Add("FolderBadge");
        ToolTip.SetTip(countBadge, Localizer.T("Show the files in this folder"));
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        head.Classes.Add("FolderHead");
        head.Children.Add(icon);
        Grid.SetColumn(heading, 1);
        head.Children.Add(heading);
        Grid.SetColumn(countBadge, 2);
        head.Children.Add(countBadge);

        var desc = Localizer.T("Install local mod adds a mod file you have (.zip, .dll, .asi or .luau); Build from source builds a Rust mod from a source zip or folder.");
        var descText = Text(desc, "FolderDescription");
        ToolTip.SetTip(descText, desc + " " + Localizer.T("Each shows the files first and never replaces one."));

        // The path, with its copy button.
        var path = new TextBox { IsReadOnly = true, Theme = Dialogs.Theme("ModernTextBox") };
        path.Classes.Add("FolderPath");
        var copy = new Button { Content = Glyph("\uF0C5") };
        copy.Classes.Add("FolderCopy");
        ToolTip.SetTip(copy, Localizer.T("Copy the path"));
        copy.Click += (s, _) => Pages.FoldersPage.CopyPath(s);
        var pathField = new Grid();
        pathField.Classes.Add("FolderPathField");
        pathField.Children.Add(path);
        pathField.Children.Add(copy);

        // Open folder, Build from source, and ⋯ for Install local mod, Run program and Refresh.
        var open = new Button { Content = IconText("\uF07B", "Open folder"), Theme = Dialogs.Theme("PatriotBlueButton") };
        open.Classes.Add("FolderPrimary");
        open.Click += (_, _) =>
        {
            if (PortwatchRunners().FirstOrDefault(r => r.Build == build) is not { } r) return;
            var folder = r.Mods ?? Path.Combine(Path.GetDirectoryName(r.Exe)!, "plugins");
            Directory.CreateDirectory(folder);
            OpenFolder(folder);
        };
        var buildButton = new Button { Content = IconText("\uF121", "Build from source", chevron: true), Theme = Dialogs.Theme("SecondaryButton"), Tag = build };
        buildButton.Classes.Add("FolderSecondary");
        buildButton.Click += LocalModBuild_Click;
        var install = new MenuItem { Header = Localizer.T("Install local mod…"), Tag = build };
        install.Click += LocalModInstall_Click;
        var run = new MenuItem { Header = Localizer.T("Run program…"), Tag = build };
        run.Click += RunWindowsProgram_Click;
        ToolTip.SetTip(run, Localizer.T("Runs a mod's setup or tool (.exe) for this runner, in the launcher's Wine prefix."));
        var refresh = new MenuItem { Header = Localizer.T("Refresh") };
        refresh.Click += (_, _) => RefreshRunnerModCards();
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedRight };
        foreach (var item in new[] { install, run, refresh }) menu.Items.Add(item);
        var more = new Button { Content = Glyph("\uF141"), Theme = Dialogs.Theme("SecondaryButton"), Flyout = menu };
        more.Classes.Add("FolderMore");
        ToolTip.SetTip(more, Localizer.T("More"));
        var actions = new StackPanel();
        actions.Classes.Add("FolderActions");
        foreach (var b in new[] { open, buildButton, more }) actions.Children.Add(b);

        var stack = new StackPanel();
        foreach (Control c in new Control[] { head, descText, pathField, actions }) stack.Children.Add(c);
        var layers = new Panel();
        layers.Children.Add(art);
        layers.Children.Add(stack);
        var border = new Border { Child = layers };
        border.Classes.Add("FolderCard");
        return new RunnerModsCard
        {
            Card = border, PathBox = path, Install = install, Build = buildButton, Open = open, Run = run,
            CountBadge = countBadge, CountText = countText, List = list
        };
    }

    // ---- Install local mod ----------------------------------------------------------------------------------------

    /// <summary>The installed runner for <paramref name="build"/> when it is free; else says why not and returns null.</summary>
    private async Task<PortwatchRunner?> LocalRunnerAsync(string build)
    {
        var title = RunnerTitle(build);
        if (!PortwatchRunners().Any(r => r.Build == build))
        {
            await LocBox.Show(string.Format(Localizer.T("{0} is not installed, or its mods folder cannot be used. Install the runner first."), title),
                title, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        if (CheckPortwatchRunner(build) is { } runner) return runner;
        await LocBox.Show(string.Format(Localizer.T("{0} is running or the launcher is busy. Close the game and try again."), title),
            title, MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    internal async void LocalModInstall_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is string build)
        {
            await InstallLocalModFileAsync(build, sender as Button);
            return;
        }
        // The Mods page's button belongs to no runner: the player picks one of the installed runners.
        if (sender is not Button button) return;
        var runners = PortwatchRunners();
        if (runners.Count == 0)
        {
            await LocBox.Show(Localizer.T("No runner that takes mods is installed. Install a runner first."), Localizer.T("Install mod from file"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedRight };
        menu.Items.Add(new MenuItem { Header = Localizer.T("Install into which runner?"), IsEnabled = false });
        foreach (var runner in runners)
        {
            var item = new MenuItem { Header = RunnerTitle(runner.Build), IsEnabled = !_localModBusy.Contains(runner.Build) };
            var target = runner.Build;
            item.Click += async (_, _) => await InstallLocalModFileAsync(target, null);
            menu.Items.Add(item);
        }
        menu.ShowAt(button);
    }

    /// <summary>Asks for a mod file (.zip, .dll, .asi or .luau) and installs it into <paramref name="build"/>'s runner.</summary>
    private async Task InstallLocalModFileAsync(string build, Button? button)
    {
        if (_localModBusy.Contains(build)) return;
        if (await LocalRunnerAsync(build) == null) return;
        var path = await Dialogs.PickFileAsync(this, string.Format(Localizer.T("Choose a mod file for {0}"), RunnerTitle(build)),
            OperatingSystem.IsLinux() ? "Mods (zip, tar.gz, dll, asi, luau)" : "Mods (zip, dll, asi, luau)",
            OperatingSystem.IsLinux() ? ["*.zip", "*.tar.gz", "*.tgz", "*.dll", "*.asi", "*.luau"] : ["*.zip", "*.dll", "*.asi", "*.luau"],
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"));
        if (string.IsNullOrEmpty(path)) return;
        // A Real Miami Suite ZIP (installer/setup.json, bin, SHA256SUMS.txt): installed as its own installer would (MainWindow.RealFlorida.cs).
        if (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && await Task.Run(() => RealFloridaSetup.IsPackage(path)))
        {
            await InstallRealFloridaPackAsync(build, button, path);
            return;
        }
        await RunLocalModAsync(build, button, null, async runner =>
        {
            var name = Path.GetFileName(path);
            if (Path.GetExtension(name).ToLowerInvariant() is not (".zip" or ".dll" or ".asi" or ".luau")
                && !(OperatingSystem.IsLinux() && PortwatchPackage.IsTarball(name)))
                throw new InvalidDataException(Localizer.T("Choose a .zip, .dll, .asi or .luau file."));
            var package = await Task.Run(() =>
            {
                using var file = File.OpenRead(path);
                // The same limit as a PortWatch release download (PortwatchClient.MaxBytes): VC Network 1.9.0 is 148 MB.
                if (file.Length <= 0) throw new InvalidDataException(Localizer.T("The file is empty."));
                if (file.Length > PortwatchClient.MaxBytes)
                    throw new InvalidDataException(string.Format(Localizer.T("The file is too large ({0} MB). The launcher installs mod files of up to {1} MB."),
                        file.Length / (1024 * 1024), PortwatchClient.MaxBytes / (1024 * 1024)));
                return PortwatchPackage.Prepare(file, name, runner, CancellationToken.None);
            });
            return (package, name, Localizer.T("local file"), "");
        });
    }

    // ---- Build from source ----------------------------------------------------------------------------------------

    internal void LocalModBuild_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string build || _localModBusy.Contains(build)) return;
        var zip = new MenuItem { Header = Localizer.T("From a source zip…") };
        var folder = new MenuItem { Header = Localizer.T("From a source folder…") };
        zip.Click += async (_, _) => await BuildLocalSourceAsync(build, button, fromZip: true);
        folder.Click += async (_, _) => await BuildLocalSourceAsync(build, button, fromZip: false);
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        menu.Items.Add(zip);
        menu.Items.Add(folder);
        menu.ShowAt(button);
    }

    private async Task BuildLocalSourceAsync(string build, Button button, bool fromZip)
    {
        if (_localModBusy.Contains(build) || await LocalRunnerAsync(build) == null) return;
        var title = RunnerTitle(build);
        var tools = await Task.Run(PortwatchSource.FindToolchain);
        if (!tools.Ready)
        {
            await LocBox.Show(Localizer.T("To build mods from source, install first:") + "\n\n• " + string.Join("\n• ", tools.Missing)
                + "\n\n" + Localizer.T("Then try again."), "Build from source", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var source = fromZip
            ? await Dialogs.PickFileAsync(this, "Choose the mod's source zip", "Source zip", ["*.zip"])
            : await Dialogs.PickFolderAsync(this, "Choose the mod's source folder");
        if (string.IsNullOrEmpty(source)) return;

        await RunLocalModAsync(build, button, Localizer.T("Building…"), async runner =>
        {
            var work = Directory.CreateTempSubdirectory("al-build-").FullName;
            try
            {
                var src = Path.Combine(work, "src");
                await Task.Run(() =>
                {
                    if (fromZip)
                    {
                        using var archive = File.OpenRead(source);
                        // Say what the zip is before anything else: a built release is the common mix-up.
                        using (var look = new System.IO.Compression.ZipArchive(archive, System.IO.Compression.ZipArchiveMode.Read, leaveOpen: true))
                            if (PortwatchSource.NotSourceReason(look) is { } why) throw new InvalidDataException(why);
                        archive.Position = 0;
                        if (archive.Length > PortwatchSource.ArchiveLimit) throw new InvalidDataException(Localizer.T("The source zip is too large (over 64 MB). Source code is usually much smaller: check it is the source and not a built release."));
                        PortwatchSource.Extract(archive, src, CancellationToken.None);
                    }
                    else PortwatchSource.CopyFolder(source, src, CancellationToken.None);
                });
                var project = PortwatchSource.FindProject(src);
                var crate = PortwatchSource.Check(project);
                var dll = await PortwatchSource.BuildAsync(project, crate, tools, Path.Combine(work, "target"), CancellationToken.None);
                var name = crate + ".dll";
                var package = await Task.Run(() =>
                {
                    using var file = File.OpenRead(dll);
                    return PortwatchPackage.Prepare(file, name, runner, CancellationToken.None);
                });
                return (package, name, Localizer.T("built from source"),
                    Localizer.T("Built on this PC from the source you chose: there is no published SHA-256 to compare.") + "\n\n");
            }
            finally
            {
                try { Directory.Delete(work, recursive: true); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* a temporary folder */ }
            }
        });
    }

    // ---- Shared: review, install, record --------------------------------------------------------------------------

    /// <summary>
    /// Runs <paramref name="prepare"/> (which stages the files) with the runner's buttons busy, then shows the files,
    /// installs them on Yes and records the install. Errors are shown; nothing is written before the Yes.
    /// </summary>
    private async Task RunLocalModAsync(string build, Button? button, string? busyText,
        Func<PortwatchRunner, Task<(PortwatchPackage Package, string Name, string Version, string Note)>> prepare,
        string? recordId = null, string? imageUrl = null)
    {
        var title = RunnerTitle(build);
        if (await LocalRunnerAsync(build) is not { } runner) return;
        _localModBusy.Add(build);
        var content = button?.Content;
        if (button != null)
        {
            button.IsEnabled = false;
            if (busyText != null) button.Content = busyText;
        }
        PortwatchPackage? package = null;
        try
        {
            (package, var name, var version, var note) = await prepare(runner);
            var files = package.Paths.ToList();
            var ask = string.Format(Localizer.T("Install {0} into {1}? These files are added:"), name, title) + "\n\n"
                + string.Join("\n", files.Take(20)) + (files.Count > 20 ? "\n…" : "") + "\n\n" + note
                + (package.EnablesViseOverlay ? Localizer.T(PortwatchPackage.ViseOverlayText) + "\n\n" : "")
                + (package.CompanionText.Length > 0 ? package.CompanionText + "\n\n" : "")
                + Localizer.T("Only install mods from creators you trust. Mods can run code when you start the runner.");
            if (await LocBox.Show(ask, title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            var ready = package;
            var folders = await Task.Run(() => ready.Install(() => Dispatcher.UIThread.Invoke(() => CheckPortwatchRunner(build)), CancellationToken.None));
            // A hand install keeps matching catalog art in its record, so the card still has it when offline.
            imageUrl ??= LocalModImages.Find(name, _installedModsCatalog?.Mods, _installedModsGta6Listing);
            try
            {
                PortwatchInstalls.Add(new(recordId ?? "local:" + Path.GetFileNameWithoutExtension(name), name, build, runner.Name,
                    version, DateTimeOffset.Now, ready.Files.ToList(), folders.ToList(), ImageUrl: imageUrl));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* installed; only the record is missing */ }
            CnfLog($"{title} local mod installed: {string.Join(", ", files)}");
            await LocBox.Show(string.Format(Localizer.T("Installed into {0}:"), title) + "\n" + string.Join("\n", files.Take(12)) + (files.Count > 12 ? "\n…" : "")
                + (ready.OverlayResult != "" ? "\n\n" + Localizer.T(ready.OverlayResult) : ""),
                title, MessageBoxButton.OK, ready.OverlayNotEnabled ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or TimeoutException
                                      or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            await LocBox.Show(Localizer.T("The mod was not installed:") + " " + ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            package?.Dispose();
            _localModBusy.Remove(build);
            if (button != null)
            {
                button.Content = content;
                button.IsEnabled = true;
            }
            RefreshRunnerModCards();
        }
    }

    // ---- Run a Windows program --------------------------------------------------------------------------------------

    /// <summary>
    /// Runs a program the player picks (a mod's setup or tool) in the launcher's own Wine prefix, through the Proton the
    /// games use, so it sees the runners where they are (C:\users\steamuser\AppData\Local\…). Started for a runner (its
    /// card, or the runner picked from the page's button), it starts in that runner's folder and the folder is copied for
    /// the program's folder picker. Its output shows in a log window and is kept in logs/mod-NAME.log; afterwards the mods
    /// folders are looked at again, so what it installed shows.
    /// </summary>
    internal async void RunWindowsProgram_Click(object? sender, RoutedEventArgs e)
    {
        const string title = "Run a Windows program";
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        // The runner: the card's, else the one the player picks (Cancel runs it without one).
        string? folder = null, runnerName = null;
        if ((sender as Control)?.Tag is string build)
        {
            if (PortwatchRunners().FirstOrDefault(r => r.Build == build) is { } r)
            {
                folder = Path.GetDirectoryName(r.Exe);
                runnerName = r.Name;
            }
        }
        else if (ModTargetsWithExe() is { Count: > 0 } targets)
        {
            if (await AskModInstallAsync(title, targets, ask: "Which runner is the program for? (Cancel runs it without one.)") is { } picked)
            {
                folder = picked.Target.RootDir;
                runnerName = picked.Target.Name;
            }
        }

        var exe = await Dialogs.PickFileAsync(this, "Choose the program to run", "Windows programs (.exe)", ["*.exe"],
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"));
        if (string.IsNullOrEmpty(exe)) return;
        if (!Path.GetExtension(exe).Equals(".exe", StringComparison.OrdinalIgnoreCase))
        {
            await LocBox.Show("Choose a Windows program (.exe). PowerShell scripts (.ps1) cannot run under Proton.", title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var ask = string.Format(Localizer.T("Run {0} in the launcher's Wine prefix?"), Path.GetFileName(exe)) + "\n\n"
            + Localizer.T("It can read and change your runners and their mods there. Only run programs from creators you trust.");
        if (folder != null)
        {
            try { if (Clipboard != null) await Clipboard.SetTextAsync(Win(folder)); }
            catch (Exception) { /* no clipboard: the path is shown */ }
            ask += "\n\n" + string.Format(Localizer.T("If it asks for the {0} folder, paste this (it is copied): {1}"), runnerName, Win(folder));
        }
        if (await LocBox.Show(ask, title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        CnfLog($"Running {exe}" + (runnerName != null ? $" for {runnerName}" : ""));
        await RunModScriptAsync(Path.GetFileNameWithoutExtension(exe), new ModScript(exe, [], folder ?? Path.GetDirectoryName(exe)!));
        RefreshRunnerModCards();
        foreach (var refresh in _modRefreshers) refresh();
    }

    /// <summary>
    /// A mod's own installer (PortWatch's Install on a mod that brings one, such as Real Car Logos' logos-installer.exe),
    /// run in the log window with an answer box. Such installers ask for the game folder and the runner's mods folder:
    /// both are shown, in the form Wine gives them, and the mods folder is copied to paste.
    /// </summary>
    private async Task RunCreatorSetupAsync(PortwatchRunner runner, string exe, string folder)
    {
        var mods = runner.Mods ?? System.IO.Path.Combine(System.IO.Path.GetDirectoryName(runner.Exe)!, "mods");
        try { if (Clipboard != null) await Clipboard.SetTextAsync(Win(mods)); }
        catch (Exception) { /* no clipboard: the path is shown */ }
        var hints = new List<string>
        {
            string.Format(Localizer.T("Installing for {0}. Type an answer in the box below and press Enter."), runner.Name),
            string.Format(Localizer.T("If it asks for the game folder (the one with game_scarlett_master.exe): {0}"),
                string.IsNullOrWhiteSpace(_config.GameFolder) ? Localizer.T("set it in Settings first") : Win(_config.GameFolder)),
            string.Format(Localizer.T("If it asks for the mods folder (copied, paste it): {0}"), Win(mods)),
            string.Format(Localizer.T("The mod stays unpacked in {0}: its uninstaller is there."), Win(folder)),
        };
        CnfLog($"Running the installer of a mod for {runner.Name}: {exe}");
        await RunModScriptAsync(System.IO.Path.GetFileNameWithoutExtension(exe), new ModScript(exe, [], folder), hints);
        RefreshRunnerModCards();
        foreach (var refresh in _modRefreshers) refresh();
    }
}
