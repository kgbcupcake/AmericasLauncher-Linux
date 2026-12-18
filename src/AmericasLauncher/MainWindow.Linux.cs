// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Settings > Linux: Proton, the Wine prefix, DXC and the cargo-xwin license (hidden on Windows).</summary>
public partial class MainWindow
{
    private const string DxcReleaseApi = "https://api.github.com/repos/microsoft/DirectXShaderCompiler/releases/latest";
    private bool _linuxLoading;

    private static LinuxPlatform? Linux => Platforms.Current as LinuxPlatform;

    private void InitLinuxSettings()
    {
        if (Linux is not { } linux) return;
        LinuxCard.IsVisible = true;
        NvidiaCard.IsVisible = true;
        PerformanceCard.IsVisible = true;
        _linuxLoading = true;

        ProtonBox.Items.Clear();
        ProtonBox.Items.Add(new ComboBoxItem { Content = "Newest GE-Proton (downloaded when missing)", Tag = "" });
        foreach (var (name, _) in LinuxPlatform.InstalledProtons())
            ProtonBox.Items.Add(new ComboBoxItem { Content = name, Tag = name });
        var chosen = ProtonBox.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == _config.ProtonVersion);
        if (chosen == null && !string.IsNullOrWhiteSpace(_config.ProtonVersion))
        {
            chosen = new ComboBoxItem { Content = _config.ProtonVersion + " (not found)", Tag = _config.ProtonVersion };
            ProtonBox.Items.Add(chosen);
        }
        ProtonBox.SelectedItem = chosen ?? ProtonBox.Items[0];

        WinePrefixBox.Text = Win(linux.Prefix);
        DxcDirBox.Text = Win(linux.DxcDir);
        XwinLicenseToggle.IsChecked = _config.XwinLicenseAccepted;
        MangoHudToggle.IsChecked = _config.UseMangoHud;
        GameModeToggle.IsChecked = _config.UseGameMode;
        GamescopeToggle.IsChecked = _config.UseGamescope;
        GamescopeArgsBox.Text = _config.GamescopeArgs;
        ShowAllLogToggle.IsChecked = _config.ShowAllLogLines;
        IntelPresetToggle.IsChecked = _config.UseIntelPreset;
        NvidiaOffloadToggle.IsChecked = _config.UseNvidiaOffload;
        NvidiaSmoothMotionToggle.IsChecked = _config.UseNvidiaSmoothMotion;
        NvidiaDlssToggle.IsChecked = _config.UseNvidiaDlssUpgrade;
        NvidiaVrrOffToggle.IsChecked = _config.UseNvidiaVrrOff;
        PerformanceCoresToggle.IsChecked = _config.UsePerformanceCores;
        LowLatencyToggle.IsChecked = _config.UseLowLatency;
        WineWaylandToggle.IsChecked = _config.UseWineWayland;
        LsfgToggle.IsChecked = _config.UseLsfg;
        LsfgPerformanceToggle.IsChecked = _config.UseLsfgPerformance;
        LsfgMultiplierBox.Text = _config.LsfgMultiplier.ToString(System.Globalization.CultureInfo.InvariantCulture);
        FrameLimitToggle.IsChecked = _config.UseFrameLimit;
        FrameLimitBox.Text = _config.FrameLimit.ToString(System.Globalization.CultureInfo.InvariantCulture);
        NotifyPortsToggle.IsChecked = _config.NotifyPortChanges;
        NotifyRunnersToggle.IsChecked = _config.NotifyRunnerUpdates;
        _linuxLoading = false;
        UpdateLinuxStatus();
        UpdateGameToolsText();
        UpdateIntelPresetText();
        UpdateNvidiaText();
        UpdateNotifyText();
    }

    internal void GameTool_Changed(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        _config.UseMangoHud = MangoHudToggle.IsChecked == true;
        _config.UseGameMode = GameModeToggle.IsChecked == true;
        _config.UseGamescope = GamescopeToggle.IsChecked == true;
        _config.UseIntelPreset = IntelPresetToggle.IsChecked == true;
        _config.UseNvidiaOffload = NvidiaOffloadToggle.IsChecked == true;
        _config.UseNvidiaSmoothMotion = NvidiaSmoothMotionToggle.IsChecked == true;
        _config.UseFrameLimit = FrameLimitToggle.IsChecked == true;
        _config.UseLsfg = LsfgToggle.IsChecked == true;
        _config.UseLsfgPerformance = LsfgPerformanceToggle.IsChecked == true;
        _config.UseNvidiaDlssUpgrade = NvidiaDlssToggle.IsChecked == true;
        _config.UseNvidiaVrrOff = NvidiaVrrOffToggle.IsChecked == true;
        _config.UsePerformanceCores = PerformanceCoresToggle.IsChecked == true;
        _config.UseLowLatency = LowLatencyToggle.IsChecked == true;
        _config.UseWineWayland = WineWaylandToggle.IsChecked == true;
        _configService.Save(_config);
        UpdateGameToolsText();
        UpdateIntelPresetText();
        UpdateNvidiaText();
    }

    /// <summary>Says what the NVIDIA switches do on this PC: it depends on the graphics cards that are in it.</summary>
    private void UpdateNvidiaText()
    {
        var vendors = IntelGraphics.CardVendors();
        var anyOn = _config.UseNvidiaOffload || _config.UseNvidiaSmoothMotion || _config.UseNvidiaDlssUpgrade || _config.UseNvidiaVrrOff;
        var cores = NvidiaGraphics.PerformanceCores();
        PerformanceText.Text = cores != null
            ? $"This processor has fast and slow cores: with Performance cores only on, the game runs on cores {cores}."
            : "This processor has one kind of core: Performance cores only changes nothing here.";
        PerformanceText.Foreground = _config.UsePerformanceCores && cores == null ? Brushes.Orange : Brushes.LightSlateGray;
        var lsfg = NvidiaGraphics.LsfgInstalled();
        var losslessDll = lsfg ? LsfgInstaller.FindLosslessDll() : null;
        var lossless = losslessDll != null;
        LsfgText.Text = lsfg && !lossless
            ? "lsfg-vk is installed, but Lossless Scaling was not found in a Steam library. Frame generation is left out of the start until it is installed from Steam."
            : lsfg && LsfgInstaller.NeedsLsfgBranch(losslessDll)
            ? "Lossless Scaling is installed, but not its lsfg-vk files: with them missing the game shows a white picture. In Steam, open Lossless Scaling's Properties > Betas, choose \"lsfg-vk\", and let Steam update it."
            : lsfg
            ? "lsfg-vk is installed. It turns vertical sync on for the game, and an overlay such as MangoHud may show the wrong frame rate with it."
            : "lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam.";
        LsfgText.Foreground = _config.UseLsfg && (!lossless || LsfgInstaller.NeedsLsfgBranch(losslessDll)) ? Brushes.Orange : Brushes.LightSlateGray;
        // Install when it is not there; Remove when the launcher put it there; neither for one from a package.
        LsfgInstallButton.Content = LsfgInstaller.InstalledByLauncher && lsfg ? "Remove lsfg-vk" : "Install lsfg-vk";
        LsfgInstallButton.IsVisible = !lsfg || LsfgInstaller.InstalledByLauncher;
        var clash = _config.UseNvidiaOffload && _config.UseIntelPreset;
        NvidiaText.Text = !NvidiaGraphics.HasNvidia(vendors)
            ? "No NVIDIA graphics card was found on this PC: the switches of this card do nothing here."
            : clash
                ? "The Intel preset is on and shows the game the Intel card only: turn it off to run the game on the NVIDIA card."
                : NvidiaGraphics.HasSecondCard(vendors)
                    ? "This PC has an NVIDIA graphics card and another one: with the first switch on, the game runs on the NVIDIA one."
                    : "The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing.";
        NvidiaText.Foreground = clash || (anyOn && !NvidiaGraphics.HasNvidia(vendors)) ? Brushes.Orange : Brushes.LightSlateGray;
    }

    internal void LosslessScaling_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(LsfgInstaller.LosslessScalingUrl);

    internal async void LsfgInstall_Click(object? sender, RoutedEventArgs e)
    {
        var remove = LsfgInstaller.InstalledByLauncher && NvidiaGraphics.LsfgInstalled();
        if (await LocBox.Show(remove
                    ? "Remove the lsfg-vk files the launcher unpacked into ~/.local?"
                    : "Download lsfg-vk from builds.lsfg-vk.dev and unpack it into ~/.local?\n\nIts Vulkan layer is then loaded by every Vulkan program of yours, and stays idle until it is told to work. Nothing needs sudo, and the same button takes it away again.",
                "lsfg-vk", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        LsfgInstallButton.IsEnabled = false;
        try
        {
            LsfgText.Foreground = Brushes.LightSlateGray;
            if (remove) await Task.Run(LsfgInstaller.Remove);
            else await LsfgInstaller.InstallAsync(text => Dispatcher.UIThread.Post(() => LsfgText.Text = text));
            UpdateNvidiaText();
        }
        catch (Exception ex)
        {
            LsfgText.Foreground = Brushes.IndianRed;
            LsfgText.Text = (remove ? "Could not remove lsfg-vk: " : "Could not install lsfg-vk: ") + ex.Message;
        }
        finally
        {
            LsfgInstallButton.IsEnabled = true;
        }
    }

    internal void LsfgMultiplier_LostFocus(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        // Not 2, 3 or 4: the number that was there stays, and the box shows it again.
        if (int.TryParse((LsfgMultiplierBox.Text ?? "").Trim(), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var times) &&
            times is >= 2 and <= 4 && times != _config.LsfgMultiplier)
        {
            _config.LsfgMultiplier = times;
            _configService.Save(_config);
        }
        LsfgMultiplierBox.Text = _config.LsfgMultiplier.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    internal void FrameLimit_LostFocus(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        // Not a number from 10 to 1000: the limit that was there stays, and the box shows it again.
        if (int.TryParse((FrameLimitBox.Text ?? "").Trim(), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var limit) &&
            limit is >= 10 and <= 1000 && limit != _config.FrameLimit)
        {
            _config.FrameLimit = limit;
            _configService.Save(_config);
        }
        FrameLimitBox.Text = _config.FrameLimit.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Says what the Intel preset does on this PC: it depends on the graphics cards that are in it.</summary>
    private void UpdateIntelPresetText()
    {
        var vendors = IntelGraphics.CardVendors();
        var intel = IntelGraphics.HasIntel(vendors);
        IntelPresetText.Text = !intel
            ? "No Intel graphics card was found on this PC: turned on, only the shader cache settings are set, and other drivers ignore them."
            : vendors.Any(v => v != IntelGraphics.IntelVendor)
                ? "This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one."
                : "This PC has an Intel graphics card: turned on, its shader cache gets more room.";
        IntelPresetText.Foreground = _config.UseIntelPreset && !intel ? Brushes.Orange : Brushes.LightSlateGray;
    }

    internal void ShowAllLog_Changed(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        _config.ShowAllLogLines = ShowAllLogToggle.IsChecked == true;
        _configService.Save(_config);
    }

    internal void GamescopeArgs_LostFocus(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        var args = (GamescopeArgsBox.Text ?? "").Trim();
        if (args == _config.GamescopeArgs) return;
        _config.GamescopeArgs = args;
        _configService.Save(_config);
    }

    /// <summary>Says which of the turned-on tools are not installed (they are left out of the start), and how to get them.</summary>
    private void UpdateGameToolsText()
    {
        var missing = new List<string>();
        if (_config.UseMangoHud && LinuxPlatform.FindTool("mangohud") == null) missing.Add("mangohud");
        if (_config.UseGameMode && LinuxPlatform.FindTool("gamemoded") == null) missing.Add("gamemode");
        if (_config.UseGamescope && LinuxPlatform.FindTool("gamescope") == null) missing.Add("gamescope");
        GameToolsText.Text = missing.Count > 0
            ? "Not installed, so left out of the start: " + string.Join(", ", missing) + ". Install with your package manager, e.g. sudo dnf install " + string.Join(" ", missing)
            : _config.UseGamescope && _config.UseMangoHud
                ? "Saved as soon as you switch them. They apply to every runner at its next start. Inside gamescope, MangoHud is shown by gamescope itself (--mangoapp)."
                : "Saved as soon as you switch them. They apply to every runner at its next start.";
        GameToolsText.Foreground = missing.Count > 0 ? Brushes.Orange : Brushes.LightSlateGray;
    }

    private void UpdateLinuxStatus()
    {
        if (Linux is not { } linux) return;
        DxcStatusText.Text = linux.HasDxc
            ? "DXC is installed."
            : "DXC is not installed: the runners cannot compile their shaders without it. Click Download DXC.";
        DxcStatusText.Foreground = linux.HasDxc ? Brushes.LimeGreen : Brushes.Orange;

        var missing = new[] { "git", "rustup", "cargo-xwin", "clang-cl", "lld-link", "umu-run" }
            .Where(t => LinuxPlatform.FindTool(t) == null).ToList();
        LinuxToolsText.Text = missing.Count == 0
            ? "Tools: git, rustup, cargo-xwin, clang-cl, lld-link and umu-run are installed."
            : "Missing tools: " + string.Join(", ", missing) +
              ". Install / Update says how to install each (cargo-xwin and Rust's Windows target are added for you).";
        LinuxToolsText.Foreground = missing.Count == 0 ? Brushes.LimeGreen : Brushes.Orange;
    }

    internal void ProtonBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_linuxLoading || ProtonBox.SelectedItem is not ComboBoxItem { Tag: string tag }) return;
        _config.ProtonVersion = tag;
        _configService.Save(_config);
    }

    internal async void BrowseWinePrefix_Click(object? sender, RoutedEventArgs e)
    {
        if (await Dialogs.PickFolderAsync(this, "Choose the Wine prefix for the runners", Linux?.Prefix) is not { } folder) return;
        _config.WinePrefix = folder;
        _configService.Save(_config);
        InitLinuxSettings();
    }

    internal void ResetWinePrefix_Click(object? sender, RoutedEventArgs e)
    {
        _config.WinePrefix = "";
        _configService.Save(_config);
        InitLinuxSettings();
    }

    internal async void BrowseDxc_Click(object? sender, RoutedEventArgs e)
    {
        if (await Dialogs.PickFolderAsync(this, "Choose the folder with dxcompiler.dll and dxil.dll", Linux?.DxcDir) is not { } folder) return;
        _config.DxcDir = folder;
        _configService.Save(_config);
        InitLinuxSettings();
    }

    internal void XwinLicense_Changed(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        _config.XwinLicenseAccepted = XwinLicenseToggle.IsChecked == true;
        _configService.Save(_config);
    }

    /// <summary>Downloads the newest DXC release (Windows build) and puts its x64 DLLs in the launcher's dxc folder.</summary>
    internal async void DownloadDxc_Click(object? sender, RoutedEventArgs e) => await DownloadDxcAsync();

    private async Task DownloadDxcAsync()
    {
        DownloadDxcButton.IsEnabled = false;
        try
        {
            DxcStatusText.Foreground = Brushes.LightSlateGray;
            DxcStatusText.Text = "Looking for the newest DXC release...";
            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{LauncherUpdateService.CurrentVersionString}");
            using var doc = JsonDocument.Parse(await http.GetStringAsync(DxcReleaseApi));
            var tag = doc.RootElement.GetProperty("tag_name").GetString() ?? "";
            var asset = doc.RootElement.GetProperty("assets").EnumerateArray().FirstOrDefault(a =>
                a.GetProperty("name").GetString() is { } n &&
                n.StartsWith("dxc_", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
            if (asset.ValueKind != JsonValueKind.Object) throw new InvalidOperationException("The release has no Windows zip (dxc_*.zip).");
            var url = asset.GetProperty("browser_download_url").GetString()!;
            var digest = asset.TryGetProperty("digest", out var d) ? d.GetString() : null;

            DxcStatusText.Text = $"Downloading DXC {tag}...";
            var root = Path.Combine(Paths.Root, "dxc");
            Directory.CreateDirectory(root);
            var zipPath = Path.Combine(root, "dxc.zip.part");
            await using (var body = await http.GetStreamAsync(url))
            await using (var file = File.Create(zipPath))
                await body.CopyToAsync(file);

            if (digest is { } expected && expected.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            {
                await using var check = File.OpenRead(zipPath);
                var actual = Convert.ToHexString(await SHA256.HashDataAsync(check));
                if (!string.Equals(actual, expected["sha256:".Length..], StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The download does not match the checksum GitHub lists for it.");
            }

            // The zip names its files with backslashes (bin\x64\dxil.dll): extract bin/x64 by hand.
            var target = Path.Combine(root, "bin", "x64");
            Directory.CreateDirectory(target);
            using (var zip = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in zip.Entries)
                {
                    var name = entry.FullName.Replace('\\', '/');
                    if (!name.StartsWith("bin/x64/", StringComparison.OrdinalIgnoreCase) || name.EndsWith('/')) continue;
                    entry.ExtractToFile(Path.Combine(target, Path.GetFileName(name)), overwrite: true);
                }
            }
            File.Delete(zipPath);

            _config.DxcDir = "";   // the default folder, which now has it
            _configService.Save(_config);
            InitLinuxSettings();
            DxcStatusText.Text = $"DXC {tag} is installed.";
        }
        catch (Exception ex)
        {
            DxcStatusText.Foreground = Brushes.IndianRed;
            DxcStatusText.Text = "Could not download DXC: " + ex.Message;
        }
        finally
        {
            DownloadDxcButton.IsEnabled = true;
        }
    }

    // ---- Manage Proton: download a GE-Proton release, delete one that is on this PC

    private static readonly HttpClient ProtonHttp = CreateProtonHttp();

    private static HttpClient CreateProtonHttp()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{LauncherUpdateService.CurrentVersionString}");
        return client;
    }

    internal async void ManageProton_Click(object? sender, RoutedEventArgs e)
    {
        if (Linux is not { } linux) return;
        var win = NewDialog("Manage Proton", 580, 620);
        var status = Txt("Loading the GE-Proton releases...", 12, "#94A3B8");
        status.Margin = new Avalonia.Thickness(0, 10, 0, 0);
        var list = new StackPanel();
        var releases = new List<ProtonRelease>();
        var busy = false;
        var closing = new CancellationTokenSource();

        void Row(string name, string note, string label, bool enabled, Func<Task>? click)
        {
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Avalonia.Thickness(0, 0, 0, 6) };
            var text = new StackPanel { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
            text.Children.Add(new TextBlock { Text = name, FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), TextTrimming = TextTrimming.CharacterEllipsis });
            if (note.Length > 0) text.Children.Add(new TextBlock { Text = note, FontSize = 11.5, Foreground = Hex("#94A3B8"), TextTrimming = TextTrimming.CharacterEllipsis });
            grid.Children.Add(text);
            if (click != null)
            {
                var button = new Button { Content = label, Theme = Dialogs.Theme("SecondaryButton"), Padding = new Avalonia.Thickness(14, 6, 14, 6), IsEnabled = enabled };
                button.Click += async (_, _) => await click();
                Grid.SetColumn(button, 1);
                grid.Children.Add(button);
            }
            list.Children.Add(grid);
        }

        void Render()
        {
            list.Children.Clear();
            var installed = LinuxPlatform.InstalledProtons();
            var inUse = linux.ProtonDir();
            list.Children.Add(Txt("ON THIS PC", 11.5, "#94A3B8"));
            if (installed.Count == 0) list.Children.Add(Txt("No Proton build was found.", 12.5));
            foreach (var (name, dir) in installed)
            {
                var used = dir == inUse;
                var mine = ProtonManager.CanDelete(dir);
                Row(name, used ? "In use · " + Win(dir) : Win(dir), "Delete", mine && !used && !busy && !GameRunningHere,
                    mine ? () => DeleteAsync(name, dir) : null);
            }
            list.Children.Add(new TextBlock { Text = "GE-PROTON RELEASES", FontSize = 11.5, Foreground = Hex("#94A3B8"), Margin = new Avalonia.Thickness(0, 12, 0, 8) });
            foreach (var release in releases)
            {
                var have = installed.Any(p => p.Name == release.Tag);
                Row(release.Tag, ProtonManager.SizeText(release.Size), have ? "Installed" : "Install", !have && !busy, () => InstallAsync(release));
            }
        }

        async Task InstallAsync(ProtonRelease release)
        {
            busy = true;
            Render();
            try
            {
                await Task.Run(() => ProtonManager.InstallAsync(ProtonHttp, release,
                    text => Dispatcher.UIThread.Post(() => status.Text = text), closing.Token));
                status.Text = $"{release.Tag} is installed. Choose it in the Proton list.";
            }
            catch (OperationCanceledException) { /* the window was closed */ }
            catch (Exception ex) { status.Text = $"Could not install {release.Tag}: {ex.Message}"; }
            finally { busy = false; Render(); }
        }

        async Task DeleteAsync(string name, string dir)
        {
            if (await LocBox.Show($"Delete {name} from this PC?\n\n{Win(dir)}", "Manage Proton", MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes) return;
            busy = true;
            Render();
            try
            {
                await Task.Run(() => ProtonManager.Delete(dir));
                status.Text = $"{name} was deleted.";
            }
            catch (Exception ex) { status.Text = $"Could not delete {name}: {ex.Message}"; }
            finally { busy = false; Render(); }
        }

        var scroll = new ScrollViewer { Content = list, Height = 470, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Avalonia.Thickness(18, 8, 18, 8), IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[] { scroll, status }, close);
        win.Opened += async (_, _) =>
        {
            Render();
            try
            {
                releases = await ProtonManager.ListAsync(ProtonHttp, closing.Token);
                status.Text = "A download goes to " + Win(ProtonManager.InstallRoot) + ", where Steam and umu-run keep theirs.";
            }
            catch (OperationCanceledException) { return; }
            catch (Exception ex) { status.Text = "Could not load the GE-Proton releases: " + ex.Message; }
            Render();
        };
        await Dialogs.ShowAsync(win, this);
        closing.Cancel();   // a download that is still running stops and its part is removed
        InitLinuxSettings();
    }
}
