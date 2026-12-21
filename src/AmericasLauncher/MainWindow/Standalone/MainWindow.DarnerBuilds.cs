// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Darner page: the kept builds of darner.exe (switch, roll back, which one was preloaded) and the progress of a
/// shader preload. The files and their notes are in <see cref="RunnerBuildStore"/>.
/// </summary>
public partial class MainWindow
{
    private RunnerBuildStore? _nvBuildStore;
    private RunnerBuildStore NvBuilds => _nvBuildStore ??= new RunnerBuildStore(Path.Combine(Paths.Root, "darner-builds"));

    // Builds the "preload first?" question was asked for since the launcher started: asked once each.
    private readonly HashSet<string> _nvPreloadAsked = new();

    /// <summary>The name a darner.exe gets that was in the game folder without the launcher knowing where it is from.</summary>
    private static string NvFoundName(string exe) =>
        $"darner.exe of {File.GetLastWriteTime(exe).ToString("d MMM HH:mm", CultureInfo.InvariantCulture)}";

    // Files of the game folder that were looked at since the launcher started (path, size and time), and builds
    // whose own name was looked for: each is read once, not at every refresh.
    private readonly HashSet<(string, long, DateTime)> _nvFolderSeen = new();
    private readonly HashSet<string> _nvNameTried = new();

    /// <summary>
    /// Keeps every darner-NAME.exe that lies next to darner.exe in the game folder as the build NAME: builds the
    /// user set aside by hand show up by themselves.
    /// </summary>
    private void NvImportFolderBuilds()
    {
        if (!Directory.Exists(_config.NvidiaFolder)) return;
        try
        {
            foreach (var file in Directory.EnumerateFiles(_config.NvidiaFolder, "darner*.exe").OrderBy(f => f, StringComparer.Ordinal))
            {
                if (string.Equals(Path.GetFileName(file), "darner.exe", StringComparison.OrdinalIgnoreCase)) continue;
                var info = new FileInfo(file);
                if (!_nvFolderSeen.Add((file, info.Length, info.LastWriteTimeUtc))) continue;
                NvBuilds.AddFromFolder(file, NvNameFromFile(file));
            }
            // Official releases kept under a file's name ("stock-v2026...") by an earlier version: "Darner v2026...".
            foreach (var build in NvBuilds.Builds.ToList())
            {
                if (RunnerBuildName.Display(build.Name) is var shown && shown != build.Name) NvBuilds.Rename(build, shown);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NvidiaLog("Could not read the builds in the game folder: " + ex.Message);
        }
    }

    /// <summary>The name for a darner.exe nothing else names: the one compiled into it, else its time.</summary>
    private string NvOwnName(string exe) =>
        RunnerBuildName.Detect(exe, NvBuilds.Builds.Select(b => b.Name)) is { } own ? RunnerBuildName.Display(own) : NvFoundName(exe);

    /// <summary>The build that darner.exe in the game folder is; kept first when the launcher has not seen it yet.</summary>
    private RunnerBuild? NvActiveBuild()
    {
        if (!NvidiaInstalled) return null;
        try
        {
            NvImportFolderBuilds();
            var active = NvBuilds.ActiveFor(NvidiaExe) ?? NvBuilds.Add(NvidiaExe, NvOwnName(NvidiaExe), "found");
            // Kept by an earlier version under its time: named properly now.
            if (active.Source == "found" && active.Name.StartsWith("darner.exe of ", StringComparison.Ordinal) && _nvNameTried.Add(active.Sha256) &&
                RunnerBuildName.Detect(NvidiaExe, NvBuilds.Builds.Select(b => b.Name)) is { } own)
                NvBuilds.Rename(active, RunnerBuildName.Display(own));
            return active;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NvidiaLog("Could not keep a copy of darner.exe: " + ex.Message);
            return null;
        }
    }

    private static string NvDay(DateTime utc) => utc.ToLocalTime().ToString("d MMM", CultureInfo.InvariantCulture);

    private void RefreshNvBuilds()
    {
        if (NvBuildsPanel == null) return;
        var active = NvActiveBuild();
        // The build in use first, then by name with the highest number on top (marie-src-5 above marie-src-4).
        var builds = NvBuilds.Builds
            .OrderByDescending(b => b == active)
            .ThenByDescending(b => NvSortKey(b.Name), StringComparer.OrdinalIgnoreCase)
            .ToList();
        var idle = !_nvidiaBusy && !_nvidiaRunning;

        NvBuildsSection.IsVisible = builds.Count > 0;
        NvBuildManageButton.Content = NvBuildsPanel.IsVisible ? "Hide the list" : "Manage builds";
        _nvBuildBoxLoading = true;
        try
        {
            NvBuildBox.Items.Clear();
            foreach (var build in builds)
                NvBuildBox.Items.Add(new ComboBoxItem { Content = NvBuildLine(build), Tag = build });
            NvBuildBox.SelectedIndex = active == null ? -1 : builds.IndexOf(active);
            NvBuildBox.PlaceholderText = Localizer.T("No build in the game folder: choose one");
            NvBuildBox.IsEnabled = idle;
        }
        finally { _nvBuildBoxLoading = false; }
        var previous = NvBuilds.Previous;
        NvBuildRollbackButton.IsVisible = previous != null && previous != active;
        NvBuildRollbackButton.IsEnabled = idle;
        if (previous != null) ToolTip.SetTip(NvBuildRollbackButton, $"Back to the build that was in use before: {previous.Name}");
        NvBuildAddButton.IsEnabled = idle;

        NvBuildsPanel.Children.Clear();
        foreach (var build in builds)
            NvBuildsPanel.Children.Add(NvBuildRow(build, build == active, idle));
    }

    private bool _nvBuildBoxLoading;

    /// <summary>A name with its numbers padded, so that names sort by their numbers (10 after 9).</summary>
    internal static string NvSortKey(string name) =>
        System.Text.RegularExpressions.Regex.Replace(name, @"\d+", m => m.Value.PadLeft(10, '0'));

    /// <summary>A build as one line of the drop-down: its name, and whether it still needs a preload.</summary>
    private static string NvBuildLine(RunnerBuild build) =>
        build.Name + (build.PreloadedUtc is { } preloaded ? $"   ·   preloaded {NvDay(preloaded)}" : "   ·   not preloaded yet") +
        (build.LastRunUtc is { } run ? $"   ·   last played {NvDay(run)}" : "");

    /// <summary>Choosing a build in the drop-down puts it in use (after the question a build without a preload asks).</summary>
    internal async void NvBuildBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_nvBuildBoxLoading || (NvBuildBox.SelectedItem as ComboBoxItem)?.Tag is not RunnerBuild build) return;
        if (NvidiaInstalled && NvBuilds.ActiveFor(NvidiaExe) == build) return;
        await NvUseBuildAsync(build);
        RefreshNvBuilds();   // answered No, or it failed: the drop-down shows the build that is in use again
    }

    internal void NvBuildManage_Click(object? sender, RoutedEventArgs e)
    {
        NvBuildsPanel.IsVisible = !NvBuildsPanel.IsVisible;
        NvBuildManageButton.Content = NvBuildsPanel.IsVisible ? "Hide the list" : "Manage builds";
    }

    private Control NvBuildRow(RunnerBuild build, bool active, bool idle)
    {
        var name = new TextBlock
        {
            Text = build.Name, FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#F8FAFC"),
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        var notes = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 0) };
        void Note(string text, string color)
        {
            if (notes.Children.Count > 0)
                notes.Children.Add(new TextBlock { Text = "  ·  ", FontSize = 11.5, Foreground = Dialogs.Hex("#475569") });
            notes.Children.Add(new TextBlock { Text = text, FontSize = 11.5, Foreground = Dialogs.Hex(color) });
        }
        if (active) Note("In use", "#86EFAC");
        if (build.PreloadedUtc is { } preloaded) Note($"Preloaded {NvDay(preloaded)}", "#94A3B8");
        else Note("Not preloaded yet", "#FBBF24");
        if (build.LastRunUtc is { } run)
            Note(build.LastRunMinutes > 0 ? $"Last played {NvDay(run)}, {build.LastRunMinutes} min" : $"Last started {NvDay(run)}", "#94A3B8");
        Note(build.Source switch { "release" => "Release", "found" => "Found in the game folder", _ => "Added from a file" }, "#94A3B8");
        Note($"{build.Size / 1048576.0:0.0} MB", "#94A3B8");

        Button Small(string text, string tip, bool enabled, Func<Task> click)
        {
            var button = new Button
            {
                Content = text, Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(8, 0, 0, 0), IsEnabled = enabled, VerticalAlignment = VerticalAlignment.Center,
                [ToolTip.TipProperty] = tip
            };
            button.Click += async (_, _) => await click();
            return button;
        }
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        buttons.Children.Add(Small("Use", "Puts this build in the game folder as darner.exe.", idle && !active, () => NvUseBuildAsync(build)));
        if (build.PreloadedUtc == null)
            buttons.Children.Add(_nvQueue.Contains(build.Sha256)
                ? Small("Waiting", "This build waits for its preload: it starts when nothing else is running.", false, () => Task.CompletedTask)
                : Small("Preload", "Makes this build's shaders in the background, without starting the game. Takes several minutes; Stop ends it.",
                    !_nvidiaBusy, () => NvPreloadBuildAsync(build)));
        buttons.Children.Add(build.PreloadedUtc == null
            ? Small("Mark as preloaded", "For a build whose shaders you preloaded before the launcher kept track: it is not asked about again.",
                true, () => NvMarkPreloadedAsync(build, DateTime.UtcNow))
            : Small("Not preloaded", "Takes the mark away, for when the shader cache was cleared or the graphics driver changed.",
                true, () => NvMarkPreloadedAsync(build, null)));
        buttons.Children.Add(Small("Rename", "Gives this build another name.", true, () => NvRenameBuildAsync(build)));
        buttons.Children.Add(Small("Delete", active ? "The build in use cannot be deleted here." : "Deletes the kept copy of this build.",
            idle && !active, () => NvDeleteBuildAsync(build)));

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(name);
        text.Children.Add(notes);
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        grid.Children.Add(text);
        Grid.SetColumn(buttons, 1);
        grid.Children.Add(buttons);
        return new Border
        {
            Background = Dialogs.Hex(active ? "#14251C" : "#141822"),
            BorderBrush = Dialogs.Hex(active ? "#166534" : "#273145"),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12, 8), Margin = new Thickness(0, 0, 0, 6), Child = grid
        };
    }

    /// <summary>The folder darner.exe goes into: the one of the last install, else asked for (it is the game folder).</summary>
    private async Task<string?> NvFolderAsync()
    {
        if (Directory.Exists(_config.NvidiaFolder)) return _config.NvidiaFolder;
        var folder = await Dialogs.PickFolderAsync(this, "Choose the folder with your game files and exe", _config.GameFolder);
        if (string.IsNullOrWhiteSpace(folder)) return null;
        _config.NvidiaFolder = folder;
        _configService.Save(_config);
        return folder;
    }

    private async Task NvUseBuildAsync(RunnerBuild build)
    {
        if (_nvidiaBusy || _nvidiaRunning)
        {
            await LocBox.Show("Stop the game before switching to another build.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (await NvFolderAsync() is not { } folder) return;
        if (build.PreloadedUtc == null &&
            await LocBox.Show(
                $"\"{build.Name}\" has not been preloaded on this PC yet. Its first start needs a shader preload, which takes several minutes.\n\nSwitch to it?",
                "Darner", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        var exe = Path.Combine(folder, "darner.exe");
        try
        {
            NvBuilds.Activate(build, exe, File.Exists(exe) && NvBuilds.ActiveFor(exe) == null ? NvOwnName(exe) : "");
            _config.NvidiaTag = build.Tag;
            _configService.Save(_config);
            NvidiaLog($"Now in use: {build.Name} ({Win(exe)})." +
                      (build.PreloadedUtc == null ? " Tick \"Preload shaders\" before its first start." : ""));
        }
        catch (Exception ex)
        {
            await LocBox.Show("Could not switch to this build: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateNvidiaState();
    }

    internal async void NvBuildRollback_Click(object? sender, RoutedEventArgs e)
    {
        if (NvBuilds.Previous is { } previous) await NvUseBuildAsync(previous);
    }

    private Task NvMarkPreloadedAsync(RunnerBuild build, DateTime? whenUtc)
    {
        NvBuilds.MarkPreloaded(build, whenUtc);
        UpdateNvidiaState();
        return Task.CompletedTask;
    }

    private async Task NvRenameBuildAsync(RunnerBuild build)
    {
        var name = await AskText("Rename the build", "Name:", build.Name);
        if (string.IsNullOrWhiteSpace(name) || name.Trim() == build.Name) return;
        NvBuilds.Rename(build, name);
        UpdateNvidiaState();
    }

    private async Task NvDeleteBuildAsync(RunnerBuild build)
    {
        if (await LocBox.Show($"Delete the kept copy of \"{build.Name}\"?", "Darner", MessageBoxButton.YesNo, MessageBoxImage.Question)
            != MessageBoxResult.Yes) return;
        NvBuilds.Remove(build);
        UpdateNvidiaState();
    }

    /// <summary>Add a build from a file: one or more exe files become builds, named after the files.</summary>
    internal async void NvBuildAdd_Click(object? sender, RoutedEventArgs e)
    {
        var options = new FilePickerOpenOptions
        {
            Title = Localizer.T("Choose the darner.exe builds to keep"), AllowMultiple = true,
            FileTypeFilter = [new FilePickerFileType("darner.exe (*.exe)") { Patterns = ["*.exe", "*.EXE", "*.Exe"] }, FilePickerFileTypes.All]
        };
        var start = Directory.Exists(_config.NvidiaFolder) ? _config.NvidiaFolder : _config.GameFolder;
        if (Directory.Exists(start)) options.SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(start);
        var picked = await StorageProvider.OpenFilePickerAsync(options);
        var added = 0;
        var fresh = new List<RunnerBuild>();
        foreach (var path in picked.Select(f => f.TryGetLocalPath()).OfType<string>())
        {
            try
            {
                var before = NvBuilds.Builds.Count;
                var build = NvBuilds.Add(path, NvNameFromFile(path, NvBuilds.Builds.Select(b => b.Name)), "file");
                if (NvBuilds.Builds.Count > before) { added++; fresh.Add(build); }
                else NvidiaLog($"{Path.GetFileName(path)} is already kept as \"{build.Name}\".");
            }
            catch (Exception ex)
            {
                NvidiaLog($"Could not add {Path.GetFileName(path)}: {ex.Message}");
            }
        }
        if (added > 0) NvidiaLog($"Added {added} build(s). Press Use on the one to play with.");
        UpdateNvidiaState();
        if (_config.PreloadNewBuilds)
            foreach (var build in fresh) NvQueuePreload(build, byHand: false);
    }

    /// <summary>"darner-marie-src-4.exe" is "marie-src-4"; a plain "darner.exe" has the name compiled into it, else its time.</summary>
    internal static string NvNameFromFile(string path, IEnumerable<string>? knownNames = null)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        if (name.StartsWith("darner", StringComparison.OrdinalIgnoreCase)) name = name["darner".Length..].TrimStart('-', '_', ' ', '.');
        if (name.Length == 0) name = RunnerBuildName.Detect(path, knownNames ?? []) ?? "";
        return name.Length > 0 ? RunnerBuildName.Display(name) : NvFoundName(path);
    }

    // ---- Preload progress ---------------------------------------------------------------------------------------

    private readonly object _nvPreloadLock = new();
    private PreloadProgress? _nvPreload;          // non-null while a start with "Preload shaders" runs
    private RunnerBuild? _nvPreloadBuild;
    private DateTime _nvPreloadStarted;
    private bool _nvPreloadDone;                  // the finish was handled
    private DateTime _nvPreloadShown;

    private void NvBeginPreload(RunnerBuild? build)
    {
        lock (_nvPreloadLock)
        {
            _nvPreload = new PreloadProgress();
            _nvPreloadBuild = build;
            _nvPreloadStarted = DateTime.UtcNow;
            _nvPreloadDone = false;
        }
        NvPreloadCard.IsVisible = true;
        NvRenderPreload();
    }

    /// <summary>A line darner.exe printed (any thread).</summary>
    private void NvNotePreload(string line)
    {
        lock (_nvPreloadLock) _nvPreload?.Note(line, DateTime.UtcNow);
    }

    /// <summary>From the log timer: shows the progress about twice a second, and handles the finish once.</summary>
    private void NvPreloadTick()
    {
        if (_nvPreload == null || DateTime.UtcNow - _nvPreloadShown < TimeSpan.FromMilliseconds(500)) return;
        NvRenderPreload();
    }

    private void NvRenderPreload()
    {
        bool finished;
        lock (_nvPreloadLock)
        {
            if (_nvPreload is not { } p) return;
            _nvPreloadShown = DateTime.UtcNow;
            NvPreloadStepText.Text = p.StepText;
            NvPreloadBar.Value = p.Percent;
            NvPreloadCountText.Text = p.Step == 0
                ? "Reading what earlier runs left. The first count can take a minute to show."
                : p.CountText(DateTime.UtcNow);
            finished = p.Finished && !_nvPreloadDone;
            if (finished) _nvPreloadDone = true;
        }
        if (finished) NvPreloadFinished();
    }

    private void NvPreloadFinished()
    {
        var minutes = Math.Max(1, (int)Math.Round((DateTime.UtcNow - _nvPreloadStarted).TotalMinutes));
        var build = _nvPreloadBuild;
        if (build != null) NvBuilds.MarkPreloaded(build, DateTime.UtcNow);
        NvidiaLog($"Shader preload finished after about {minutes} min" + (build != null ? $": \"{build.Name}\" is marked as preloaded." : "."));
        NvPreloadCard.IsVisible = false;
        if (!IsActive) Notify("Darner: shaders are preloaded", $"It took about {minutes} min. The game is ready.");
        RefreshNvBuilds();
    }

    /// <summary>The start that preloaded has ended (by itself with <paramref name="exitCode"/>, or stopped: null).</summary>
    private void NvEndPreload(int? exitCode)
    {
        bool whole;
        lock (_nvPreloadLock)
        {
            if (_nvPreload is not { } p) return;
            // The closing line was not seen, but the last step was counted to its end and darner.exe ended well.
            whole = !_nvPreloadDone && exitCode == 0 && p.Step == PreloadProgress.Steps && p.Total > 0 && p.Done >= p.Total - 1;
            if (whole) _nvPreloadDone = true;
        }
        if (whole) NvPreloadFinished();
        else if (!_nvPreloadDone)
            NvidiaLog("The preload did not finish. What it made is kept: the next preload goes on from there.");
        lock (_nvPreloadLock) { _nvPreload = null; _nvPreloadBuild = null; }
        NvPreloadCard.IsVisible = false;
    }

    /// <summary>A desktop notification (Linux, when notify-send is there): for work that ends while the user looks elsewhere.</summary>
    private static void Notify(string title, string text)
    {
        if (!OperatingSystem.IsLinux() || LinuxPlatform.FindTool("notify-send") is not { } tool) return;
        try
        {
            var psi = new ProcessStartInfo(tool) { UseShellExecute = false, CreateNoWindow = true };
            foreach (var arg in new[] { "-a", "Americas Launcher", title, text }) psi.ArgumentList.Add(arg);
            using var _ = Process.Start(psi);
        }
        catch (Exception) { /* only a convenience */ }
    }
}
