// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Tequila on Play > Launchers (Services/TequilaLauncher.cs): Install downloads its newest release and checks it against
/// the release's SHA256SUMS.txt; then Open launcher starts tequila-launcher.exe as the player's own launchers start
/// (through Proton on Linux, with WebView2 prepared first). Update, Open folder and Uninstall are in its ··· menu.
/// </summary>
public partial class MainWindow
{
    /// <summary>What Tequila's card shows while it is being installed or updated, or null when nothing runs.</summary>
    private string? _tequilaStage;

    private Control TequilaLauncherCard()
    {
        var installed = TequilaLauncher.InstalledExe();
        var picture = new ImageBrush(Pages.RunnersPage.FallbackFor("tequila")) { Stretch = Stretch.UniformToFill };
        var art = new Border();
        art.Classes.Add("CardArt");
        CornerArt(art, picture);

        var icon = new Border { Background = picture };
        icon.Classes.Add("CardIcon");
        var title = new TextBlock { Text = TequilaLauncher.Name };
        title.Classes.Add("CardTitle");
        var kind = new TextBlock
        {
            Text = "Runner launcher" + (installed != null && TequilaLauncher.InstalledVersion is { Length: > 0 } version ? " · " + version : "")
                   + (OperatingSystem.IsWindows() ? "" : " · through Proton")
        };
        kind.Classes.Add("CardKind");
        var names = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        names.Children.Add(title);
        names.Children.Add(kind);
        Grid.SetColumn(names, 1);
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        head.Classes.Add("CardHead");
        head.Children.Add(icon);
        head.Children.Add(names);

        var description = new TextBlock
        {
            Text = "VODKA's continuation by recompdev, with a launcher of its own for the game folder, runtimes, mods and " +
                   "settings. Made for NVIDIA RTX; AMD and Intel support is early."
        };
        description.Classes.Add("CardDescription");

        var busy = _tequilaStage != null || _openingCustomLauncher != null;
        var primary = new Button
        {
            Theme = Dialogs.Theme("PatriotBlueButton"), IsEnabled = !busy,
            Content = IconLabel("", _tequilaStage ?? (installed != null ? "Open launcher" : "Install"))
        };
        primary.Classes.Add("CardPrimary");
        AutomationPropertiesName(primary, installed != null ? "Open Tequila launcher" : "Install Tequila");
        ToolTip.SetTip(primary, installed != null
            ? "Opens Tequila's own launcher, where you pick the game folder, runtimes and settings and start the game."
            : "Downloads Tequila's newest release from GitHub, checks it against its published SHA-256 and installs it.");
        primary.Click += (_, _) =>
        {
            if (TequilaLauncher.InstalledExe() is { } exe) _ = OpenTequilaLauncherAsync(exe);
            else _ = InstallTequilaAsync();
        };

        var actions = new StackPanel();
        actions.Classes.Add("CardActions");
        actions.Children.Add(primary);
        (string Name, Action Action)?[] items = installed != null
            ? [("Open launcher", () => _ = OpenTequilaLauncherAsync(installed)), ("Update", () => _ = InstallTequilaAsync()),
               ("Open folder", () => OpenFolder(TequilaLauncher.Folder)), ("Releases page", () => Platforms.Current.OpenUrl(TequilaLauncher.RepoUrl + "/releases")),
               null, ("Uninstall", () => _ = UninstallTequilaAsync())]
            : [("Install", () => _ = InstallTequilaAsync()), ("Releases page", () => Platforms.Current.OpenUrl(TequilaLauncher.RepoUrl + "/releases"))];
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        foreach (var item in items)
        {
            if (item is not { } entry) { menu.Items.Add(new Separator()); continue; }
            var menuItem = new MenuItem { Header = entry.Name, IsEnabled = !busy };
            menuItem.Click += (_, _) => entry.Action();
            menu.Items.Add(menuItem);
        }
        var more = new Button { Theme = Dialogs.Theme("SecondaryButton"), Content = "···", Flyout = menu };
        more.Classes.Add("CardSecondary");
        ToolTip.SetTip(more, installed != null ? "Update, open folder or uninstall" : "Install or open the releases page");
        AutomationPropertiesName(more, "Tequila options");
        actions.Children.Add(more);

        var content = new StackPanel();
        content.Children.Add(head);
        content.Children.Add(description);
        content.Children.Add(actions);
        var panel = new Panel();
        panel.Children.Add(art);
        panel.Children.Add(content);
        // Right-click anywhere on the card: the same entries as ···.
        var card = new Border { Child = panel, ContextMenu = busy ? null : CardMenu(items) };
        card.Classes.Add("LauncherCard");
        return card;
    }

    private void SetTequilaStage(string? stage) => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
    {
        _tequilaStage = stage;
        RenderCustomLauncherCards();
    });

    /// <summary>
    /// Install and Update: Tequila's newest release, downloaded, checked against its SHA256SUMS.txt and unpacked
    /// (RunnerService.InstallLatestReleaseAsync). Tequila's own files in its folder (settings, logs) are kept on an update.
    /// </summary>
    private async Task InstallTequilaAsync()
    {
        if (_tequilaStage != null) return;
        var update = TequilaLauncher.InstalledExe() != null;
        if (!update && await LocBox.Show(
                "Install Tequila?\n\nThe launcher downloads Tequila's newest release from github.com/recompdev/tequila (about 70 MB), " +
                "checks it against the SHA-256 the release publishes, and puts it in " + TequilaLauncher.Folder + ".\n\n" +
                "Tequila is made by recompdev. Its own launcher then sets up the game folder and runtimes.",
                TequilaLauncher.Name, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        SetTequilaStage(update ? "Updating…" : "Installing…");
        if (LaunchConsoleExpander is { } console) console.IsExpanded = true;
        try
        {
            var result = await _runners.InstallLatestReleaseAsync(TequilaLauncher.Profile, ReleaseHttp, Log);
            if (result == true && TequilaLauncher.InstalledExe() != null)
                Log($"[ok] Tequila {TequilaLauncher.InstalledVersion} is ready. Open launcher starts it.");
            else
            {
                var why = result == null
                    ? "Tequila's releases could not be read, or the newest one has no tequila-win64.zip."
                    : "The download did not finish or did not match its published SHA-256. The runner console says why.";
                Log("[!!] Tequila was not installed. " + why);
                await LocBox.Show("Tequila was not installed. " + why, TequilaLauncher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException
            or System.Net.Http.HttpRequestException or OperationCanceledException)
        {
            Log("[!!] Tequila was not installed: " + ex.Message);
        }
        finally
        {
            SetTequilaStage(null);
        }
    }

    /// <summary>Opens tequila-launcher.exe as the player's own Windows launchers open (Proton and WebView2 on Linux).</summary>
    private Task OpenTequilaLauncherAsync(string exe) =>
        OpenCustomLauncherAsync(new CustomLauncher { Id = "tequila", Name = TequilaLauncher.Name, Path = exe });

    private async Task UninstallTequilaAsync()
    {
        if (await LocBox.Show(
                "Uninstall Tequila?\n\nIts folder is removed, with everything Tequila keeps in it: " + TequilaLauncher.Folder +
                "\n\nThe game's own files are not touched.",
                TequilaLauncher.Name, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        try
        {
            RunnerService.RemoveRunnerFolder(TequilaLauncher.Folder);
            Log("Tequila uninstalled.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            await LocBox.Show("Tequila could not be uninstalled: " + ex.Message, TequilaLauncher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RenderCustomLauncherCards();
    }
}
