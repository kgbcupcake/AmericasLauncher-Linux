// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Launch page: the runners, their settings, and the log of the game. Only the layout is here (LaunchPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class LaunchPage : UserControl
{
    public LaunchPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private async void SixMLauncher_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenExternalLauncherAsync(sixM: true);
    }

    private async void AmericasMLauncher_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenExternalLauncherAsync(sixM: false);
    }

    private async void SixMSetup_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenExternalLauncherAsync(sixM: true, setup: true);
    }

    private async void AmericasMSetup_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenExternalLauncherAsync(sixM: false, setup: true);
    }

    private async void VODKALauncher_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenVodkaLauncherCardAsync();
    }

    private void VODKASetup_Click(object? sender, RoutedEventArgs e) => Host?.ShowVodkaLauncherOptions();

    private async void VimpLauncher_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenVimpCardAsync();
    }

    private async void VimpSetup_Click(object? sender, RoutedEventArgs e)
    {
        if (Host is { } host) await host.OpenVimpCardAsync(setup: true);
    }

    private void PengvinLauncher_Click(object? sender, RoutedEventArgs e) => Host?.OpenPengvinLauncher();

    private void RunnerCatalogSearch_Changed(object? sender, TextChangedEventArgs e) => Host?.PortwatchLaunchSearchChanged();
    private void RunnerCatalogRefresh_Click(object? sender, RoutedEventArgs e) => Host?.RefreshPortwatchLaunchCatalog();
    private void RunnerCatalogManage_Click(object? sender, RoutedEventArgs e) => Host?.ManagePortwatchLaunchRunners();

    private void Checks_Click(object? sender, RoutedEventArgs e) => Host?.Checks_Click(sender!, e);
    private void Console_Click(object? sender, RoutedEventArgs e) => Host?.Console_Click(sender!, e);
    private void Gpu_Click(object? sender, RoutedEventArgs e) => Host?.Gpu_Click(sender!, e);
    private void Install_Click(object? sender, RoutedEventArgs e) => Host?.Install_Click(sender!, e);
    private void Launch_Click(object? sender, RoutedEventArgs e) => Host?.Launch_Click(sender!, e);
    private void LeilaInstallLast_Click(object? sender, RoutedEventArgs e) => Host?.LeilaInstallLast_Click(sender!, e);
    private void LeilaInstallOld_Click(object? sender, RoutedEventArgs e) => Host?.LeilaInstallOld_Click(sender!, e);
    private void LogInputBox_KeyDown(object? sender, KeyEventArgs e) => Host?.LogInputBox_KeyDown(sender!, e);
    private void LogInputSend_Click(object? sender, RoutedEventArgs e) => Host?.LogInputSend_Click(sender!, e);
    private void OpenRunnerSettings_Click(object? sender, RoutedEventArgs e) => Host?.OpenRunnerSettings_Click(sender!, e);
    private void RenameRunner_Click(object? sender, RoutedEventArgs e) => Host?.RenameRunner_Click(sender!, e);
    private void Report_Click(object? sender, RoutedEventArgs e) => Host?.Report_Click(sender!, e);
    private void UpdateSource_Click(object? sender, RoutedEventArgs e) => Host?.UpdateSource_Click(sender!, e);
}
