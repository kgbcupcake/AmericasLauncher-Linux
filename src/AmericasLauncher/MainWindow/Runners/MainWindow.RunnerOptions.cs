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
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Launch page: what a runner starts with (graphics card, console mode, recommended settings), the Custom Runners' addresses and folders, and Cool Start.</summary>
public partial class MainWindow
{
    /// <summary>"amd", "nvidia", or "off": the graphics card whose recommended settings are used for the selected runner.</summary>
    private static bool IsXcl(RunnerProfile p) => string.Equals(p.Id, "xcl", StringComparison.OrdinalIgnoreCase);

    private string SelectedGpu => GpuFor(Selected);

    private string GpuFor(RunnerProfile? profile) => profile == null ? "amd" :
        _config.RunnerGpu.TryGetValue(profile.Id, out var g) && (g == "amd" || g == "nvidia" || g == "off") ? g
        : "off"; // every runner starts with the GPU setting off; the user picks AMD or Nvidia

    private void UpdateGpuState()
    {
        if (GpuButton == null) return;
        // XCL and Leila have no AMD / Nvidia setting of their own: the button shows N/A and cannot be clicked.
        var noGpu = Selected != null && (IsLeila(Selected) || IsXcl(Selected));
        GpuButton.IsEnabled = Selected != null && !noGpu;
        GpuButton.Content = noGpu ? "GPU: N/A" : SelectedGpu switch
        {
            "nvidia" => "GPU: Nvidia",
            "off" => "GPU: Off",
            _ => "GPU: AMD"
        };
        ToolTip.SetTip(GpuButton, "Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled.");
        UpdateRecommendedText();
    }

    internal void Gpu_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected == null) return;
        _config.RunnerGpu[Selected.Id] = SelectedGpu switch
        {
            "amd" => "nvidia",
            "nvidia" => "off",
            _ => "amd"
        };
        _configService.Save(_config);
        UpdateGpuState();
    }

    internal void UseRecommended_Changed(object? sender, RoutedEventArgs e)
    {
        if (UseRecommendedToggle == null) return;
        _config.UseRecommended = UseRecommendedToggle.IsChecked == true;
        UseRecommendedToggle.Content = _config.UseRecommended ? "Recommended settings: ON" : "Recommended settings: OFF";
        _configService.Save(_config);
    }

    /// <summary>
    /// Settings > Recommended Settings: what a runner's project recommends, and what each setting does. The runner
    /// is the one picked in the Launch options dropdown below it, or the Launch page's until Settings has been opened.
    /// </summary>
    private void UpdateRecommendedText()
    {
        if (RecommendedTitleText == null || RecommendedBodyText == null) return;
        if ((_launchOptionsRunner ?? Selected) is not { } profile)
        {
            RecommendedTitleText.Text = "";
            RecommendedBodyText.Text = "";
            return;
        }

        var gpu = GpuFor(profile);
        var gpuLabel = gpu switch { "nvidia" => "Nvidia", "off" => "Off", _ => "AMD" };
        // Darner builds and FoxHound have no GPU choice on the Launch page.
        var ownPage = IsDarnerOptionsId(profile.Id) || profile.Id == FoxHoundOptionsId;
        RecommendedTitleText.Text = ownPage ? profile.Name : $"{profile.Name} — {gpuLabel}";
        if (IsDarnerOptionsId(profile.Id))
        {
            RecommendedBodyText.Text = "Recommended settings are disabled for Darner (the runner manages its own settings).";
            return;
        }
        if (gpu == "off" && !ownPage)
        {
            RecommendedBodyText.Text = "GPU is set to Off — recommended settings are disabled.";
            return;
        }
        var preset = profile.PresetFor(gpu);
        if (preset == null)
        {
            RecommendedBodyText.Text = "This runner has no recommended settings.";
            return;
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine(preset.Summary);
        if (!string.IsNullOrWhiteSpace(preset.Args)) sb.AppendLine().AppendLine($"Arguments: {preset.Args}");
        if (preset.Env.Count == 0)
        {
            sb.AppendLine().Append("Environment variables: none.");
        }
        else
        {
            sb.AppendLine().AppendLine("Environment variables:");
            foreach (var e in preset.Env)
                sb.AppendLine($"  {e.Name} = {e.Value}").AppendLine($"      {e.Description}");
        }
        RecommendedBodyText.Text = sb.ToString().TrimEnd();
    }

    /// <summary>The three Custom Runners (Settings has one section for each).</summary>
    private static readonly string[] CustomIds = { "custom", "custom2", "custom3" };

    private static bool IsCustomId(string? id) =>
        CustomIds.Any(c => string.Equals(c, id, StringComparison.OrdinalIgnoreCase));

    private string CustomUrl(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => _config.CustomRunner2GitUrl,
        "custom3" => _config.CustomRunner3GitUrl,
        "custom" => _config.CustomRunnerGitUrl,
        _ => _config.CustomRunners.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase))?.GitUrl ?? ""
    };

    private void SetCustomUrl(string id, string url)
    {
        switch (id.ToLowerInvariant())
        {
            case "custom2": _config.CustomRunner2GitUrl = url; break;
            case "custom3": _config.CustomRunner3GitUrl = url; break;
            case "custom": _config.CustomRunnerGitUrl = url; break;
            default:
                if (_config.CustomRunners.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) is { } profile)
                    profile.GitUrl = url;
                break;
        }
    }

    private (TextBox? Box, TextBlock? Status) CustomUi(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => (CustomRunner2UrlBox, CustomRunner2UrlStatusText),
        "custom3" => (CustomRunner3UrlBox, CustomRunner3UrlStatusText),
        "custom" => (CustomRunnerUrlBox, CustomRunnerUrlStatusText),
        _ => (null, null)
    };

    internal void CustomRunnerUrlSave_Click(object? sender, RoutedEventArgs e) =>
        SaveCustomUrl((sender as Control)?.Tag as string ?? "custom");

    private void SaveCustomUrl(string id)
    {
        var (box, status) = CustomUi(id);
        var url = (box?.Text ?? "").Trim().TrimEnd('/');
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];

        SetCustomUrl(id, url);
        _configService.Save(_config);

        var custom = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        if (custom != null) custom.GitUrl = url;

        if (status != null)
        {
            status.Text = string.IsNullOrWhiteSpace(url)
                ? "Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set."
                : $"Saved: {url}";
            status.Foreground = string.IsNullOrWhiteSpace(url) ? Brushes.Orange : Brushes.LimeGreen;
        }

        RefreshRunnerLists();   // a Custom Runner slot that got a URL shows up on Launch and Runners
        UpdateRunnerLegendAndButtons(Selected);
    }

    private void UpdateCustomDirBoxes()
    {
        if (CustomRunnersDirBox != null)
            CustomRunnersDirBox.Text = Win(string.IsNullOrWhiteSpace(_config.CustomRunnersDir) ? Paths.Root : _config.CustomRunnersDir);
        if (CustomCacheDirBox != null)
            CustomCacheDirBox.Text = Win(string.IsNullOrWhiteSpace(_config.CustomCacheDir) ? RunnerService.PipelineCacheDir : _config.CustomCacheDir);
    }

    internal async void BrowseCustomRunnersDir_Click(object? sender, RoutedEventArgs e)
    {
        var folder = await Dialogs.PickFolderAsync(this, "Select Custom Runners Directory");
        if (folder != null) SetCustomRunnersDir(folder);
    }

    private void SetCustomRunnersDir(string folder)
    {
        _config.CustomRunnersDir = folder;
        RunnerService.CustomRunnersRoot = folder;
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
        _ = CheckAllRunnersHealthAsync();
        _ = RefreshVersionAsync();
    }

    internal void ResetCustomRunnersDir_Click(object? sender, RoutedEventArgs e)
    {
        _config.CustomRunnersDir = "";
        RunnerService.CustomRunnersRoot = "";
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
        _ = CheckAllRunnersHealthAsync();
        _ = RefreshVersionAsync();
    }

    internal async void BrowseCustomCacheDir_Click(object? sender, RoutedEventArgs e)
    {
        var folder = await Dialogs.PickFolderAsync(this, "Select Custom Pipeline / Shader Cache Directory");
        if (folder != null) SetCustomCacheDir(folder);
    }

    private void SetCustomCacheDir(string folder)
    {
        _config.CustomCacheDir = folder;
        RunnerService.CustomCacheRoot = folder;
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
    }

    internal void ResetCustomCacheDir_Click(object? sender, RoutedEventArgs e)
    {
        _config.CustomCacheDir = "";
        RunnerService.CustomCacheRoot = "";
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
    }

    internal async void CoolStart_Click(object? sender, RoutedEventArgs e)
    {
        var confirm = await LocBox.Show(
            "Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh?",
            "Cool Start (Clean Reset)",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            var localAppData = Platforms.Current.RunnerLocalAppData;
            string[] dirsToDelete =
            [
                Paths.Root,
                RunnerService.EffectiveRunnersRoot,
                RunnerService.PipelineCacheDir,
                Path.Combine(localAppData, "darner"),
                Path.Combine(localAppData, "victory"),   // the folder before the rename, if still there
                Path.Combine(localAppData, "xcl")
            ];

            foreach (var dir in dirsToDelete.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (Directory.Exists(dir))
                    RunnerService.DeleteDirectorySafe(dir);
            }

            _config.InstalledVersions.Clear();
            _config.CustomRunnersDir = "";
            _config.CustomCacheDir = "";
            RunnerService.CustomRunnersRoot = "";
            RunnerService.CustomCacheRoot = "";
            _configService.Save(_config);

            UpdateCustomDirBoxes();
            RefreshStorage_Click(this, new RoutedEventArgs());
            _ = CheckAllRunnersHealthAsync();
            _ = RefreshVersionAsync();
            await LocBox.Show("Cool Start complete. All runners and local files have been reset.", "Cool Start", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            await LocBox.Show("Cool Start failed: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private string SelectedConsoleMode => Selected == null ? "x" : ConsoleModeFor(Selected);

    /// <summary>"x", "s" or "off": the console a runner starts as (Play, and Settings > Steam's direct start).</summary>
    private string ConsoleModeFor(RunnerProfile profile)
    {
        if (_config.ConsoleMode.TryGetValue(profile.Id, out var m) && (m == "x" || m == "s" || m == "off"))
            return m;
        // Every runner starts with the console setting off; a choice the user made (or an old Series S choice) is kept.
        if (_config.SeriesS.TryGetValue(profile.Id, out var s) && s)
            return "s";
        return "off";
    }

    private void UpdateConsoleState()
    {
        if (ConsoleButton == null) return;
        var supported = Selected is { SupportsConsole: true };
        ConsoleButton.IsEnabled = supported && !IsLeila(Selected!);
        ConsoleButton.Content = !supported ? "Console: N/A" : SelectedConsoleMode switch
        {
            "s" => "Xbox Series S",
            "off" => "Console: OFF",
            _ => "Xbox Series X"
        };
        ToolTip.SetTip(ConsoleButton, supported
            ? "Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner."
            : "This runner has no console selection.");
    }

    internal void Console_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { SupportsConsole: true } profile) return;
        _config.ConsoleMode[profile.Id] = SelectedConsoleMode switch
        {
            "x" => "s",
            "s" => "off",
            _ => "x"
        };
        _configService.Save(_config);
        UpdateConsoleState();
    }

    private void SetUpdateIndicator(bool available)
    {
        TitleUpdateText.IsVisible = available;
        SettingsUpdateDot.IsVisible = available;
        UpdateStripLauncher(available);
    }
}
