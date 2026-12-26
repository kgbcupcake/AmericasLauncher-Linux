// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Settings page. Only the layout is here (SettingsPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class SettingsPage : UserControl
{
    private bool _linuxAvailable;
    private string _selectedCategory = "GeneralSettingsCard";

    public SettingsPage()
    {
        InitializeComponent();
        ApplyCategory(_selectedCategory);
    }

    public void SetLinuxAvailable()
    {
        _linuxAvailable = true;
        LinuxRuntimeFields.IsVisible = true;
        GamePathsColumns.ColumnDefinitions[1].Width = new GridLength(1, GridUnitType.Star);
        NvidiaCard.IsVisible = true;
        PerformanceCard.IsVisible = true;
        SettingsCategoryTabs.Children.OfType<Button>().Where(b => b.Tag?.ToString() is "GraphicsCard" or "LinuxCard").ToList().ForEach(b => b.IsVisible = true);
        ApplyCategory(_selectedCategory);
    }

    private void ApplyCategory(string category)
    {
        _selectedCategory = category;
        var general = category == "GeneralSettingsCard";
        var game = category == "GamePathsCard";
        var graphics = category == "GraphicsCard";
        var linux = category == "LinuxCard";
        var storage = category == "StorageCard";

        UpdateCard.IsVisible = general;
        GeneralSettingsCard.IsVisible = general;
        GamePathsCard.IsVisible = general || game || linux;
        GraphicsCard.IsVisible = _linuxAvailable && (general || graphics);
        LinuxCard.IsVisible = _linuxAvailable && linux;
        CustomRunnerCard.IsVisible = storage;
        LaunchOptionsCard.IsVisible = storage;
        StorageCard.IsVisible = storage;

        SettingsScrollViewer.ScrollToHome();
    }

    private static MainWindow? Host => MainWindow.Current;

    private void SettingsCategory_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string name } selected) return;
        foreach (var tab in SettingsCategoryTabs.Children.OfType<Button>())
            tab.Classes.Remove("active");
        selected.Classes.Add("active");
        ApplyCategory(name);
    }

    private void AddEnvRow_Click(object? sender, RoutedEventArgs e) => Host?.AddEnvRow_Click(sender!, e);
    private void AutoUpdate_Changed(object? sender, RoutedEventArgs e) => Host?.AutoUpdate_Changed(sender!, e);
    private void LauncherChannel_Changed(object? sender, SelectionChangedEventArgs e) => Host?.LauncherChannel_Changed(sender!, e);
    private void LauncherVersionBox_DropDownOpened(object? sender, EventArgs e) => Host?.LauncherVersionBox_DropDownOpened();
    private void LauncherVersionBox_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Host?.LauncherVersionBox_SelectionChanged();
    private void InstallLauncherVersion_Click(object? sender, RoutedEventArgs e) => Host?.InstallLauncherVersion_Click();
    private void BrowseCustomCacheDir_Click(object? sender, RoutedEventArgs e) => Host?.BrowseCustomCacheDir_Click(sender!, e);
    private void BrowseCustomRunnersDir_Click(object? sender, RoutedEventArgs e) => Host?.BrowseCustomRunnersDir_Click(sender!, e);
    private void BrowseDxc_Click(object? sender, RoutedEventArgs e) => Host?.BrowseDxc_Click(sender!, e);
    private void BrowseExe_Click(object? sender, RoutedEventArgs e) => Host?.BrowseExe_Click(sender!, e);
    private void BrowseFolder_Click(object? sender, RoutedEventArgs e) => Host?.BrowseFolder_Click(sender!, e);
    private void BrowseWinePrefix_Click(object? sender, RoutedEventArgs e) => Host?.BrowseWinePrefix_Click(sender!, e);
    private void CheckLauncherUpdate_Click(object? sender, RoutedEventArgs e) => Host?.CheckLauncherUpdate_Click(sender!, e);
    private void CoolStart_Click(object? sender, RoutedEventArgs e) => Host?.CoolStart_Click(sender!, e);
    private void CopyEnvList_Click(object? sender, RoutedEventArgs e) => Host?.CopyEnvList_Click(sender!, e);
    private void CustomRunnerUrlSave_Click(object? sender, RoutedEventArgs e) => Host?.CustomRunnerUrlSave_Click(sender!, e);
    private void DeleteCnfCache_Click(object? sender, RoutedEventArgs e) => Host?.DeleteCnfCache_Click(sender!, e);
    private void DeletePipelineCache_Click(object? sender, RoutedEventArgs e) => Host?.DeletePipelineCache_Click(sender!, e);
    private void DeleteRunner_Click(object? sender, RoutedEventArgs e) => Host?.DeleteRunner_Click(sender!, e);
    private void AddToSteam_Click(object? sender, RoutedEventArgs e) => Host?.AddToSteam_Click();
    private void SteamRunner_Changed(object? sender, SelectionChangedEventArgs e) => Host?.SteamRunner_Changed();
    private void SteamDirect_Changed(object? sender, RoutedEventArgs e) => Host?.SteamDirect_Changed();
    private void SteamShowGameName_Changed(object? sender, RoutedEventArgs e) => Host?.SteamShowGameName_Changed();
    private void DownloadDxc_Click(object? sender, RoutedEventArgs e) => Host?.DownloadDxc_Click(sender!, e);
    private void FindGame_Click(object? sender, RoutedEventArgs e) => Host?.FindGame_Click(sender!, e);
    private void GameTool_Changed(object? sender, RoutedEventArgs e) => Host?.GameTool_Changed(sender!, e);
    private void GamescopeArgs_LostFocus(object? sender, RoutedEventArgs e) => Host?.GamescopeArgs_LostFocus(sender!, e);
    private void FrameLimit_LostFocus(object? sender, RoutedEventArgs e) => Host?.FrameLimit_LostFocus(sender!, e);
    private void LsfgInstall_Click(object? sender, RoutedEventArgs e) => Host?.LsfgInstall_Click(sender!, e);
    private void LosslessScaling_Click(object? sender, RoutedEventArgs e) => Host?.LosslessScaling_Click(sender!, e);
    private void LsfgMultiplier_LostFocus(object? sender, RoutedEventArgs e) => Host?.LsfgMultiplier_LostFocus(sender!, e);
    private void LaunchOptionsArgs_TextChanged(object? sender, TextChangedEventArgs e) => Host?.LaunchOptionsArgs_TextChanged(sender!, e);
    private void LaunchOptionsRunner_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Host?.LaunchOptionsRunner_SelectionChanged(sender!, e);
    private void ManageProton_Click(object? sender, RoutedEventArgs e) => Host?.ManageProton_Click(sender!, e);
    private void Notify_Changed(object? sender, RoutedEventArgs e) => Host?.Notify_Changed(sender!, e);
    private void OpenRelease_Click(object? sender, RoutedEventArgs e) => Host?.OpenRelease_Click(sender!, e);
    private void PasteEnvList_Click(object? sender, RoutedEventArgs e) => Host?.PasteEnvList_Click(sender!, e);
    private void ProtonBox_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Host?.ProtonBox_SelectionChanged(sender!, e);
    private void RefreshStorage_Click(object? sender, RoutedEventArgs e) => Host?.RefreshStorage_Click(sender!, e);
    private void RemoveAllEnvRows_Click(object? sender, RoutedEventArgs e) => Host?.RemoveAllEnvRows_Click(sender!, e);
    private void RemoveEnvRow_Click(object? sender, RoutedEventArgs e) => Host?.RemoveEnvRow_Click(sender!, e);
    private void ResetCustomCacheDir_Click(object? sender, RoutedEventArgs e) => Host?.ResetCustomCacheDir_Click(sender!, e);
    private void ResetCustomRunnersDir_Click(object? sender, RoutedEventArgs e) => Host?.ResetCustomRunnersDir_Click(sender!, e);
    private void ResetWinePrefix_Click(object? sender, RoutedEventArgs e) => Host?.ResetWinePrefix_Click(sender!, e);
    private void ReviewBeforeBuild_Changed(object? sender, RoutedEventArgs e) => Host?.ReviewBeforeBuild_Changed(sender!, e);
    private void ShowPreLaunchTips_Changed(object? sender, RoutedEventArgs e) => Host?.ShowPreLaunchTips_Changed(sender!, e);
    private void DiscordRpc_Changed(object? sender, RoutedEventArgs e) => Host?.DiscordRpc_Changed(sender!, e);
    private void ReShade_Changed(object? sender, RoutedEventArgs e) => Host?.ReShade_Changed(sender!, e);
    private void GetReShade_Click(object? sender, RoutedEventArgs e) => Host?.GetReShade_Click(sender!, e);
    private void InstallReShade_Click(object? sender, RoutedEventArgs e) => Host?.InstallReShade_Click(sender!, e);
    private void ShowAllLog_Changed(object? sender, RoutedEventArgs e) => Host?.ShowAllLog_Changed(sender!, e);
    private void UseRecommended_Changed(object? sender, RoutedEventArgs e) => Host?.UseRecommended_Changed(sender!, e);
    private void XwinLicense_Changed(object? sender, RoutedEventArgs e) => Host?.XwinLicense_Changed(sender!, e);
}
