// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Settings switches ported from upstream v2.5.0: Show Pre-launch Tips (PR #391, issue #318) and Discord RPC (PR #400).
public partial class MainWindow
{
    private void InitLauncherSwitches()
    {
        ShowPreLaunchTipsToggle.IsChecked = _config.ShowPreLaunchTips;
        ApplyShowPreLaunchTips();
        DiscordRpcToggle.IsChecked = _config.DiscordRpcEnabled;
        DiscordRpcToggle.Content = _config.DiscordRpcEnabled ? "Discord RPC: ON" : "Discord RPC: OFF";
        DiscordRpcService.SetEnabled(_config.DiscordRpcEnabled);
        ReShadeToggle.IsChecked = _config.ReShadeEnabled;
        ReShadeToggle.Content = _config.ReShadeEnabled ? "ReShade: ON" : "ReShade: OFF";
        ApplyReShade();
    }

    internal void ReShade_Changed(object? sender, RoutedEventArgs e)
    {
        var enabled = ReShadeToggle.IsChecked == true;
        ReShadeToggle.Content = enabled ? "ReShade: ON" : "ReShade: OFF";
        if (_config.ReShadeEnabled == enabled) return;   // set at startup
        _config.ReShadeEnabled = enabled;
        _configService.Save(_config);
        ApplyReShade();
    }

    /// <summary>Renames ReShade's DLL next to the game (and Darner) to match the ReShade switch. Also run before a launch,
    /// so a ReShade copied in while the switch is off stays off.</summary>
    private void ApplyReShade()
    {
        foreach (var line in ReShadeService.Apply(ReShadeFolders(), _config.ReShadeEnabled))
            Log(line);
        UpdateReShadeStatus();
    }

    /// <summary>The game exe's folder first (where ReShade is installed), then the game folder and Darner's.</summary>
    private List<string> ReShadeFolders()
    {
        var folders = new List<string>();
        if (!string.IsNullOrWhiteSpace(_config.GameExe) && Path.GetDirectoryName(_config.GameExe) is { Length: > 0 } exeDir) folders.Add(exeDir);
        if (!string.IsNullOrWhiteSpace(_config.GameFolder)) folders.Add(_config.GameFolder);
        if (!string.IsNullOrWhiteSpace(_config.NvidiaFolder)) folders.Add(_config.NvidiaFolder);
        return folders;
    }

    /// <summary>The line under the ReShade switch: whether ReShade is there, where, and whether the game will load it.</summary>
    private void UpdateReShadeStatus()
    {
        if (ReShadeStatusText == null) return;
        var found = ReShadeService.Find(ReShadeFolders());
        if (found is not { } f)
        {
            ReShadeStatusText.Text = "ReShade is not installed. Get its setup exe, then Install ReShade.";
            ReShadeStatusText.Foreground = Dialogs.Hex("#94A3B8");
            return;
        }
        var name = Path.GetFileName(f.Path);
        (ReShadeStatusText.Text, ReShadeStatusText.Foreground) = (f.On, _config.ReShadeEnabled) switch
        {
            (true, _) => ($"✓ ReShade is installed and loads with the game ({name}).", Dialogs.Hex("#4ADE80")),
            (false, false) => ($"ReShade is installed but turned off ({name}).", Dialogs.Hex("#FBBF24")),
            (false, true) => ($"ReShade is installed but still renamed ({name}). It is turned on before the next launch.", Dialogs.Hex("#FBBF24")),
        };
    }

    internal void GetReShade_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl("https://reshade.me");

    internal async void InstallReShade_Click(object? sender, RoutedEventArgs e)
    {
        var gameDir = ReShadeFolders().FirstOrDefault(Directory.Exists);
        if (gameDir == null)
        {
            await LocBox.Show(this, "Choose the game exe in Settings > Game Paths first. ReShade is installed next to it.",
                "Install ReShade", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        var source = await Dialogs.PickFileAsync(this, "Choose ReShade's setup exe (or ReShade64.dll)", "ReShade (*.exe, *.dll)",
            ["*.exe", "*.EXE", "*.dll", "*.DLL"], Directory.Exists(downloads) ? downloads : null);
        if (source == null) return;

        try
        {
            var target = await Task.Run(() => ReShadeService.Install(source, gameDir, _config.ReShadeEnabled));
            Log($"ReShade installed: {target}");
            UpdateReShadeStatus();
            var more = OperatingSystem.IsLinux()
                ? "\n\nThe launcher already tells Proton to load it. Press Home in game to open ReShade's menu. " +
                  "For effects, put the reshade-shaders folder (Shaders and Textures) next to the game exe."
                : "\n\nPress Home in game to open ReShade's menu. For effects, put the reshade-shaders folder (Shaders and Textures) next to the game exe.";
            await LocBox.Show(this, $"ReShade was installed as {Path.GetFileName(target)} in:\n{gameDir}" + more +
                                     "\n\nTurn the ReShade switch off before playing online: the Addon build can be flagged by anti-cheat.",
                "Install ReShade", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            Log($"ReShade install failed: {ex.Message}");
            await LocBox.Show(this, ex.Message, "Install ReShade", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    internal void ShowPreLaunchTips_Changed(object? sender, RoutedEventArgs e)
    {
        var enabled = ShowPreLaunchTipsToggle.IsChecked == true;
        if (_config.ShowPreLaunchTips == enabled) return;   // set at startup
        _config.ShowPreLaunchTips = enabled;
        _configService.Save(_config);
        ApplyShowPreLaunchTips();
    }

    private void ApplyShowPreLaunchTips() =>
        ShowPreLaunchTipsToggle.Content = _config.ShowPreLaunchTips ? "Show Pre-launch Tips: ON" : "Show Pre-launch Tips: OFF";

    internal void DiscordRpc_Changed(object? sender, RoutedEventArgs e)
    {
        var enabled = DiscordRpcToggle.IsChecked == true;
        DiscordRpcToggle.Content = enabled ? "Discord RPC: ON" : "Discord RPC: OFF";
        if (_config.DiscordRpcEnabled == enabled) return;   // set at startup
        _config.DiscordRpcEnabled = enabled;
        _configService.Save(_config);
        DiscordRpcService.SetEnabled(enabled);
    }

    /// <summary>The name Discord shows while a runner runs.</summary>
    private static string DiscordBuildName(RunnerProfile profile) => profile.Id switch
    {
        "nvidia" => "Darner",
        _ => string.IsNullOrWhiteSpace(profile.Name) ? profile.Id : profile.Name
    };

    /// <summary>
    /// The "Before you launch" tips. Returns true to start the game. "Don't show this again" turns the tips off for
    /// later starts; the switch in Settings turns them back on.
    /// </summary>
    private async Task<bool> ConfirmBeforeLaunchAsync()
    {
        if (!_config.ShowPreLaunchTips) return true;

        const string tips =
            "Before the game starts:\n\n" +
            "• The Pipeline option no longer exists. The game already collects its cache while you play. " +
            "By the second or third time you play, the pipelines are built.\n\n" +
            "• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, " +
            "try the other Xbox Series version.\n\n" +
            "• Using each runner's recommended settings is advised. You can see the recommended settings and what " +
            "they do in Settings.";

        var text = new TextBlock { Text = tips, TextWrapping = Avalonia.Media.TextWrapping.Wrap, FontSize = 13, Foreground = Dialogs.Hex("#E2E8F0") };
        var dontShowAgain = new CheckBox
        {
            Content = "Don't show this again", Foreground = Dialogs.Hex("#CBD5E1"), Margin = new Thickness(0, 12, 0, 0)
        };
        var launch = Dialogs.NewButton("Launch", primary: true);
        launch.IsDefault = true;
        launch.Margin = new Thickness(0, 0, 8, 0);
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;

        var win = Dialogs.NewWindow("Before you launch", 560, 400);
        var start = false;
        launch.Click += (_, _) => { start = true; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = Dialogs.Layout([text, dontShowAgain], launch, cancel);
        await Dialogs.ShowAsync(win, this);

        if (start && dontShowAgain.IsChecked == true)
        {
            _config.ShowPreLaunchTips = false;
            _configService.Save(_config);
            ShowPreLaunchTipsToggle.IsChecked = false;   // its handler sees the same value and does nothing
            ApplyShowPreLaunchTips();
        }
        return start;
    }
}
