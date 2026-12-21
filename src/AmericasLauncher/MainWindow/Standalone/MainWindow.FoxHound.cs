// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// FoxHound (github.com/readmet3xt-lab/foxhound): a standalone program. The launcher only downloads, unpacks and starts
// it; its settings stay in its own window and its own files (%LOCALAPPDATA%\foxhound, %LOCALAPPDATA%\victory).
public partial class MainWindow
{
    private const string FoxHoundRepo = "readmet3xt-lab/foxhound";
    private const string FoxHoundZipName = "foxhound-windows-x64.zip";

    private bool _foxBusy;
    private string? _foxNote;   // the last result or problem, shown instead of the default status line

    private static string FoxHoundRoot => Path.Combine(Paths.Root, "foxhound");
    private static string FoxHoundExe => Path.Combine(FoxHoundRoot, "Foxhound.exe");
    private static bool FoxHoundInstalled => File.Exists(FoxHoundExe);

    private void UpdateFoxHoundState()
    {
        if (FoxHoundStatusText == null) return;
        if (!_foxBusy)
        {
            if (_foxNote != null) FoxHoundStatusText.Text = _foxNote;
            else FoxHoundStatusText.Text = FoxHoundInstalled
                ? $"Installed in {Win(FoxHoundRoot)}" + (string.IsNullOrEmpty(_config.FoxHoundTag) ? "" : $" (release {_config.FoxHoundTag})")
                : "Not installed yet. Click Install.";
        }
        FoxHoundInstallButton.IsEnabled = !_foxBusy;
        FoxHoundCheckButton.IsEnabled = !_foxBusy && FoxHoundInstalled;
        FoxHoundOpenButton.IsEnabled = !_foxBusy && FoxHoundInstalled;
        UpdateStandaloneState();
        RefreshUpdateBadges();
        ApplyPlayLock();
    }

    /// <summary>The newest release's tag and the download address of the Windows zip (empty when the release has none).</summary>
    private static async Task<(string Tag, string Url)> GetLatestFoxHoundAsync()
    {
        using var resp = await NvidiaHttp.GetAsync($"https://api.github.com/repos/{FoxHoundRepo}/releases/latest");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        var tag = JsonText(root, "tag_name");
        var url = "";
        if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray())
                if (string.Equals(JsonText(asset, "name"), FoxHoundZipName, StringComparison.OrdinalIgnoreCase))
                    url = JsonText(asset, "browser_download_url");
        return (tag, url);
    }

    /// <summary>Every release that has the Windows zip, newest first. Prereleases (experimental) are included.</summary>
    private static async Task<List<(string Tag, string Url, bool Prerelease)>> FoxHoundReleasesAsync()
    {
        var list = new List<(string Tag, string Url, bool Prerelease)>();
        using var resp = await NvidiaHttp.GetAsync($"https://api.github.com/repos/{FoxHoundRepo}/releases?per_page=30");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.TryGetProperty("draft", out var draft) && draft.ValueKind == System.Text.Json.JsonValueKind.True) continue;
            var tag = JsonText(rel, "tag_name");
            var pre = rel.TryGetProperty("prerelease", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.True;
            var url = "";
            if (rel.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var asset in assets.EnumerateArray())
                    if (string.Equals(JsonText(asset, "name"), FoxHoundZipName, StringComparison.OrdinalIgnoreCase))
                        url = JsonText(asset, "browser_download_url");
            if (tag.Length == 0 || url.Length == 0) continue;
            list.Add((tag, url, pre));
        }
        return list;
    }

    /// <summary>Install / Install ▾: the menu with Install last and Install old.</summary>
    internal void FoxHoundInstall_Click(object? sender, RoutedEventArgs e) => FoxHoundInstallMenu.IsOpen = true;

    /// <summary>Install last: the newest stable release only (GitHub's "latest" never returns a prerelease).</summary>
    internal async void FoxHoundInstallLast_Click(object? sender, RoutedEventArgs e)
    {
        FoxHoundInstallMenu.IsOpen = false;
        await FoxHoundInstallAsync(null, null);
    }

    /// <summary>Install old: lists every release, experimental ones included, and installs the one picked.</summary>
    internal async void FoxHoundInstallOld_Click(object? sender, RoutedEventArgs e)
    {
        FoxHoundInstallMenu.IsOpen = false;
        if (_foxBusy) return;
        _foxBusy = true;
        _foxNote = null;
        FoxHoundStatusText.Text = Localizer.T("Loading releases...");
        UpdateFoxHoundState();
        List<(string Tag, string Url, bool Prerelease)> releases;
        try { releases = await FoxHoundReleasesAsync(); }
        catch (Exception ex)
        {
            _foxNote = string.Format(Localizer.T("Could not load the FoxHound releases: {0}"), ex.Message);
            return;
        }
        finally
        {
            _foxBusy = false;
            UpdateFoxHoundState();
        }

        if (releases.Count == 0)
        {
            await LocBox.Show(Localizer.T("No releases with a foxhound zip were found."), "Install old", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var list = new StackPanel();
        foreach (var (tag, url, pre) in releases)
        {
            var installed = string.Equals(tag, _config.FoxHoundTag, StringComparison.OrdinalIgnoreCase);
            var label = tag + (pre ? "  " + Localizer.T("(experimental)") : "") + (installed ? "  " + Localizer.T("(installed)") : "");
            var button = new Button
            {
                Content = label,
                Theme = Dialogs.Theme("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                [ToolTip.TipProperty] = tag
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await FoxHoundInstallAsync(tag, url);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new Control[] { Txt(Localizer.T("Choose a FoxHound release to download:"), 14, "#F8FAFC"), scroll }, close);
        await Dialogs.ShowAsync(win, this);
    }

    /// <summary>Downloads the zip of the given release (or, without one, the newest stable release) and unpacks it.</summary>
    private async Task FoxHoundInstallAsync(string? pickedTag, string? pickedUrl)
    {
        if (_foxBusy) return;
        _foxBusy = true;
        _foxNote = null;
        FoxHoundStatusText.Text = "Downloading FoxHound...";
        UpdateFoxHoundState();
        // In a new folder only this user can open: the temp folder is shared on Linux.
        var temp = Directory.CreateTempSubdirectory("AmericasLauncher-foxhound-").FullName;
        var part = Path.Combine(temp, "foxhound.zip");
        try
        {
            var (tag, url) = pickedTag == null || pickedUrl == null ? await GetLatestFoxHoundAsync() : (pickedTag, pickedUrl);
            if (url.Length == 0)
                throw new InvalidOperationException($"the latest release has no {FoxHoundZipName}. Use the Releases page.");

            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var input = await resp.Content.ReadAsStreamAsync();
                await using var output = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None);
                await input.CopyToAsync(output);
            }

            // The old copy is replaced. Its settings are not in this folder (they are in %LOCALAPPDATA%\foxhound).
            FoxHoundStatusText.Text = "Unpacking...";
            if (Directory.Exists(FoxHoundRoot)) Directory.Delete(FoxHoundRoot, recursive: true);
            Directory.CreateDirectory(FoxHoundRoot);
            ZipFile.ExtractToDirectory(part, FoxHoundRoot, overwriteFiles: true);

            // A zip that wraps everything in one folder is unpacked one level down instead.
            if (!File.Exists(FoxHoundExe))
            {
                var inner = Directory.GetDirectories(FoxHoundRoot).FirstOrDefault(d => File.Exists(Path.Combine(d, "Foxhound.exe")));
                if (inner == null) throw new InvalidOperationException("Foxhound.exe was not found in the zip.");
                foreach (var entry in Directory.GetFileSystemEntries(inner))
                    Directory.Move(entry, Path.Combine(FoxHoundRoot, Path.GetFileName(entry)));
                Directory.Delete(inner);
            }

            _config.FoxHoundTag = tag;
            _configService.Save(_config);
            _foxNote = null;
        }
        catch (Exception ex)
        {
            _foxNote = "Install failed: " + ex.Message;
        }
        finally
        {
            try { Directory.Delete(temp, recursive: true); } catch { /* temp folder */ }
            _foxBusy = false;
            UpdateFoxHoundState();
        }
    }

    internal async void FoxHoundCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_foxBusy) return;
        _foxBusy = true;
        _foxNote = null;
        FoxHoundStatusText.Text = "Checking for updates...";
        UpdateFoxHoundState();
        try
        {
            var (tag, _) = await GetLatestFoxHoundAsync();
            NoteLatestRelease(FoxHoundReleaseKey, tag);
            _foxNote = tag.Length == 0 ? "Could not read the latest release."
                : string.Equals(tag, _config.FoxHoundTag, StringComparison.OrdinalIgnoreCase) ? $"Up to date (release {tag})."
                : string.IsNullOrEmpty(_config.FoxHoundTag) ? $"Latest release: {tag}. Click Install to download it."
                : $"A new release is available ({_config.FoxHoundTag} -> {tag}). Click Install to update.";
        }
        catch
        {
            _foxNote = "Could not check for updates (offline?).";
        }
        finally
        {
            _foxBusy = false;
            UpdateFoxHoundState();
        }
    }

    internal async void FoxHoundOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (!FoxHoundInstalled) return;
        try
        {
            if (!await Platforms.Current.PrepareAsync(line => { _foxNote = line; UpdateFoxHoundState(); }, CancellationToken.None)) return;
            // Settings > Launch options for FoxHound: the extra arguments and environment variables set there.
            var options = _launchStore.Get(FoxHoundOptionsId);
            var psi = Platforms.Current.ExeStartInfo(FoxHoundExe, LaunchOptionsService.ComposeArgs("", options), FoxHoundRoot);
            LaunchOptionsService.Apply(psi.Environment, LaunchOptionsService.ResolveEnv(options, FoxHoundRoot, _config.GameFolder, _config.GameExe,
                line => { _foxNote = line; UpdateFoxHoundState(); }, Platforms.Current.ToRunnerPath));
            using var _ = Process.Start(psi);
        }
        catch (Exception ex)
        {
            _foxNote = "Could not start Foxhound.exe: " + ex.Message;
            UpdateFoxHoundState();
        }
    }

    internal void FoxHoundReleases_Click(object? sender, RoutedEventArgs e) =>
        Platforms.Current.OpenUrl($"https://github.com/{FoxHoundRepo}/releases");
}

// ---- FoxHound settings: %LOCALAPPDATA%\foxhound\launcher.ini (the file its own window writes) ----
public partial class MainWindow
{
    private static string FoxIniPath => Path.Combine(
        Platforms.Current.RunnerLocalAppData, "foxhound", "launcher.ini");

    // Values in this file are paths with doubled backslashes (C:\\Game6\\...).
    private static readonly string[] FoxPathKeys = { "game_exe", "streamline_dir" };

    private static string? FoxGet(IReadOnlyList<string> lines, string key)
    {
        string? value = null;
        foreach (var line in lines)
        {
            var eq = line.IndexOf('=');
            if (eq <= 0 || line[..eq].Trim() != key) continue;
            value = line[(eq + 1)..];   // the last line of a key wins
        }
        if (value == null) return null;
        return FoxPathKeys.Contains(key) ? value.Replace("\\\\", "\\") : value;
    }

    private static void FoxSet(List<string> lines, string key, string value)
    {
        var stored = FoxPathKeys.Contains(key) ? value.Replace("\\", "\\\\") : value;
        var found = false;
        for (var i = 0; i < lines.Count; i++)
        {
            var eq = lines[i].IndexOf('=');
            if (eq <= 0 || lines[i][..eq].Trim() != key) continue;
            lines[i] = key + "=" + stored;
            found = true;
        }
        if (!found) lines.Add(key + "=" + stored);
    }

    private static void FillFoxCombo(ComboBox box, params (string Tag, string Label)[] items)
    {
        if (box.Items.Count > 0) return;
        foreach (var (tag, label) in items)
            box.Items.Add(new ComboBoxItem { Tag = tag, Content = label });
    }

    /// <summary>Shows the values of launcher.ini (defaults for the keys it does not have yet).</summary>
    private void LoadFoxSettings()
    {
        if (FoxResBox == null) return;
        FillFoxCombo(FoxResBox, ("1080", "1080p class: Series S (lightest)"), ("1440", "1440p: Series X (tested)"), ("4k", "4K: Series X profile"));
        FillFoxCombo(FoxDlssBox, ("off", "Off"), ("dlaa", "DLAA"), ("quality", "Quality"), ("balanced", "Balanced"), ("performance", "Performance"));
        FillFoxCombo(FoxFramegenBox, ("off", "Off"), ("dlss", "DLSS"), ("fsr", "FSR"));
        FillFoxCombo(FoxDisplayBox, ("fullscreen", "Fullscreen (borderless)"), ("borderless", "Borderless window"), ("window", "Window with a title bar"));
        FillFoxCombo(FoxFpsBox, ("title", "30 fps (the title's own)"), ("60", "60 fps (experimental)"));
        FillFoxCombo(FoxTexBox, ("auto", "Auto"), ("ondemand", "Detail on demand"), ("all", "All detail loaded"));
        FillFoxCombo(FoxPriorityBox, ("normal", "Normal"), ("above", "Above normal"), ("high", "High"));
        FillFoxCombo(FoxProfileBox, ("1", "Profile 1"), ("2", "Profile 2"), ("3", "Profile 3"), ("4", "Profile 4"));

        var exists = File.Exists(FoxIniPath);
        FoxSaveButton.IsEnabled = exists;
        FoxSettingsInfo.Text = exists
            ? Localizer.T($"Saved in {Win(FoxIniPath)}. FoxHound reads them when it starts. Keys this page does not show are kept as they are.")
            : Localizer.T("No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here.");

        var lines = exists ? File.ReadAllLines(FoxIniPath).ToList() : new List<string>();
        FoxGameExeBox.Text = FoxGet(lines, "game_exe") ?? "";
        FoxStreamlineBox.Text = FoxGet(lines, "streamline_dir") ?? "";
        FoxSelect(FoxResBox, FoxGet(lines, "resolution"), "1440");
        FoxSelect(FoxDlssBox, FoxGet(lines, "dlss"), "quality");
        FoxSelect(FoxFramegenBox, FoxGet(lines, "framegen"), "off");
        FoxSelect(FoxDisplayBox, FoxGet(lines, "display"), "fullscreen");
        FoxSelect(FoxFpsBox, FoxGet(lines, "fps"), "title");
        FoxSelect(FoxTexBox, FoxGet(lines, "textures"), "auto");
        FoxSelect(FoxPriorityBox, FoxGet(lines, "priority"), "normal");
        FoxSelect(FoxProfileBox, FoxGet(lines, "profile"), "1");
        FoxVramBox.Text = FoxGet(lines, "vram") ?? "auto";
        FoxAmbientBox.Text = FoxGet(lines, "ambient") ?? "0.8";
        FoxWaterBox.Text = FoxGet(lines, "water") ?? "";
        FoxLogBox.Text = FoxGet(lines, "log") ?? "warn";
        FoxSettingsStatus.Text = "";
    }

    // A typed Linux path is saved as FoxHound (a Windows program) needs it: Z:\…
    private static string FoxRunnerPath(string? typed) =>
        string.IsNullOrWhiteSpace(typed) ? "" : Platforms.Current.ToRunnerPath(Platforms.Current.FromUserPath(typed));

    private static void FoxSelect(ComboBox box, string? value, string fallback) =>
        NvSelectTag(box, value ?? fallback, fallback);

    internal void FoxSave_Click(object? sender, RoutedEventArgs e)
    {
        if (!File.Exists(FoxIniPath))
        {
            FoxSettingsStatus.Text = "Run Foxhound.exe once first: the settings file is created then.";
            return;
        }
        try
        {
            var lines = File.ReadAllLines(FoxIniPath).ToList();
            FoxSet(lines, "game_exe", FoxRunnerPath(FoxGameExeBox.Text));
            FoxSet(lines, "streamline_dir", FoxRunnerPath(FoxStreamlineBox.Text));
            FoxSet(lines, "resolution", NvSelectedTag(FoxResBox));
            FoxSet(lines, "dlss", NvSelectedTag(FoxDlssBox));
            FoxSet(lines, "framegen", NvSelectedTag(FoxFramegenBox));
            FoxSet(lines, "display", NvSelectedTag(FoxDisplayBox));
            FoxSet(lines, "fps", NvSelectedTag(FoxFpsBox));
            FoxSet(lines, "textures", NvSelectedTag(FoxTexBox));
            FoxSet(lines, "priority", NvSelectedTag(FoxPriorityBox));
            FoxSet(lines, "profile", NvSelectedTag(FoxProfileBox));
            FoxSet(lines, "vram", (FoxVramBox.Text ?? "").Trim());
            FoxSet(lines, "ambient", (FoxAmbientBox.Text ?? "").Trim());
            FoxSet(lines, "log", (FoxLogBox.Text ?? "").Trim());
            if ((FoxWaterBox.Text ?? "").Trim() is { Length: > 0 } water) FoxSet(lines, "water", water);
            File.WriteAllText(FoxIniPath, string.Join("\r\n", lines) + "\r\n", new System.Text.UTF8Encoding(false));
            FoxSettingsStatus.Text = Localizer.T("Saved. FoxHound uses them the next time it starts.");
        }
        catch (Exception ex)
        {
            FoxSettingsStatus.Text = Localizer.T("Could not save: ") + ex.Message;
        }
    }

    internal async void FoxBrowseExe_Click(object? sender, RoutedEventArgs e)
    {
        if (await Dialogs.PickFileAsync(this, "Game exe (game_scarlett_master.exe)", "Game executable (*.exe)", ["*.exe", "*.EXE", "*.Exe"]) is { } file)
            FoxGameExeBox.Text = Platforms.Current.ToRunnerPath(file);   // FoxHound is a Windows program: Z:\… on Linux
    }

    internal async void FoxBrowseStreamline_Click(object? sender, RoutedEventArgs e)
    {
        if (await Dialogs.PickFolderAsync(this, "Streamline folder (bin\\x64)") is { } folder)
            FoxStreamlineBox.Text = Platforms.Current.ToRunnerPath(folder);
    }
}
