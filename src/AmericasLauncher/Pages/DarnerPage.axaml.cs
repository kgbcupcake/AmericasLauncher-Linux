// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Darner page: its builds, Game Settings, and its log. Only the layout is here (DarnerPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class DarnerPage : UserControl
{
    public DarnerPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void Checks_Click(object? sender, RoutedEventArgs e) => Host?.Checks_Click(sender!, e);
    private void NvBuildAdd_Click(object? sender, RoutedEventArgs e) => Host?.NvBuildAdd_Click(sender!, e);
    private void NvBuildBox_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Host?.NvBuildBox_SelectionChanged(sender!, e);
    private void NvBuildManage_Click(object? sender, RoutedEventArgs e) => Host?.NvBuildManage_Click(sender!, e);
    private void NvBuildRollback_Click(object? sender, RoutedEventArgs e) => Host?.NvBuildRollback_Click(sender!, e);
    private void NvCompare_Click(object? sender, RoutedEventArgs e) => Host?.NvCompare_Click(sender!, e);
    private void NvConsole_Changed(object? sender, RoutedEventArgs e) => Host?.NvConsole_Changed(sender!, e);
    private void NvDlss_Changed(object? sender, RoutedEventArgs e) => Host?.NvDlss_Changed(sender!, e);
    private void NvKeybinds_Click(object? sender, RoutedEventArgs e) => Host?.NvKeybinds_Click(sender!, e);
    private void NvPreloadNew_Changed(object? sender, RoutedEventArgs e) => Host?.NvPreloadNew_Changed(sender!, e);
    private void NvSRes_Changed(object? sender, RoutedEventArgs e) => Host?.NvSRes_Changed(sender!, e);
    private void NvSaveSettings_Click(object? sender, RoutedEventArgs e) => Host?.NvSaveSettings_Click(sender!, e);
    private void NvSetting_Changed(object? sender, RoutedEventArgs e) => Host?.NvSetting_Changed(sender!, e);
    private void NvSettingsExpander_Expanded(object? sender, RoutedEventArgs e) => Host?.NvSettingsExpander_Expanded(sender!, e);
    private void NvidiaCheck_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaCheck_Click(sender!, e);
    private void NvidiaDeleteExe_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaDeleteExe_Click(sender!, e);
    private void NvidiaFramegen_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaFramegen_Click(sender!, e);
    private void NvidiaGear_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaGear_Click(sender!, e);
    private void NvidiaInputBox_KeyDown(object? sender, KeyEventArgs e) => Host?.NvidiaInputBox_KeyDown(sender!, e);
    private void NvidiaInputSend_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaInputSend_Click(sender!, e);
    private void NvidiaInstallLast_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaInstallLast_Click(sender!, e);
    private void NvidiaInstallOld_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaInstallOld_Click(sender!, e);
    private void NvidiaInstall_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaInstall_Click(sender!, e);
    private void NvidiaStop_Click(object? sender, RoutedEventArgs e) => Host?.NvidiaStop_Click(sender!, e);
    private void Report_Click(object? sender, RoutedEventArgs e) => Host?.Report_Click(sender!, e);
    private void StandaloneDarner_Tapped(object? sender, TappedEventArgs e) => Host?.StandaloneDarner_Tapped(sender, e);
    private void StandaloneFoxHound_Tapped(object? sender, TappedEventArgs e) => Host?.StandaloneFoxHound_Tapped(sender, e);
    private void DarnerReleases_Click(object? sender, RoutedEventArgs e) => Host?.DarnerReleases_Click(sender, e);
}
