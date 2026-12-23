// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// CNF page: the runner cards, and under them the open runner's install, Play, Game settings and log. Only the layout is here (CnfPage.axaml).
/// What the page does is in MainWindow's parts: each event of the page is passed on to MainWindow's method of the same
/// name, and MainWindow reaches the page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class CnfPage : UserControl
{
    public CnfPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void CnfChangeGameFolder_Click(object? sender, RoutedEventArgs e) => Host?.CnfChangeGameFolder_Click(sender!, e);
    private void CnfCardOriginal_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardOriginal_Click(sender, e);
    private void CnfCardCommunity_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardCommunity_Click(sender, e);
    private void CnfCardVodka_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardVodka_Click(sender, e);
    private void CnfCardVodkaRdna_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardVodkaRdna_Click(sender, e);
    private void CnfCardGimzzy_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardGimzzy_Click(sender, e);
    private void CnfCardBogdy_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardBogdy_Click(sender, e);
    private void CnfCardSuspect_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardSuspect_Click(sender, e);
    private void CnfCardLmb_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardLmb_Click(sender, e);
    private void CnfCardMiniXs_Tapped(object? sender, TappedEventArgs e) => Host?.CnfCardMiniXs_Click(sender, e);
    private void CnfResolution_Changed(object? sender, SelectionChangedEventArgs e) => Host?.CnfResolution_Changed(sender, e);
    private void CnfWatchdogOff_Changed(object? sender, RoutedEventArgs e) => Host?.CnfWatchdogOff_Changed(sender, e);
    private void CnfRuntime_Click(object? sender, RoutedEventArgs e) => Host?.CnfRuntime_Click(sender, e);
    private void CnfPerformance_Click(object? sender, RoutedEventArgs e) => Host?.CnfPerformance_Click(sender, e);
    private void CnfPreSettings_Click(object? sender, RoutedEventArgs e) => Host?.CnfPreSettings_Click(sender, e);
    private void CnfReport_Click(object? sender, RoutedEventArgs e) => Host?.CnfReport_Click(sender, e);
    private void CnfCheckFolder_Click(object? sender, RoutedEventArgs e) => Host?.CnfCheckFolder_Click(sender, e);
    private void CnfMoveFolder_Click(object? sender, RoutedEventArgs e) => Host?.CnfMoveFolder_Click(sender, e);
    private void CnfSetDefaultFolder_Click(object? sender, RoutedEventArgs e) => Host?.CnfSetDefaultFolder_Click(sender, e);
    private void CnfUninstall_Click(object? sender, RoutedEventArgs e) => Host?.CnfUninstall_Click(sender, e);
    private void CnfCheck_Click(object? sender, RoutedEventArgs e) => Host?.CnfCheck_Click(sender!, e);
    private void CnfGear_Click(object? sender, RoutedEventArgs e) => Host?.CnfGear_Click(sender!, e);
    private void CnfGitHub_Click(object? sender, RoutedEventArgs e) => Host?.CnfGitHub_Click(sender!, e);
    private void CnfOpenFolder_Click(object? sender, RoutedEventArgs e) => Host?.CnfOpenFolder_Click();
    private void CnfInputBox_KeyDown(object? sender, KeyEventArgs e) => Host?.CnfInputBox_KeyDown(sender!, e);
    private void CnfInstallFile_Click(object? sender, RoutedEventArgs e) => Host?.CnfInstallFile_Click(sender!, e);
    private void CnfInstallLast_Click(object? sender, RoutedEventArgs e) => Host?.CnfInstallLast_Click(sender!, e);
    private void CnfInstallOld_Click(object? sender, RoutedEventArgs e) => Host?.CnfInstallOld_Click(sender!, e);
    private void CnfInstall_Click(object? sender, RoutedEventArgs e) => Host?.CnfInstall_Click(sender!, e);
    private void CnfPlayS_Click(object? sender, RoutedEventArgs e) => Host?.CnfPlayS_Click(sender!, e);
    private void CnfPlayX_Click(object? sender, RoutedEventArgs e) => Host?.CnfPlayX_Click(sender!, e);
    private void CnfQuickPlay_Changed(object? sender, SelectionChangedEventArgs e) => Host?.CnfQuickPlay_Changed(sender, e);
    private void CnfSaveProfile_Changed(object? sender, SelectionChangedEventArgs e) => Host?.CnfSaveProfile_Changed();
    private void CnfPresetDefault_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Host?.CnfPresetDefault_Click();
    private void CnfRunnerSettingsBack_Click(object? sender, RoutedEventArgs e) => Host?.CnfRunnerSettingsBack_Click(sender!, e);
    private void CnfToolDetailClose_Click(object? sender, RoutedEventArgs e) => Host?.CnfToolDetailClose_Click(sender!, e);
    private void CnfPlayLowSpec_Click(object? sender, RoutedEventArgs e) => Host?.CnfPlayLowSpec_Click(sender, e);
    private void CnfPlayHighEnd_Click(object? sender, RoutedEventArgs e) => Host?.CnfPlayHighEnd_Click(sender, e);
    private void LmbAddon_Click(object? sender, RoutedEventArgs e) => Host?.LmbAddon_Click(sender, e);
    private void CnfPlayPro_Click(object? sender, RoutedEventArgs e) => Host?.CnfPlayPro_Click(sender!, e);
    private void CnfSend_Click(object? sender, RoutedEventArgs e) => Host?.CnfSend_Click(sender!, e);
    private void CnfStop_Click(object? sender, RoutedEventArgs e) => Host?.CnfStop_Click(sender!, e);
}
