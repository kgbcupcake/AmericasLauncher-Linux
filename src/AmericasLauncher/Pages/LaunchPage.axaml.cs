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
    public LaunchPage()
    {
        InitializeComponent();
        // The MP and Launchers cards: three a row on a wide window (two, one when narrower).
        foreach (var grid in new[] { MpTiles, LauncherTiles })
            grid.SizeChanged += (_, e) =>
            {
                var columns = e.NewSize.Width >= 1080 ? 3 : e.NewSize.Width >= 700 ? 2 : 1;
                if (grid.Columns != columns) grid.Columns = columns;
            };
    }

    /// <summary>Which of Play's three entries the page shows.</summary>
    public enum Section { Runners, Mp, Launchers }

    /// <summary>
    /// Play > Runners (your runners and the community's), MP or Launchers (both only the ones the player added):
    /// one page, so every runner action keeps its controls; only the title and the parts shown change.
    /// </summary>
    public void ShowSection(Section section)
    {
        LaunchTitleText.Text = section switch { Section.Mp => "MP", Section.Launchers => "LAUNCHERS", _ => "RUNNERS" };
        LaunchSubtitleText.Text = section switch
        {
            Section.Mp => "Multiplayer launchers you add yourself, from their official repository or a program on this PC.",
            Section.Launchers => "Runner launchers you add yourself, from their official repository or a program on this PC.",
            _ => "Choose a runner to install and play, or one of the community's.",
        };
        RunnersArea.IsVisible = RunnerCatalogManage.IsVisible = RunnerCatalogRefresh.IsVisible = section == Section.Runners;
        _section = section;
        MpArea.IsVisible = section == Section.Mp;
        LaunchersArea.IsVisible = section == Section.Launchers;
        AddLauncherButton.IsVisible = section is Section.Mp or Section.Launchers;
        AddLauncherButton.Content = section == Section.Mp ? "+ Add MP launcher" : "+ Add launcher";
        Avalonia.Automation.AutomationProperties.SetName(AddLauncherButton, section == Section.Mp ? "Add multiplayer launcher" : "Add launcher");
        // The multiplayer launchers run in their own windows; the runner console belongs to the runners.
        LaunchConsoleExpander.IsVisible = section != Section.Mp;
    }

    private static MainWindow? Host => MainWindow.Current;

    private Section _section = Section.Runners;

    /// <summary>Add launcher on Launchers, Add MP launcher on MP: the new card goes to the section it was added from.</summary>
    private void AddLauncher_Click(object? sender, RoutedEventArgs e) => Host?.AddCustomLauncher_Click(multiplayer: _section == Section.Mp);

    private void RunnerCatalogSearch_Changed(object? sender, TextChangedEventArgs e) => Host?.PortwatchLaunchSearchChanged();
    private void RunnerCatalogRefresh_Click(object? sender, RoutedEventArgs e) => Host?.RefreshPortwatchLaunchCatalog();
    private void RunnerCatalogManage_Click(object? sender, RoutedEventArgs e) => Host?.ManagePortwatchLaunchRunners();

    private void Checks_Click(object? sender, RoutedEventArgs e) => Host?.Checks_Click(sender!, e);
    private void Console_Click(object? sender, RoutedEventArgs e) => Host?.Console_Click(sender!, e);
    private void Gpu_Click(object? sender, RoutedEventArgs e) => Host?.Gpu_Click(sender!, e);
    private void Install_Click(object? sender, RoutedEventArgs e) => Host?.Install_Click(sender!, e);
    private void Launch_Click(object? sender, RoutedEventArgs e) => Host?.Launch_Click(sender!, e);
    private void LogInputBox_KeyDown(object? sender, KeyEventArgs e) => Host?.LogInputBox_KeyDown(sender!, e);
    private void LogInputSend_Click(object? sender, RoutedEventArgs e) => Host?.LogInputSend_Click(sender!, e);
    private void LogStop_Click(object? sender, RoutedEventArgs e) => Host?.StopRunnerInstall();
    private void OpenRunnerSettings_Click(object? sender, RoutedEventArgs e) => Host?.OpenRunnerSettings_Click(sender!, e);
    private void RenameRunner_Click(object? sender, RoutedEventArgs e) => Host?.RenameRunner_Click(sender!, e);
    private void Report_Click(object? sender, RoutedEventArgs e) => Host?.Report_Click(sender!, e);
    private void UpdateSource_Click(object? sender, RoutedEventArgs e) => Host?.UpdateSource_Click(sender!, e);
}
