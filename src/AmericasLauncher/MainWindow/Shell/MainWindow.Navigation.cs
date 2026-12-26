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

/// <summary>What happens when a page is chosen in the sidebar.</summary>
public partial class MainWindow
{
    private async void Nav_Checked(object? sender, RoutedEventArgs e)
    {
        if (LaunchView == null || GamesView == null || GtaHubView == null || PortStatusView == null || RunnersView == null || SettingsView == null || NvidiaView == null || FoxHoundView == null || CnfView == null || VodkaView == null || HomeView == null || SaveBackupView == null || SaveView == null || SaveProfilesView == null || ModsView == null || InstalledModsView == null || FoldersView == null) return;
        // Avalonia raises Checked before it unchecks the group's other buttons (WPF does it the other way
        // round), so the page that was open would stay visible: uncheck the others first.
        if (sender is RadioButton clicked)
            foreach (var other in new[] { HomeNavButton, GamesNavButton, LaunchNavButton, MpNavButton, LaunchersNavButton, NvidiaNavButton, FoxHoundNavButton, CnfNavButton, VodkaNavButton, SaveNavButton, SaveProfilesNavButton,
                         ModsNavButton, InstalledModsNavButton, FoldersNavButton, SaveBackupNavButton, GtaHubNavButton, PortStatusNavButton, RunnersNavButton, SettingsNavButton })
                if (other != clicked) other.IsChecked = false;
        if (sender is RadioButton opened) UnfoldNavSectionOf(opened);   // a page opened from elsewhere shows where it is
        FlushLaunchOptionsSave();   // an edit made just before leaving Settings is saved
        RefreshUpdateBadges();      // a runner installed or updated on the page that was open
        HomeView.IsVisible = HomeNavButton.IsChecked == true;
        GtaHubView.IsVisible = GtaHubNavButton.IsChecked == true;
        if (GtaHubView.IsVisible) GtaHubView.Activate(); else GtaHubView.Deactivate();
        if (HomeNavButton.IsChecked == true) { UpdateOneClickState(); UpdateHomePlayTime(); _ = RefreshHomeChecksAsync(); }
        SaveView.IsVisible = SaveNavButton.IsChecked == true;
        SaveProfilesView.IsVisible = SaveProfilesNavButton.IsChecked == true;
        if (SaveProfilesView.IsVisible) RefreshSaveProfilesPage();
        if (SaveNavButton.IsChecked == true) { RefreshSavePage(); RefreshVictorySavePage(); RefreshAutoSavePage(); }
        ModsView.IsVisible = ModsNavButton.IsChecked == true;
        if (ModsNavButton.IsChecked == true) { RefreshMfgPanel(); RefreshWsPanel(); }
        InstalledModsView.IsVisible = InstalledModsNavButton.IsChecked == true;
        if (InstalledModsNavButton.IsChecked == true) _ = RefreshInstalledModsPageAsync();
        FoldersView.IsVisible = FoldersNavButton.IsChecked == true;
        if (FoldersNavButton.IsChecked == true)
        {
            RefreshModsPage();
            RefreshVictoryModsPage();
            RefreshRunnerModCards();
        }
        GamesView.IsVisible = GamesNavButton.IsChecked == true;
        if (GamesView.IsVisible) RenderGameCards();   // MainWindow.Games.cs
        // Play > Runners, MP and Launchers are one page showing different parts.
        LaunchView.IsVisible = LaunchNavButton.IsChecked == true || MpNavButton.IsChecked == true || LaunchersNavButton.IsChecked == true;
        if (LaunchView.IsVisible)
        {
            LaunchView.ShowSection(MpNavButton.IsChecked == true ? Pages.LaunchPage.Section.Mp
                : LaunchersNavButton.IsChecked == true ? Pages.LaunchPage.Section.Launchers : Pages.LaunchPage.Section.Runners);
            UpdateSixMPage();
            UpdateAmericasMPage();
            UpdatePengvinTile();
            RenderCustomLauncherCards();   // MainWindow.CustomLaunchers.cs
            _ = RefreshPortwatchLaunchCatalogAsync();
        }
        NvidiaView.IsVisible = NvidiaNavButton.IsChecked == true;
        if (NvidiaNavButton.IsChecked == true) { UpdateNvidiaState(); LoadNvidiaSettings(); }
        if (NvidiaNavButton.IsChecked == true || LaunchNavButton.IsChecked == true) _ = RefreshChecksAsync();
        FoxHoundView.IsVisible = FoxHoundNavButton.IsChecked == true;
        if (FoxHoundNavButton.IsChecked == true) { UpdateFoxHoundState(); LoadFoxSettings(); }
        CnfView.IsVisible = CnfNavButton.IsChecked == true;
        VodkaView.IsVisible = VodkaNavButton.IsChecked == true;
        if (VodkaNavButton.IsChecked == true) UpdateVodkaPage();
        if (CnfNavButton.IsChecked == true || SaveNavButton.IsChecked == true || FoldersNavButton.IsChecked == true) MigrateCnfCommunityInstall();
        if (CnfNavButton.IsChecked == true) ShowCnfRunner();
        if (SaveNavButton.IsChecked == true || FoldersNavButton.IsChecked == true) RefreshCnfPaths();
        if (ModsNavButton.IsChecked == true)
        {
            EnsureModInstallerCards();
            OnModsPageShown();
        }
        SaveBackupView.IsVisible = SaveBackupNavButton.IsChecked == true;
        if (SaveBackupNavButton.IsChecked == true) _ = RefreshSaveBackupPageAsync();
        PortStatusView.IsVisible = PortStatusNavButton.IsChecked == true;
        RunnersView.IsVisible = RunnersNavButton.IsChecked == true;
        SettingsView.IsVisible = SettingsNavButton.IsChecked == true;
        if (Localizer.Translating) LocalizerScreen.ApplyAll();

        if (PortStatusNavButton.IsChecked == true && !_portLoadedOnce)
        {
            _portLoadedOnce = true;
            await LoadPortStatusAsync();
        }

        if (SettingsNavButton.IsChecked == true)
        {
            FillSteamSettings();   // runners installed since the start show in Play in Steam starts
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
        }
    }

    // Settings > Launch Options: the runner shown in the editor and its variable rows. Changes save automatically.
    private readonly LaunchOptionsStore _launchStore;
    private RunnerProfile? _launchOptionsRunner;   // the runner whose rows the editor shows
    private RunnerProfile? _launchOptionsTarget;   // set by a card's gear: show this one next
    private readonly System.Collections.ObjectModel.ObservableCollection<EnvVarRow> _envRows = new();
    private bool _loadingLaunchOptions;
    private DispatcherTimer? _launchOptionsSaveTimer;
}
