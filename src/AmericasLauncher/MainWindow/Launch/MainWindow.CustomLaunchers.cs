// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Play > Launchers: the launchers the player added (AppConfig.Launchers), each a card with Open launcher and a ··· menu
/// (Arguments, Rename, Remove; Update, Open folder and Releases page for one installed from its repository,
/// MainWindow.RepoLaunchers.cs). None is built in. How each one starts: Services/CustomLaunchers.cs.
/// Experimental: added after VODKA's own launcher could no longer be offered, so players can add such a launcher themselves.
/// </summary>
public partial class MainWindow
{
    private const string LaunchersCaption = "Launchers";

    /// <summary>The cards of the player's launchers in LauncherTiles, so they can be built again.</summary>
    private readonly List<Control> _customLauncherCards = new();
    private readonly Dictionary<string, TextBlock> _customLauncherStatusLabels = new();
    private string? _openingCustomLauncher;
    private string _customLauncherStatus = "";

    /// <summary>The player's launchers: multiplayer ones on Play > MP (MpTiles), the others on Play > Launchers (LauncherTiles).</summary>
    internal void RenderCustomLauncherCards()
    {
        if (LaunchView is not { LauncherTiles: { } tiles, MpTiles: { } mpTiles }) return;
        _config.Launchers ??= new();
        foreach (var card in _customLauncherCards)
        {
            tiles.Children.Remove(card);
            mpTiles.Children.Remove(card);
        }
        _customLauncherCards.Clear();
        _customLauncherStatusLabels.Clear();
        foreach (var launcher in _config.Launchers)
        {
            var card = CustomLauncherCard(launcher);
            _customLauncherCards.Add(card);
            (launcher.Multiplayer ? mpTiles : tiles).Children.Add(card);
        }
        // Suggestions after the player's own (Services/LauncherSuggestions.cs), until they add them.
        foreach (var multiplayer in new[] { true, false })
            foreach (var suggestion in LauncherSuggestions.Offered(_config.Launchers, multiplayer))
            {
                var card = SuggestionCard(suggestion);
                _customLauncherCards.Add(card);
                (multiplayer ? mpTiles : tiles).Children.Add(card);
            }
        UpdateLaunchersEmptyText();
    }

    /// <summary>A suggested project: its name, repository and what it is, and Add, which installs it from that repository.</summary>
    private Control SuggestionCard(LauncherSuggestion suggestion)
    {
        var picture = new ImageBrush(Pages.RunnersPage.FallbackFor(suggestion.Repo)) { Stretch = Stretch.UniformToFill };
        var art = new Border();
        art.Classes.Add("CardArt");
        CornerArt(art, picture);
        var icon = new Border { Background = BundledIconBrush(suggestion.Icon) ?? picture };
        icon.Classes.Add("CardIcon");
        var title = new TextBlock { Text = suggestion.Name };
        title.Classes.Add("CardTitle");
        var repoLabel = RepoAddress.Parse(suggestion.Repo) is { } address ? RepoLauncherRelease.Label(address) : suggestion.Repo;
        var kind = new TextBlock { Text = "Built in · " + repoLabel };
        kind.Classes.Add("CardKind");
        var names = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        names.Children.Add(title);
        names.Children.Add(kind);
        Grid.SetColumn(names, 1);
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        head.Classes.Add("CardHead");
        head.Children.Add(icon);
        head.Children.Add(names);
        var description = new TextBlock { Text = suggestion.Description };
        description.Classes.Add("CardDescription");

        var add = new Button { Theme = Dialogs.Theme("PatriotBlueButton"), Content = IconLabel("", "Install") };
        add.Classes.Add("CardPrimary");
        AutomationPropertiesName(add, "Add " + suggestion.Name);
        ToolTip.SetTip(add, $"Installs {suggestion.Name}'s newest release from {repoLabel}, after showing who published it and checking its SHA-256.");
        add.Click += async (_, _) => await AddRepoLauncherAsync(suggestion.Multiplayer, suggestion.Repo, suggestion.Name);
        var page = new Button { Theme = Dialogs.Theme("SecondaryButton"), Content = "Repository ↗" };
        page.Classes.Add("CardSecondary");
        page.Click += (_, _) => Platforms.Current.OpenUrl("https://" + repoLabel);
        var actions = new StackPanel();
        actions.Classes.Add("CardActions");
        actions.Children.Add(add);
        actions.Children.Add(page);

        var content = new StackPanel();
        content.Children.Add(head);
        content.Children.Add(description);
        content.Children.Add(actions);
        var panel = new Panel();
        panel.Children.Add(art);
        panel.Children.Add(content);
        var card = new Border { Child = panel, Opacity = 0.92 };
        card.Classes.Add("LauncherCard");
        return card;
    }

    private static readonly Dictionary<string, Bitmap?> BundledLauncherIcons = new();

    /// <summary>A project's own icon bundled in assets/launchers (VODKA Continued, Tequila, Larp More Better), or null.</summary>
    private static IBrush? BundledIconBrush(string? file)
    {
        if (string.IsNullOrEmpty(file)) return null;
        if (!BundledLauncherIcons.TryGetValue(file, out var bitmap))
        {
            try
            {
                using var stream = Avalonia.Platform.AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/launchers/{file}.png"));
                bitmap = Bitmap.DecodeToWidth(stream, 128, Avalonia.Media.Imaging.BitmapInterpolationMode.HighQuality);
            }
            catch (Exception e) when (e is IOException or InvalidOperationException or ArgumentException) { bitmap = null; }
            BundledLauncherIcons[file] = bitmap;
        }
        return bitmap == null ? null : new ImageBrush(bitmap) { Stretch = Stretch.UniformToFill };
    }

    private void UpdateLaunchersEmptyText()
    {
        if (LaunchView is not { LaunchersEmptyText: { } text, MpEmptyText: { } mpText }) return;
        text.IsVisible = !_config.Launchers.Any(l => !l.Multiplayer) || LauncherSuggestions.Offered(_config.Launchers, false).Count > 0;
        mpText.IsVisible = !_config.Launchers.Any(l => l.Multiplayer);
    }

    private Control CustomLauncherCard(CustomLauncher launcher)
    {
        var picture = new ImageBrush(Pages.RunnersPage.FallbackFor(launcher.Id)) { Stretch = Stretch.UniformToFill };
        var art = new Border();
        art.Classes.Add("CardArt");
        CornerArt(art, picture);

        var icon = new Border { Background = BundledIconBrush(LauncherSuggestions.IconFor(launcher.Repo)) ?? picture };
        icon.Classes.Add("CardIcon");
        var title = new TextBlock { Text = launcher.Name };
        title.Classes.Add("CardTitle");
        var kind = new TextBlock { Text = (launcher.FromRepo ? "From " + launcher.Repo + (RepoLauncherVersion(launcher) is { Length: > 0 } tag ? " · " + tag : "")
                                                              : launcher.Multiplayer ? "Your MP launcher · experimental" : "Your launcher · experimental")
                                          + (CustomLaunchers.IsWindowsProgram(launcher.Path) && !OperatingSystem.IsWindows() ? " · through Proton" : "") };
        kind.Classes.Add("CardKind");
        var names = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        names.Children.Add(title);
        names.Children.Add(kind);
        Grid.SetColumn(names, 1);
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        head.Classes.Add("CardHead");
        head.Children.Add(icon);
        head.Children.Add(names);

        var missing = !File.Exists(launcher.Path);
        var description = new TextBlock
        {
            Text = launcher.FromRepo && _repoLauncherStage.TryGetValue(launcher.Id, out var stage) ? stage
                : launcher.FromRepo && missing ? "Not installed yet. Update installs its newest release."
                : launcher.FromRepo ? "Published by " + string.Join(", ", launcher.Publishers) + ", checked against its SHA-256."
                : (missing ? "Not found: " : "") + Win(launcher.Path)
                  + (string.IsNullOrWhiteSpace(launcher.Arguments) ? "" : "  " + launcher.Arguments)
        };
        description.Classes.Add("CardDescription");
        ToolTip.SetTip(description, Win(launcher.Path));

        // A launcher from a repository that is not installed (yet, or any more) offers Install instead.
        var install = launcher.FromRepo && missing;
        var open = new Button
        {
            Theme = Dialogs.Theme("PatriotBlueButton"),
            IsEnabled = (install || !missing) && _openingCustomLauncher == null && !_repoLauncherStage.ContainsKey(launcher.Id),
            Content = IconLabel("", install ? "Install" : "Open launcher")
        };
        open.Classes.Add("CardPrimary");
        AutomationPropertiesName(open, (install ? "Install " : "Open ") + launcher.Name);
        open.Click += async (_, _) =>
        {
            if (install) await InstallRepoLauncherAsync(launcher);
            else await OpenCustomLauncherAsync(launcher);
        };

        var items = CustomLauncherMenuItems(launcher);
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        foreach (var item in items)
        {
            if (item is not { } entry) { menu.Items.Add(new Separator()); continue; }
            var menuItem = new MenuItem { Header = entry.Name };
            menuItem.Click += (_, _) => entry.Action();
            menu.Items.Add(menuItem);
        }
        var more = new Button { Theme = Dialogs.Theme("SecondaryButton"), Content = "···", Flyout = menu };
        more.Classes.Add("CardSecondary");
        ToolTip.SetTip(more, launcher.FromRepo ? "Update, arguments, rename or remove" : "Arguments, rename or remove");
        AutomationPropertiesName(more, launcher.Name + " options");

        var actions = new StackPanel();
        actions.Classes.Add("CardActions");
        actions.Children.Add(open);
        actions.Children.Add(more);

        var content = new StackPanel();
        content.Children.Add(head);
        content.Children.Add(description);
        var status = new TextBlock { Text = _openingCustomLauncher == launcher.Id ? _customLauncherStatus : "",
            IsVisible = _openingCustomLauncher == launcher.Id, TextWrapping = TextWrapping.Wrap };
        _customLauncherStatusLabels[launcher.Id] = status;
        content.Children.Add(status);
        content.Children.Add(actions);
        var panel = new Panel();
        panel.Children.Add(art);
        panel.Children.Add(content);
        // Right-click anywhere on the card: Open and the same entries as ···.
        var card = new Border
        {
            Child = panel,
            ContextMenu = CardMenu([("Open launcher", () => _ = OpenCustomLauncherAsync(launcher)), .. items])
        };
        card.Classes.Add("LauncherCard");
        return card;
    }

    private static StackPanel IconLabel(string glyph, string text)
    {
        var label = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var fa = new TextBlock { Text = glyph };
        fa.Classes.Add("Fa");
        label.Children.Add(fa);
        label.Children.Add(new TextBlock { Text = text });
        return label;
    }

    private static void AutomationPropertiesName(Control control, string name) =>
        Avalonia.Automation.AutomationProperties.SetName(control, name);

    // ---- Open ----------------------------------------------------------------------------------------------------------

    private async Task OpenCustomLauncherAsync(CustomLauncher launcher)
    {
        // Covers both buttons and context menus; only one prefix/runtime setup may run at a time.
        if (_openingCustomLauncher != null) return;
        _openingCustomLauncher = launcher.Id;
        _customLauncherStatus = "Preparing launcher...";
        RenderCustomLauncherCards();
        void Note(string message) => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            if (_openingCustomLauncher != launcher.Id) return;
            _customLauncherStatus = message;
            if (_customLauncherStatusLabels.TryGetValue(launcher.Id, out var label)) label.Text = message;
        });
        try
        {
            var psi = CustomLaunchers.StartInfo(launcher, OperatingSystem.IsWindows(), LinuxPlatform.FindTool,
                (exe, args, folder) => Platforms.Current.ExeStartInfo(exe, args, folder), out var problem);
            if (psi == null)
            {
                await LocBox.Show(problem, LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
                RenderCustomLauncherCards();
                return;
            }
            if (CustomLaunchers.IsWindowsProgram(launcher.Path))
            {
                if (Platforms.Current is LinuxPlatform linux)
                {
                    if (!await linux.PrepareAsync(CnfLog, CancellationToken.None))
                        throw new InvalidOperationException("Could not prepare the Wine prefix. Check Settings > Linux > Proton.");
                    if (!await CustomLauncherWebView2.PrepareWineAsync(psi, linux.Prefix,
                        () => WebView2IntoPrefixAsync(linux.Prefix, LaunchersCaption, null, Note), linux.ToRunnerPath)) return;
                    await HomesteadWine7Async(psi.WorkingDirectory);
                }
                else if (OperatingSystem.IsWindows())
                    await CustomLauncherWebView2.EnsureWindowsAsync(SharedHttp, Note);
            }
            using var _ = Process.Start(psi);
            CnfLog($"{launcher.Name} started: {launcher.Path}");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException
            or UnauthorizedAccessException or System.Net.Http.HttpRequestException or OperationCanceledException
            or System.Security.SecurityException)
        {
            await LocBox.Show($"Could not start {launcher.Name}: {ex.Message}", LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _openingCustomLauncher = null;
            _customLauncherStatus = "";
            RenderCustomLauncherCards();
        }
    }

    // ---- Add, arguments, rename, remove --------------------------------------------------------------------------------

    /// <summary>The ··· entries of a launcher's card: repository ones first for a launcher installed from its releases.</summary>
    private (string Name, Action Action)?[] CustomLauncherMenuItems(CustomLauncher launcher)
    {
        var common = new (string Name, Action Action)?[]
        {
            ("Arguments", () => _ = EditCustomLauncherArgumentsAsync(launcher)),
            ("Rename", () => _ = RenameCustomLauncherAsync(launcher)),
            null,
            ("Remove from Launchers", () => _ = RemoveCustomLauncherAsync(launcher)),
        };
        // Linux: a Windows launcher whose steps are PowerShell scripts (some multiplayer launchers) needs it in the prefix.
        if (!OperatingSystem.IsWindows() && CustomLaunchers.IsWindowsProgram(launcher.Path))
            common = [("Set up PowerShell in Wine", () => _ = SetUpWinePowerShellAsync(launcher)), .. common];
        if (!launcher.FromRepo) return common;
        return [("Update", () => _ = InstallRepoLauncherAsync(launcher)),
                ("Open folder", () => OpenFolder(RepoLauncherFolder(launcher))),
                ("Releases page", () => Platforms.Current.OpenUrl(RepoLauncherRelease.Profile(launcher).GitUrl + "/releases")),
                null, .. common];
    }

    private async Task SetUpWinePowerShellAsync(CustomLauncher launcher)
    {
        if (Platforms.Current is not LinuxPlatform linux) return;
        if (!await linux.PrepareAsync(CnfLog, CancellationToken.None))
        {
            await LocBox.Show("Could not prepare the Wine prefix. Check Settings > Linux > Proton.", launcher.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (WinePowerShell.Ready(linux.Prefix))
        {
            await LocBox.Show("PowerShell is already set up in the Wine prefix.", launcher.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (await WinePowerShellAsync(linux.Prefix, launcher.Name, note => { if (note.Length > 0) CnfLog(note); }))
            await LocBox.Show("PowerShell is ready in the Wine prefix.", launcher.Name, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>Add launcher: from a GitHub repository's releases (checked, MainWindow.RepoLaunchers.cs) or a program on this PC.</summary>
    internal async void AddCustomLauncher_Click(bool multiplayer = false)
    {
        var choice = await AskLauncherSourceAsync(multiplayer);
        if (choice == true) { await AddRepoLauncherAsync(multiplayer); return; }
        if (choice == null) return;
        var path = await Dialogs.PickFileAsync(this, "Select the launcher", "Programs and scripts",
            OperatingSystem.IsWindows() ? ["*.exe", "*.bat", "*.cmd"] : ["*.exe", "*.EXE", "*.AppImage", "*.appimage", "*.sh", "*.py", "*.bat"]);
        if (path == null || !File.Exists(path)) return;

        if (CustomLaunchers.NeedsExecuteBit(path))
        {
            var allow = await LocBox.Show(
                $"{Path.GetFileName(path)} may not be run as a program yet (an AppImage often comes like that). Allow it to run?\n\n{path}",
                LaunchersCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (allow != MessageBoxResult.OK) return;
            if (!CustomLaunchers.AllowExecute(path))
            {
                await LocBox.Show($"Could not allow {Path.GetFileName(path)} to run. Run chmod +x on it, then add it again.",
                    LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        var name = (await AskText(multiplayer ? "Add MP launcher" : "Add launcher", "Name on its card:", Path.GetFileNameWithoutExtension(path)))?.Trim();
        if (string.IsNullOrEmpty(name)) return;
        _config.Launchers ??= new();
        _config.Launchers.Add(new CustomLauncher { Id = CustomLauncher.NewId(), Name = name, Path = path, Multiplayer = multiplayer });
        _configService.Save(_config);
        RenderCustomLauncherCards();
    }

    private async Task EditCustomLauncherArgumentsAsync(CustomLauncher launcher)
    {
        var args = await AskText("Arguments", $"What {launcher.Name} starts with (empty for none):", launcher.Arguments ?? "");
        if (args == null) return;
        launcher.Arguments = args.Trim();
        _configService.Save(_config);
        RenderCustomLauncherCards();
    }

    private async Task RenameCustomLauncherAsync(CustomLauncher launcher)
    {
        var name = (await AskText("Rename launcher", "Name on its card:", launcher.Name))?.Trim();
        if (string.IsNullOrEmpty(name) || name == launcher.Name) return;
        launcher.Name = name;
        _configService.Save(_config);
        RenderCustomLauncherCards();
    }

    /// <summary>Takes the card off Launchers. A program the player picked stays where it is; one installed from its
    /// repository is uninstalled with it (its own release folder).</summary>
    private async Task RemoveCustomLauncherAsync(CustomLauncher launcher)
    {
        var answer = await LocBox.Show(launcher.FromRepo
                ? $"Remove {launcher.Name} from Launchers? Its folder is deleted, with everything {launcher.Name} keeps in it:\n\n{RepoLauncherFolder(launcher)}\n\nThe game's own files are not touched."
                : $"Remove {launcher.Name} from Launchers? Only the card goes: the program stays where it is.",
            LaunchersCaption, MessageBoxButton.OKCancel, launcher.FromRepo ? MessageBoxImage.Warning : MessageBoxImage.Question);
        if (answer != MessageBoxResult.OK) return;
        if (launcher.FromRepo && Directory.Exists(RepoLauncherFolder(launcher)))
        {
            try { RunnerService.RemoveRunnerFolder(RepoLauncherFolder(launcher)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                await LocBox.Show($"{launcher.Name} could not be uninstalled: {ex.Message}", LaunchersCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }
        _config.Launchers.Remove(launcher);
        _configService.Save(_config);
        RenderCustomLauncherCards();
    }
}
