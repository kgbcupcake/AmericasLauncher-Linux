// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using AmericasLauncher.Controls;

namespace AmericasLauncher;

/// <summary>
/// The controls of the pages (Pages/*.axaml), under the names MainWindow's code has always used for them. Each
/// page's layout is its own file since the window's one layout file was split; the code that works with the
/// controls stayed in MainWindow, and reaches them through these. A control is null until its page is built, as a
/// control of the window itself was before: the code that runs that early checks for it.
/// </summary>
public partial class MainWindow
{
    /// <summary>The window, for the pages to pass their events on to (there is one).</summary>
    internal static MainWindow? Current { get; private set; }

    // ---- SaveBackupPage (SaveBackupView)
    private StackPanel SaveBackupPanel => SaveBackupView?.SaveBackupPanel!;


    // ---- LaunchPage (LaunchView)
    private ListBox RunnerBox => LaunchView?.RunnerBox!;
    private TextBlock RunnerColorLegendTitle => LaunchView?.RunnerColorLegendTitle!;
    private TextBlock RunnerColorLegendText => LaunchView?.RunnerColorLegendText!;
    private Button GpuButton => LaunchView?.GpuButton!;
    private Button ConsoleButton => LaunchView?.ConsoleButton!;
    private Button UpdateSourceButton => LaunchView?.UpdateSourceButton!;
    private Button InstallButton => LaunchView?.InstallButton!;
    private Button LeilaInstallLastButton => LaunchView?.LeilaInstallLastButton!;
    private Button LeilaInstallOldButton => LaunchView?.LeilaInstallOldButton!;
    private Button LaunchButton => LaunchView?.LaunchButton!;
    private Button LaunchChecksButton => LaunchView?.LaunchChecksButton!;
    private Button LaunchReportButton => LaunchView?.LaunchReportButton!;
    private TextBlock VersionText => LaunchView?.VersionText!;
    private TextBlock StatusText => LaunchView?.StatusText!;
    private Border MissingPathsBanner => LaunchView?.MissingPathsBanner!;
    private ProgressBar Progress => LaunchView?.Progress!;
    private AnsiLogBox LogBox => LaunchView?.LogBox!;
    private Grid LogInputPanel => LaunchView?.LogInputPanel!;
    private TextBox LogInputBox => LaunchView?.LogInputBox!;
    private TextBox RunnerCatalogSearch => LaunchView?.RunnerCatalogSearch!;
    private TextBlock RunnerCatalogCount => LaunchView?.RunnerCatalogCount!;
    private TextBlock RunnerCatalogStatus => LaunchView?.RunnerCatalogStatus!;
    private StackPanel RunnerCatalogFilters => LaunchView?.RunnerCatalogFilters!;
    private Button RunnerCatalogManage => LaunchView?.RunnerCatalogManage!;
    private WrapPanel RunnerCatalogCards => LaunchView?.RunnerCatalogCards!;
    private Border PengvinLauncherTile => LaunchView?.PengvinLauncherTile!;
    private UniformGrid LauncherTiles => LaunchView?.LauncherTiles!;
    private TextBlock LaunchersEmptyText => LaunchView?.LaunchersEmptyText!;
    private Expander LaunchConsoleExpander => LaunchView?.LaunchConsoleExpander!;

    // ---- HomePage (HomeView)
    private StackPanel RecentSessionsPanel => HomeView?.RecentSessionsPanel!;
    private TextBlock RecentSessionsEmptyText => HomeView?.RecentSessionsEmptyText!;
    private TextBlock HomeHealthSummaryText => HomeView?.HomeHealthSummaryText!;
    private StackPanel HomeHealthPanel => HomeView?.HomeHealthPanel!;
    private TextBlock MonthlyPlayTimeText => HomeView?.MonthlyPlayTimeText!;
    private TextBlock MonthlySessionsText => HomeView?.MonthlySessionsText!;
    private TextBlock OneClickInfoText => HomeView?.OneClickInfoText!;
    private Button OneClickSetupButton => HomeView?.OneClickSetupButton!;
    private Button OneClickCheckButton => HomeView?.OneClickCheckButton!;
    private Button OneClickBuildButton => HomeView?.OneClickBuildButton!;
    private Button OneClickPlayButton => HomeView?.OneClickPlayButton!;
    private TextBlock OneClickStatusText => HomeView?.OneClickStatusText!;
    private Button OneClickGearButton => HomeView?.OneClickGearButton!;
    private Popup OneClickMenu => HomeView?.OneClickMenu!;
    private Button OneClickChangeButton => HomeView?.OneClickChangeButton!;
    private Button OneClickNewButton => HomeView?.OneClickNewButton!;
    private Button OneClickDeleteButton => HomeView?.OneClickDeleteButton!;
    private StackPanel ProfilesPanel => HomeView?.ProfilesPanel!;
    private TextBlock ProfilesEmptyText => HomeView?.ProfilesEmptyText!;
    private Button ProfileSaveButton => HomeView?.ProfileSaveButton!;

    // ---- DarnerPage (NvidiaView)
    private Button NvidiaGearButton => NvidiaView?.NvidiaGearButton!;
    private Popup NvidiaGearMenu => NvidiaView?.NvidiaGearMenu!;
    private TextBlock NvidiaStatusText => NvidiaView?.NvidiaStatusText!;
    private Button NvidiaInstallButton => NvidiaView?.NvidiaInstallButton!;
    private Popup NvidiaInstallMenu => NvidiaView?.NvidiaInstallMenu!;
    private Button NvidiaInstallLastButton => NvidiaView?.NvidiaInstallLastButton!;
    private Button NvidiaInstallOldButton => NvidiaView?.NvidiaInstallOldButton!;
    private Button NvidiaCheckButton => NvidiaView?.NvidiaCheckButton!;
    private Button NvBuildAddButton => NvidiaView?.NvBuildAddButton!;
    private Button NvBuildRollbackButton => NvidiaView?.NvBuildRollbackButton!;
    private Border NvBuildsSection => NvidiaView?.NvBuildsSection!;
    private ComboBox NvBuildBox => NvidiaView?.NvBuildBox!;
    private Button NvBuildManageButton => NvidiaView?.NvBuildManageButton!;
    private StackPanel NvBuildsPanel => NvidiaView?.NvBuildsPanel!;
    private Expander NvSettingsExpander => NvidiaView?.NvSettingsExpander!;
    private TextBlock NvSettingsLockText => NvidiaView?.NvSettingsLockText!;
    private StackPanel NvSettingsBody => NvidiaView?.NvSettingsBody!;
    private ComboBox NvDlssBox => NvidiaView?.NvDlssBox!;
    private ComboBox NvFramegenBox => NvidiaView?.NvFramegenBox!;
    private ComboBox NvFgTypeBox => NvidiaView?.NvFgTypeBox!;
    private ComboBox NvFpsBox => NvidiaView?.NvFpsBox!;
    private ComboBox NvConsoleBox => NvidiaView?.NvConsoleBox!;
    private StackPanel NvXResRow => NvidiaView?.NvXResRow!;
    private ComboBox NvXResBox => NvidiaView?.NvXResBox!;
    private StackPanel NvSResRow => NvidiaView?.NvSResRow!;
    private ComboBox NvSResBox => NvidiaView?.NvSResBox!;
    private ComboBox NvModelBox => NvidiaView?.NvModelBox!;
    private ComboBox NvTexQualityBox => NvidiaView?.NvTexQualityBox!;
    private CheckBox NvMfgCheck => NvidiaView?.NvMfgCheck!;
    private CheckBox NvFpsLineCheck => NvidiaView?.NvFpsLineCheck!;
    private CheckBox NvPanelCheck => NvidiaView?.NvPanelCheck!;
    private CheckBox NvFullscreenCheck => NvidiaView?.NvFullscreenCheck!;
    private CheckBox NvMouseCheck => NvidiaView?.NvMouseCheck!;
    private CheckBox NvMnkCheck => NvidiaView?.NvMnkCheck!;
    private CheckBox NvPreloadCheck => NvidiaView?.NvPreloadCheck!;
    private CheckBox NvPreloadNewCheck => NvidiaView?.NvPreloadNewCheck!;
    private Expander NvOtherExpander => NvidiaView?.NvOtherExpander!;
    private StackPanel NvOtherPanel => NvidiaView?.NvOtherPanel!;
    private Button NvSaveSettingsButton => NvidiaView?.NvSaveSettingsButton!;
    private TextBlock NvSettingsStatus => NvidiaView?.NvSettingsStatus!;
    private Border NvPreloadCard => NvidiaView?.NvPreloadCard!;
    private TextBlock NvPreloadTitleText => NvidiaView?.NvPreloadTitleText!;
    private TextBlock NvPreloadStepText => NvidiaView?.NvPreloadStepText!;
    private ProgressBar NvPreloadBar => NvidiaView?.NvPreloadBar!;
    private TextBlock NvPreloadCountText => NvidiaView?.NvPreloadCountText!;
    private AnsiLogBox NvidiaLogBox => NvidiaView?.NvidiaLogBox!;
    private TextBox NvidiaInputBox => NvidiaView?.NvidiaInputBox!;
    private Button NvChecksButton => NvidiaView?.NvChecksButton!;
    private Button NvReportButton => NvidiaView?.NvReportButton!;
    private Button NvidiaStopButton => NvidiaView?.NvidiaStopButton!;
    private Button NvidiaFramegenButton => NvidiaView?.NvidiaFramegenButton!;

    // ---- PortStatusPage (PortStatusView)
    private Run PortUpdatedText => PortStatusView?.PortUpdatedText!;
    private Button PortReportButton => PortStatusView?.PortReportButton!;
    private Button PortRefreshButton => PortStatusView?.PortRefreshButton!;
    private TextBlock PortLeaderNameText => PortStatusView?.PortLeaderNameText!;
    private ProgressBar PortOverallProgressBar => PortStatusView?.PortOverallProgressBar!;
    private TextBlock PortOverallScoreText => PortStatusView?.PortOverallScoreText!;
    private TextBlock PortTop3Text => PortStatusView?.PortTop3Text!;
    private ItemsControl PortRaceList => PortStatusView?.PortRaceList!;
    private ItemsControl PortHubList => PortStatusView?.PortHubList!;
    private TextBlock PortSourceText => PortStatusView?.PortSourceText!;
    private Button PortSourceLink => PortStatusView?.PortSourceLink!;
    private TextBlock PortSourceLinkText => PortStatusView?.PortSourceLinkText!;
    private Button PortwatchRaceButton => PortStatusView?.PortwatchRaceButton!;
    private Button GtaHubRaceButton => PortStatusView?.GtaHubRaceButton!;

    // ---- RunnersPage (RunnersView)
    // (its lists are filled in MainWindow.RunnerDirectory.cs)

    // ---- VodkaPage (VodkaView)
    private TextBlock VodkaStatusText => VodkaView?.VodkaStatusText!;
    private Button VodkaFolderButton => VodkaView?.VodkaFolderButton!;
    private ItemsControl VodkaRuntimeList => VodkaView?.VodkaRuntimeList!;

    // ---- External launcher setup, opened from the cards on Launch
    private Pages.SixMPage SixMView { get; } = new();
    private Pages.AmericasMPage AmericasMView { get; } = new();
    private Pages.VimpPage VimpView { get; } = new();

    // ---- VimpPage (VimpView)
    private TextBlock VimpStateText => VimpView?.VimpStateText!;
    private Ellipse VimpStateDot => VimpView?.VimpStateDot!;
    private TextBlock VimpRunnersText => VimpView?.VimpRunnersText!;
    private TextBlock VimpStatusText => VimpView?.VimpStatusText!;
    private Button VimpOpenButton => VimpView?.VimpOpenButton!;
    private Button VimpInstallButton => VimpView?.VimpInstallButton!;
    private Button VimpCheckButton => VimpView?.VimpCheckButton!;
    private Button VimpUpdateButton => VimpView?.VimpUpdateButton!;
    private Button VimpDeleteButton => VimpView?.VimpDeleteButton!;
    private Button VimpFolderButton => VimpView?.VimpFolderButton!;

    // ---- SixMPage (SixMView)
    private TextBlock SixMStatusText => SixMView?.SixMStatusText!;
    private TextBlock SixMStateText => SixMView?.SixMStateText!;
    private Ellipse SixMStateDot => SixMView?.SixMStateDot!;
    private Button SixMOpenButton => SixMView?.SixMOpenButton!;
    private Button SixMInstallButton => SixMView?.SixMInstallButton!;
    private Button SixMUpdateButton => SixMView?.SixMUpdateButton!;
    private TextBlock SixMRepoLinkText => SixMView?.SixMRepoLinkText!;
    private TextBlock AmericasMRepoLinkText => AmericasMView?.AmericasMRepoLinkText!;
    private TextBlock VimpRepoLinkText => VimpView?.VimpRepoLinkText!;
    private Button SixMCheckButton => SixMView?.SixMCheckButton!;
    private Button SixMFolderButton => SixMView?.SixMFolderButton!;
    private Button SixMQuitButton => SixMView?.SixMQuitButton!;
    private StackPanel SixMFolderList => SixMView?.SixMFolderList!;

    // ---- AmericasMPage (AmericasMView)
    private TextBlock AmericasMStatusText => AmericasMView?.AmericasMStatusText!;
    private TextBlock AmericasMStateText => AmericasMView?.AmericasMStateText!;
    private Ellipse AmericasMStateDot => AmericasMView?.AmericasMStateDot!;
    private Button AmericasMOpenButton => AmericasMView?.AmericasMOpenButton!;
    private Button AmericasMInstallButton => AmericasMView?.AmericasMInstallButton!;
    private Button AmericasMCheckButton => AmericasMView?.AmericasMCheckButton!;
    private Button AmericasMFolderButton => AmericasMView?.AmericasMFolderButton!;
    private StackPanel AmericasMFolderList => AmericasMView?.AmericasMFolderList!;

    // ---- SuspectPage (SuspectView, on the Larp Based page beside its runner list)
    private Pages.SuspectPage? SuspectView => CnfView?.SuspectView;
    private Border CnfCardSuspect => CnfView?.CnfCardSuspect!;
    private Ellipse CnfCardSuspectDot => CnfView?.CnfCardSuspectDot!;
    private ScrollViewer CnfDetailScroll => CnfView?.CnfDetailScroll!;
    private TextBlock SuspectStatusText => SuspectView?.SuspectStatusText!;
    private TextBlock SuspectStateText => SuspectView?.SuspectStateText!;
    private Ellipse SuspectStateDot => SuspectView?.SuspectStateDot!;
    private Button SuspectOpenButton => SuspectView?.SuspectOpenButton!;
    private Button SuspectInstallButton => SuspectView?.SuspectInstallButton!;
    private Button SuspectCheckButton => SuspectView?.SuspectCheckButton!;
    private Button SuspectFolderButton => SuspectView?.SuspectFolderButton!;
    private StackPanel SuspectFolderList => SuspectView?.SuspectFolderList!;

    // ---- FoxHoundPage (FoxHoundView)
    private TextBlock FoxHoundStatusText => FoxHoundView?.FoxHoundStatusText!;
    private Button FoxHoundInstallButton => FoxHoundView?.FoxHoundInstallButton!;
    private Popup FoxHoundInstallMenu => FoxHoundView?.FoxHoundInstallMenu!;
    private Button FoxHoundInstallLastButton => FoxHoundView?.FoxHoundInstallLastButton!;
    private Button FoxHoundInstallOldButton => FoxHoundView?.FoxHoundInstallOldButton!;
    private Button FoxHoundCheckButton => FoxHoundView?.FoxHoundCheckButton!;
    private Button FoxHoundOpenButton => FoxHoundView?.FoxHoundOpenButton!;
    private Expander FoxSettingsExpander => FoxHoundView?.FoxSettingsExpander!;
    private TextBlock FoxSettingsInfo => FoxHoundView?.FoxSettingsInfo!;
    private TextBox FoxGameExeBox => FoxHoundView?.FoxGameExeBox!;
    private TextBox FoxStreamlineBox => FoxHoundView?.FoxStreamlineBox!;
    private ComboBox FoxResBox => FoxHoundView?.FoxResBox!;
    private ComboBox FoxDlssBox => FoxHoundView?.FoxDlssBox!;
    private ComboBox FoxFramegenBox => FoxHoundView?.FoxFramegenBox!;
    private ComboBox FoxDisplayBox => FoxHoundView?.FoxDisplayBox!;
    private ComboBox FoxFpsBox => FoxHoundView?.FoxFpsBox!;
    private ComboBox FoxTexBox => FoxHoundView?.FoxTexBox!;
    private ComboBox FoxPriorityBox => FoxHoundView?.FoxPriorityBox!;
    private ComboBox FoxProfileBox => FoxHoundView?.FoxProfileBox!;
    private TextBox FoxVramBox => FoxHoundView?.FoxVramBox!;
    private TextBox FoxAmbientBox => FoxHoundView?.FoxAmbientBox!;
    private TextBox FoxWaterBox => FoxHoundView?.FoxWaterBox!;
    private TextBox FoxLogBox => FoxHoundView?.FoxLogBox!;
    private Button FoxSaveButton => FoxHoundView?.FoxSaveButton!;
    private TextBlock FoxSettingsStatus => FoxHoundView?.FoxSettingsStatus!;

    // ---- CnfPage (CnfView)
    private TextBlock CnfHeaderDescription => CnfView?.CnfHeaderDescription!;
    private Border CnfCardOriginal => CnfView?.CnfCardOriginal!;
    private Border CnfCardCommunity => CnfView?.CnfCardCommunity!;
    private Border CnfCardVodka => CnfView?.CnfCardVodka!;
    private Border CnfCardMiniXs => CnfView?.CnfCardMiniXs!;
    private TextBlock CnfCardOriginalUpdate => CnfView?.CnfCardOriginalUpdate!;
    private TextBlock CnfCardCommunityUpdate => CnfView?.CnfCardCommunityUpdate!;
    private TextBlock CnfCardVodkaUpdate => CnfView?.CnfCardVodkaUpdate!;
    private TextBlock CnfCardMiniXsUpdate => CnfView?.CnfCardMiniXsUpdate!;
    private StackPanel CnfDetailPanel => CnfView?.CnfDetailPanel!;
    private Border CnfHero => CnfView?.CnfHero!;
    private Border CnfHeroArt => CnfView?.CnfHeroArt!;
    private StackPanel CnfHeroText => CnfView?.CnfHeroText!;
    private TextBlock CnfTitleText => CnfView?.CnfTitleText!;
    private TextBlock CnfStateText => CnfView?.CnfStateText!;
    private Avalonia.Controls.Shapes.Ellipse CnfStateDot => CnfView?.CnfStateDot!;
    private Border CnfCardOriginalArt => CnfView?.CnfCardOriginalArt!;
    private Border CnfCardCommunityArt => CnfView?.CnfCardCommunityArt!;
    private Border CnfCardVodkaArt => CnfView?.CnfCardVodkaArt!;
    private Border CnfCardVodkaRdna => CnfView?.CnfCardVodkaRdna!;
    private Border CnfCardGimzzy => CnfView?.CnfCardGimzzy!;
    private Border CnfCardGimzzyArt => CnfView?.CnfCardGimzzyArt!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardGimzzyDot => CnfView?.CnfCardGimzzyDot!;
    private TextBlock CnfCardGimzzyUpdate => CnfView?.CnfCardGimzzyUpdate!;
    private Border CnfCardBogdy => CnfView?.CnfCardBogdy!;
    private Border CnfCardBogdyArt => CnfView?.CnfCardBogdyArt!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardBogdyDot => CnfView?.CnfCardBogdyDot!;
    private TextBlock CnfCardBogdyUpdate => CnfView?.CnfCardBogdyUpdate!;
    private Border CnfCardLmb => CnfView?.CnfCardLmb!;
    private Border CnfCardLmbArt => CnfView?.CnfCardLmbArt!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardLmbDot => CnfView?.CnfCardLmbDot!;
    private TextBlock CnfCardLmbUpdate => CnfView?.CnfCardLmbUpdate!;
    private Border CnfCardVodkaRdnaArt => CnfView?.CnfCardVodkaRdnaArt!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardVodkaRdnaDot => CnfView?.CnfCardVodkaRdnaDot!;
    private TextBlock CnfCardVodkaRdnaUpdate => CnfView?.CnfCardVodkaRdnaUpdate!;
    private Border CnfCardMiniXsArt => CnfView?.CnfCardMiniXsArt!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardOriginalDot => CnfView?.CnfCardOriginalDot!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardCommunityDot => CnfView?.CnfCardCommunityDot!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardVodkaDot => CnfView?.CnfCardVodkaDot!;
    private Avalonia.Controls.Shapes.Ellipse CnfCardMiniXsDot => CnfView?.CnfCardMiniXsDot!;
    private StackPanel CnfVodkaOptionsSection => CnfView?.CnfVodkaOptionsSection!;
    private Avalonia.Controls.Primitives.UniformGrid CnfVodkaOptionsGrid => CnfView?.CnfVodkaOptionsGrid!;
    private Button CnfChooseFolderButton => CnfView?.CnfChooseFolderButton!;
    private StackPanel CnfOriginalFolderItems => CnfView?.CnfOriginalFolderItems!;
    private Button CnfSetDefaultFolderButton => CnfView?.CnfSetDefaultFolderButton!;
    private TextBlock CnfFolderText => CnfView?.CnfFolderText!;
    private Button CnfGitHubButton => CnfView?.CnfGitHubButton!;
    private Popup CnfGearMenu => CnfView?.CnfGearMenu!;
    private TextBlock CnfStatusText => CnfView?.CnfStatusText!;
    private Button CnfInstallButton => CnfView?.CnfInstallButton!;
    private Popup CnfInstallMenu => CnfView?.CnfInstallMenu!;
    private Button CnfCheckButton => CnfView?.CnfCheckButton!;
    private Button CnfPlaySButton => CnfView?.CnfPlaySButton!;
    private Button CnfPlayXButton => CnfView?.CnfPlayXButton!;
    private ComboBox CnfQuickPlayBox => CnfView?.CnfQuickPlayBox!;
    private ComboBox CnfSaveProfileBox => CnfView?.CnfSaveProfileBox!;
    private Button CnfPlayProButton => CnfView?.CnfPlayProButton!;
    private Button CnfPlayLowSpecButton => CnfView?.CnfPlayLowSpecButton!;
    private Button CnfPlayHighEndButton => CnfView?.CnfPlayHighEndButton!;
    private StackPanel CnfLmbAddons => CnfView?.CnfLmbAddons!;
    private CheckBox CnfLmbUltimate => CnfView?.CnfLmbUltimate!;
    private CheckBox CnfLmbViceCity => CnfView?.CnfLmbViceCity!;
    private WrapPanel CnfExtrasPanel => CnfView?.CnfExtrasPanel!;
    private ComboBox CnfResolutionBox => CnfView?.CnfResolutionBox!;
    private Button CnfRuntimeButton => CnfView?.CnfRuntimeButton!;
    private Button CnfPerformanceButton => CnfView?.CnfPerformanceButton!;
    private Button CnfPreSettingsButton => CnfView?.CnfPreSettingsButton!;
    private Border CnfRunnerToolsPanel => CnfView?.CnfRunnerToolsPanel!;
    private Border CnfToolDetailPanel => CnfView?.CnfToolDetailPanel!;
    private TextBlock CnfToolDetailTitle => CnfView?.CnfToolDetailTitle!;
    private TextBlock CnfToolDetailDescription => CnfView?.CnfToolDetailDescription!;
    private StackPanel CnfToolDetailContent => CnfView?.CnfToolDetailContent!;
    private CheckBox CnfWatchdogOffBox => CnfView?.CnfWatchdogOffBox!;
    private Button CnfStopButton => CnfView?.CnfStopButton!;
    private TextBlock CnfSettingsStatusText => CnfView?.CnfSettingsStatusText!;
    private WrapPanel CnfPicturePanel => CnfView?.CnfPicturePanel!;
    private Expander CnfOtherExpander => CnfView?.CnfOtherExpander!;
    private WrapPanel CnfOtherPanel => CnfView?.CnfOtherPanel!;
    private Expander CnfLaunchExpander => CnfView?.CnfLaunchExpander!;
    private WrapPanel CnfLaunchPanel => CnfView?.CnfLaunchPanel!;
    private AnsiLogBox CnfLogBox => CnfView?.CnfLogBox!;
    private TextBox CnfInputBox => CnfView?.CnfInputBox!;

    // ---- SavePage (SaveView)
    private Button AutoSaveInstallButton => SaveView?.AutoSaveInstallButton!;
    private Button AutoSaveReSaveButton => SaveView?.AutoSaveReSaveButton!;
    private Button AutoSaveExportImportButton => SaveView?.AutoSaveExportImportButton!;
    private StackPanel AutoSaveExportImportPanel => SaveView?.AutoSaveExportImportPanel!;
    private TextBlock AutoSaveInfoText => SaveView?.AutoSaveInfoText!;
    private ListBox AutoSaveListBox => SaveView?.AutoSaveListBox!;
    private TextBox SavePathBox => SaveView?.SavePathBox!;
    private Button SaveOpenButton => SaveView?.SaveOpenButton!;
    private TextBlock SaveInfoText => SaveView?.SaveInfoText!;
    private TextBox SaveVicPathBox => SaveView?.SaveVicPathBox!;
    private Button SaveVicOpenButton => SaveView?.SaveVicOpenButton!;
    private TextBlock SaveVicInfoText => SaveView?.SaveVicInfoText!;

    private TextBox CnfSavePathBox => SaveView?.CnfSavePathBox!;
    private Button CnfSaveOpenButton => SaveView?.CnfSaveOpenButton!;
    private TextBox CnfCommunitySavePathBox => SaveView?.CnfCommunitySavePathBox!;
    private Button CnfCommunitySaveOpenButton => SaveView?.CnfCommunitySaveOpenButton!;

    // ---- ModsPage (ModsView)
    private Button MfgInstallButton => ModsView?.MfgInstallButton!;
    private Popup MfgInstallMenu => ModsView?.MfgInstallMenu!;
    private Button MfgCheckButton => ModsView?.MfgCheckButton!;
    private Button MfgDeleteButton => ModsView?.MfgDeleteButton!;
    private TextBlock MfgStatusText => ModsView?.MfgStatusText!;
    private TextBlock MfgRunnersText => ModsView?.MfgRunnersText!;
    private Button WsInstallButton => ModsView?.WsInstallButton!;
    private Popup WsInstallMenu => ModsView?.WsInstallMenu!;
    private Button WsCheckButton => ModsView?.WsCheckButton!;
    private Button WsDeleteButton => ModsView?.WsDeleteButton!;
    private TextBlock WsStatusText => ModsView?.WsStatusText!;
    private TextBlock WsRunnersText => ModsView?.WsRunnersText!;
    private WrapPanel ModsExtraPanel => ModsView?.ModsExtraPanel!;
    private TextBlock ModsUpdateText => InstalledModsView?.ModsUpdateText!;
    private Button ModsCheckUpdatesButton => InstalledModsView?.ModsCheckUpdatesButton!;
    private Button ModsUpdateAllButton => InstalledModsView?.ModsUpdateAllButton!;
    private ComboBox InstalledModsRunnerBox => InstalledModsView?.InstalledRunnerBox!;
    private TextBlock InstalledModsStatus => InstalledModsView?.InstalledModsStatus!;
    private TextBox CnfModsPathBox => FoldersView?.CnfModsPathBox!;
    private MenuItem CnfModsOpenButton => FoldersView?.CnfModsOpenButton!;
    private TextBox CnfCommunityModsPathBox => FoldersView?.CnfCommunityModsPathBox!;
    private MenuItem CnfCommunityModsOpenButton => FoldersView?.CnfCommunityModsOpenButton!;
    private TextBox ModsPathBox => FoldersView?.ModsPathBox!;
    private Button ModsOpenButton => FoldersView?.ModsOpenButton!;
    private TextBlock ModsInfoText => FoldersView?.ModsInfoText!;
    private TextBox ModsListBox => FoldersView?.ModsListBox!;
    private Button ModsCountBadge => FoldersView?.ModsCountBadge!;
    private TextBlock ModsCountText => FoldersView?.ModsCountText!;
    private TextBox ModsVicPathBox => FoldersView?.ModsVicPathBox!;
    private TextBox BogdyModsPathBox => FoldersView?.BogdyModsPathBox!;
    private Button BogdyAddModButton => FoldersView?.BogdyAddModButton!;
    private MenuItem BogdyModsOpenButton => FoldersView?.BogdyModsOpenButton!;
    private Button BogdyBuildButton => FoldersView?.BogdyBuildButton!;
    private Button BogdyMoreButton => FoldersView?.BogdyMoreButton!;
    private Border BogdyUnavailableBadge => FoldersView?.BogdyUnavailableBadge!;
    private StackPanel BogdyUnavailableNote => FoldersView?.BogdyUnavailableNote!;
    private Button ModsVicOpenButton => FoldersView?.ModsVicOpenButton!;
    private TextBlock ModsVicInfoText => FoldersView?.ModsVicInfoText!;
    private TextBox ModsVicListBox => FoldersView?.ModsVicListBox!;
    private Button ModsVicCountBadge => FoldersView?.ModsVicCountBadge!;
    private TextBlock ModsVicCountText => FoldersView?.ModsVicCountText!;
    private Avalonia.Controls.Primitives.UniformGrid ModsFoldersPanel => FoldersView?.ModsFoldersPanel!;

    // ---- SettingsPage (SettingsView)
    private Button CheckLauncherUpdateButton => SettingsView?.CheckLauncherUpdateButton!;
    private ToggleButton AutoUpdateToggle => SettingsView?.AutoUpdateToggle!;
    private ComboBox LauncherChannelBox => SettingsView?.LauncherChannelBox!;
    private TextBlock LauncherChannelHint => SettingsView?.LauncherChannelHint!;
    private ComboBox LauncherVersionBox => SettingsView?.LauncherVersionBox!;
    private Button InstallLauncherVersionButton => SettingsView?.InstallLauncherVersionButton!;
    private TextBlock LauncherUpdateStatusText => SettingsView?.LauncherUpdateStatusText!;
    private Button OpenReleaseButton => SettingsView?.OpenReleaseButton!;
    private Button FindGameButton => SettingsView?.FindGameButton!;
    private TextBlock FindGameStatus => SettingsView?.FindGameStatus!;
    private TextBox GameFolderBox => SettingsView?.GameFolderBox!;
    private TextBox GameExeBox => SettingsView?.GameExeBox!;
    private Grid GamePathsColumns => SettingsView?.GamePathsColumns!;
    private StackPanel LinuxRuntimeFields => SettingsView?.LinuxRuntimeFields!;
    private Border GraphicsCard => SettingsView?.GraphicsCard!;
    private Border LinuxCard => SettingsView?.LinuxCard!;
    private Expander LinuxExpander => SettingsView?.LinuxExpander!;
    private ComboBox ProtonBox => SettingsView?.ProtonBox!;
    private TextBox WinePrefixBox => SettingsView?.WinePrefixBox!;
    private TextBox DxcDirBox => SettingsView?.DxcDirBox!;
    private Button DownloadDxcButton => SettingsView?.DownloadDxcButton!;
    private TextBlock DxcStatusText => SettingsView?.DxcStatusText!;
    private CheckBox XwinLicenseToggle => SettingsView?.XwinLicenseToggle!;
    private TextBlock LinuxToolsText => SettingsView?.LinuxToolsText!;
    private CheckBox GameModeToggle => SettingsView?.GameModeToggle!;
    private CheckBox KeepScreenAwakeToggle => SettingsView?.KeepScreenAwakeToggle!;
    private CheckBox GamescopeToggle => SettingsView?.GamescopeToggle!;
    private TextBox GamescopeArgsBox => SettingsView?.GamescopeArgsBox!;
    private TextBlock GameToolsText => SettingsView?.GameToolsText!;
    private CheckBox ShowAllLogToggle => SettingsView?.ShowAllLogToggle!;
    private CheckBox IntelPresetToggle => SettingsView?.IntelPresetToggle!;
    private TextBlock IntelPresetText => SettingsView?.IntelPresetText!;
    private CheckBox NvidiaOffloadToggle => SettingsView?.NvidiaOffloadToggle!;
    private CheckBox NvidiaSmoothMotionToggle => SettingsView?.NvidiaSmoothMotionToggle!;
    private TextBlock NvidiaText => SettingsView?.NvidiaText!;
    private Border NvidiaCard => SettingsView?.NvidiaCard!;
    private Border PerformanceCard => SettingsView?.PerformanceCard!;
    private CheckBox NvidiaDlssToggle => SettingsView?.NvidiaDlssToggle!;
    private CheckBox NvidiaVrrOffToggle => SettingsView?.NvidiaVrrOffToggle!;
    private CheckBox PerformanceCoresToggle => SettingsView?.PerformanceCoresToggle!;
    private CheckBox LowLatencyToggle => SettingsView?.LowLatencyToggle!;
    private CheckBox WineWaylandToggle => SettingsView?.WineWaylandToggle!;
    private TextBlock PerformanceText => SettingsView?.PerformanceText!;
    private CheckBox LsfgToggle => SettingsView?.LsfgToggle!;
    private TextBox LsfgMultiplierBox => SettingsView?.LsfgMultiplierBox!;
    private CheckBox LsfgPerformanceToggle => SettingsView?.LsfgPerformanceToggle!;
    private TextBlock LsfgText => SettingsView?.LsfgText!;
    private Button LsfgInstallButton => SettingsView?.LsfgInstallButton!;
    private CheckBox FrameLimitToggle => SettingsView?.FrameLimitToggle!;
    private TextBox FrameLimitBox => SettingsView?.FrameLimitBox!;
    private CheckBox NotifyPortsToggle => SettingsView?.NotifyPortsToggle!;
    private ComboBox SteamRunnerBox => SettingsView?.SteamRunnerBox!;
    private ToggleButton SteamDirectToggle => SettingsView?.SteamDirectToggle!;
    private Grid SteamDirectRow => SettingsView?.SteamDirectRow!;
    private ToggleButton SteamShowGameNameToggle => SettingsView?.SteamShowGameNameToggle!;
    private Button AddToSteamButton => SettingsView?.AddToSteamButton!;
    private TextBlock SteamText => SettingsView?.SteamText!;
    private CheckBox NotifyRunnersToggle => SettingsView?.NotifyRunnersToggle!;
    private TextBlock NotifyText => SettingsView?.NotifyText!;
    private Border CustomRunnerCard => SettingsView?.CustomRunnerCard!;
    private Expander CustomRunnersExpander => SettingsView?.CustomRunnersExpander!;
    private TextBox CustomRunnerUrlBox => SettingsView?.CustomRunnerUrlBox!;
    private TextBlock CustomRunnerUrlStatusText => SettingsView?.CustomRunnerUrlStatusText!;
    private TextBox CustomRunner2UrlBox => SettingsView?.CustomRunner2UrlBox!;
    private TextBlock CustomRunner2UrlStatusText => SettingsView?.CustomRunner2UrlStatusText!;
    private TextBox CustomRunner3UrlBox => SettingsView?.CustomRunner3UrlBox!;
    private TextBlock CustomRunner3UrlStatusText => SettingsView?.CustomRunner3UrlStatusText!;
    private Border LaunchOptionsCard => SettingsView?.LaunchOptionsCard!;
    private Expander RunnerSettingsExpander => SettingsView?.RunnerSettingsExpander!;
    private ToggleButton UseRecommendedToggle => SettingsView?.UseRecommendedToggle!;
    private TextBlock RecommendedTitleText => SettingsView?.RecommendedTitleText!;
    private TextBox RecommendedBodyText => SettingsView?.RecommendedBodyText!;
    private ComboBox LaunchOptionsRunnerBox => SettingsView?.LaunchOptionsRunnerBox!;
    private TextBox LaunchOptionsArgsBox => SettingsView?.LaunchOptionsArgsBox!;
    private Grid LaunchEnvHeader => SettingsView?.LaunchEnvHeader!;
    private ItemsControl LaunchEnvRows => SettingsView?.LaunchEnvRows!;
    private TextBlock LaunchEnvEmptyText => SettingsView?.LaunchEnvEmptyText!;
    private Button AddEnvRowButton => SettingsView?.AddEnvRowButton!;
    private Button PasteEnvListButton => SettingsView?.PasteEnvListButton!;
    private Button CopyEnvListButton => SettingsView?.CopyEnvListButton!;
    private Button RemoveAllEnvRowsButton => SettingsView?.RemoveAllEnvRowsButton!;
    private TextBlock LaunchOptionsStatusText => SettingsView?.LaunchOptionsStatusText!;
    private Expander StorageExpander => SettingsView?.StorageExpander!;
    private TextBox CustomRunnersDirBox => SettingsView?.CustomRunnersDirBox!;
    private TextBox CustomCacheDirBox => SettingsView?.CustomCacheDirBox!;
    private TextBlock PipelineCachePathText => SettingsView?.PipelineCachePathText!;
    private TextBlock PipelineCacheSizeText => SettingsView?.PipelineCacheSizeText!;
    private Button DeletePipelineCacheButton => SettingsView?.DeletePipelineCacheButton!;
    private TextBlock CnfCachePathText => SettingsView?.CnfCachePathText!;
    private TextBlock CnfCacheSizeText => SettingsView?.CnfCacheSizeText!;
    private Button DeleteCnfCacheButton => SettingsView?.DeleteCnfCacheButton!;
    private ItemsControl RunnerStorageList => SettingsView?.RunnerStorageList!;
    private ToggleButton ReviewBeforeBuildToggle => SettingsView?.ReviewBeforeBuildToggle!;
    private ToggleButton ShowPreLaunchTipsToggle => SettingsView?.ShowPreLaunchTipsToggle!;
    private ToggleButton DiscordRpcToggle => SettingsView?.DiscordRpcToggle!;
    private ToggleButton ReShadeToggle => SettingsView?.ReShadeToggle!;
    private TextBlock ReShadeStatusText => SettingsView?.ReShadeStatusText!;
}
