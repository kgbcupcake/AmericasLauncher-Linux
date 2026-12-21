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

/// <summary>Settings: the space the runners take, and deleting a runner or its pipeline cache.</summary>
public partial class MainWindow
{
    private sealed record RunnerStorageItem(RunnerProfile Profile, string Name, string SizeText, bool CanDelete);

    private readonly RunnerProfile _cnfStorageEntry = new() { Id = "cnf", Name = "Original CNF" };
    private readonly RunnerProfile _cnfCommunityStorageEntry = new() { Id = "cnf-community", Name = "Larpcity (Community)" };
    private readonly RunnerProfile _cnfVodkaStorageEntry = new() { Id = "cnf-vodka", Name = "VODKA" };
    private readonly RunnerProfile _cnfVodkaRdnaStorageEntry = new() { Id = "cnf-vodka-rdna", Name = "Vodka-RDNA" };
    private readonly RunnerProfile _cnfGimzzyStorageEntry = new() { Id = "cnf-gimzzy", Name = "Gimzzy" };
    private readonly RunnerProfile _cnfBogdyStorageEntry = new() { Id = "cnf-bogdy", Name = "VIctory - Bogdy" };
    private readonly RunnerProfile _cnfMiniXsStorageEntry = new() { Id = "cnf-minixs", Name = "MiniXS" };

    internal async void RefreshStorage_Click(object? sender, RoutedEventArgs e) => await RefreshStorageAsync();

    private async Task RefreshStorageAsync()
    {
        var cacheDir = RunnerService.PipelineCacheDir;
        PipelineCachePathText.Text = Win(cacheDir);

        var cnfDirs = new[] { (_cnfStorageEntry, CnfOriginalFolder), (_cnfCommunityStorageEntry, CnfCommunityFolder), (_cnfVodkaStorageEntry, CnfVodkaFolder), (_cnfVodkaRdnaStorageEntry, CnfVodkaRdnaFolder), (_cnfGimzzyStorageEntry, CnfGimzzyFolder), (_cnfBogdyStorageEntry, BogdyPackage.Root), (_cnfMiniXsStorageEntry, CnfMiniXsFolder) };
        var cnfCaches = CnfCacheDirs;
        CnfCachePathText.Text = string.Join("\n", cnfCaches.Select(Win));

        var (cacheBytes, cnfCacheBytes, items) = await Task.Run(() =>
        {
            var cBytes = RunnerService.GetDirectorySize(cacheDir);
            var cnfBytes = cnfCaches.Sum(RunnerService.GetDirectorySize);
            var list = _profiles.Select(p =>
            {
                var dir = RunnerService.SourceDir(p);
                var bytes = RunnerService.GetDirectorySize(dir);
                var exists = Directory.Exists(dir);
                return new RunnerStorageItem(
                    p,
                    p.Name,
                    exists ? RunnerService.FormatBytes(bytes) : "Not installed",
                    exists);
            }).ToList();
            // The CNF runners are not profiles: their rows show the size of their folders and cannot be deleted from here.
            foreach (var (entry, dir) in cnfDirs)
                list.Add(new RunnerStorageItem(entry, entry.Name,
                    Directory.Exists(dir) ? RunnerService.FormatBytes(RunnerService.GetDirectorySize(dir)) : "Not installed", false));
            return (cBytes, cnfBytes, list);
        });

        PipelineCacheSizeText.Text = Directory.Exists(cacheDir) ? RunnerService.FormatBytes(cacheBytes) : "0 B";
        DeletePipelineCacheButton.IsEnabled = Directory.Exists(cacheDir);
        CnfCacheSizeText.Text = RunnerService.FormatBytes(cnfCacheBytes);
        DeleteCnfCacheButton.IsEnabled = cnfCaches.Any(Directory.Exists);
        RunnerStorageList.ItemsSource = items;
    }

    internal async void DeletePipelineCache_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            await Task.Run(() => RunnerService.DeleteDirectorySafe(RunnerService.PipelineCacheDir));
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            await LocBox.Show("Failed to delete pipeline cache: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    internal async void DeleteRunner_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RunnerProfile profile }) return;
        try
        {
            // All or nothing, so a half-deleted source cannot block the next install (see RemoveRunnerFolder).
            await Task.Run(() => RunnerService.RemoveRunnerFolder(RunnerService.SourceDir(profile)));
            _config.InstalledVersions.Remove(profile.Id);
            _configService.Save(_config);

            // Show it as not installed right away: card colour, its launch-options gear, and the Launch Options list.
            SyncCardInstallState(profile, installed: false);
            LoadLaunchOptionsEditor();

            await RefreshStorageAsync();
            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();   // also refreshes anything else that counts installed runners
        }
        catch (Exception ex)
        {
            await LocBox.Show($"Failed to delete {profile.Name}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void ShutdownApp() =>
        (Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.Shutdown();

    /// <summary>A web link (a link-styled button whose Tag is the address).</summary>
    internal void Link_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Tag: string url }) Platforms.Current.OpenUrl(url);
        e.Handled = true;
    }
}
