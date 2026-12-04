// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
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
        _linuxLoading = false;
        UpdateLinuxStatus();
        UpdateGameToolsText();
    }

    private void GameTool_Changed(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        _config.UseMangoHud = MangoHudToggle.IsChecked == true;
        _config.UseGameMode = GameModeToggle.IsChecked == true;
        _config.UseGamescope = GamescopeToggle.IsChecked == true;
        _configService.Save(_config);
        UpdateGameToolsText();
    }

    private void GamescopeArgs_LostFocus(object? sender, RoutedEventArgs e)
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
        if (_config.UseGameMode && LinuxPlatform.FindTool("gamemoderun") == null) missing.Add("gamemode");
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
            : "DXC is not installed: XCL cannot compile shaders without it. Click Download DXC.";
        DxcStatusText.Foreground = linux.HasDxc ? Brushes.LimeGreen : Brushes.Orange;

        var missing = new[] { "git", "rustup", "cargo-xwin", "clang-cl", "lld-link", "umu-run" }
            .Where(t => LinuxPlatform.FindTool(t) == null).ToList();
        LinuxToolsText.Text = missing.Count == 0
            ? "Tools: git, rustup, cargo-xwin, clang-cl, lld-link and umu-run are installed."
            : "Missing tools: " + string.Join(", ", missing) +
              ". Install / Update says how to install each (cargo-xwin and Rust's Windows target are added for you).";
        LinuxToolsText.Foreground = missing.Count == 0 ? Brushes.LimeGreen : Brushes.Orange;
    }

    private void ProtonBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_linuxLoading || ProtonBox.SelectedItem is not ComboBoxItem { Tag: string tag }) return;
        _config.ProtonVersion = tag;
        _configService.Save(_config);
    }

    private async void BrowseWinePrefix_Click(object? sender, RoutedEventArgs e)
    {
        if (await Dialogs.PickFolderAsync(this, "Choose the Wine prefix for the runners", Linux?.Prefix) is not { } folder) return;
        _config.WinePrefix = folder;
        _configService.Save(_config);
        InitLinuxSettings();
    }

    private void ResetWinePrefix_Click(object? sender, RoutedEventArgs e)
    {
        _config.WinePrefix = "";
        _configService.Save(_config);
        InitLinuxSettings();
    }

    private async void BrowseDxc_Click(object? sender, RoutedEventArgs e)
    {
        if (await Dialogs.PickFolderAsync(this, "Choose the folder with dxcompiler.dll and dxil.dll", Linux?.DxcDir) is not { } folder) return;
        _config.DxcDir = folder;
        _configService.Save(_config);
        InitLinuxSettings();
    }

    private void XwinLicense_Changed(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        _config.XwinLicenseAccepted = XwinLicenseToggle.IsChecked == true;
        _configService.Save(_config);
    }

    /// <summary>Downloads the newest DXC release (Windows build) and puts its x64 DLLs in the launcher's dxc folder.</summary>
    private async void DownloadDxc_Click(object? sender, RoutedEventArgs e) => await DownloadDxcAsync();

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
}
