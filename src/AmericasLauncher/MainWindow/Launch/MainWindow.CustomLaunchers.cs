// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia;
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
/// Play > Launchers: the launchers the player added (AppConfig.Launchers), each a card after PengVIn's and Tequila's with Open
/// launcher and a ··· menu (Arguments, Rename, Remove). How each one starts: Services/CustomLaunchers.cs.
/// Experimental: added after VODKA's own launcher could no longer be offered, so players can add such a launcher themselves.
/// </summary>
public partial class MainWindow
{
    private const string LaunchersCaption = "Launchers";

    /// <summary>The cards of the player's launchers in LauncherTiles, so they can be built again without touching PengVIn's.</summary>
    private readonly List<Control> _customLauncherCards = new();
    private readonly Dictionary<string, TextBlock> _customLauncherStatusLabels = new();
    private string? _openingCustomLauncher;
    private string _customLauncherStatus = "";

    internal void RenderCustomLauncherCards()
    {
        if (LaunchView?.LauncherTiles is not { } tiles) return;
        _config.Launchers ??= new();
        foreach (var card in _customLauncherCards) tiles.Children.Remove(card);
        _customLauncherCards.Clear();
        _customLauncherStatusLabels.Clear();
        // Tequila's card first, after PengVIn's (MainWindow.TequilaLauncher.cs): one of the launcher's own.
        var tequila = TequilaLauncherCard();
        _customLauncherCards.Add(tequila);
        tiles.Children.Add(tequila);
        foreach (var launcher in _config.Launchers)
        {
            var card = CustomLauncherCard(launcher);
            _customLauncherCards.Add(card);
            tiles.Children.Add(card);
        }
        UpdateLaunchersEmptyText();
    }

    private void UpdateLaunchersEmptyText()
    {
        if (LaunchView?.LaunchersEmptyText is not { } text) return;
        // Tequila's card is always there, so this only shows a hint about Add launcher when nothing of the player's is.
        text.IsVisible = false;
    }

    private Control CustomLauncherCard(CustomLauncher launcher)
    {
        var picture = new ImageBrush(Pages.RunnersPage.FallbackFor(launcher.Id)) { Stretch = Stretch.UniformToFill };
        var art = new Border();
        art.Classes.Add("CardArt");
        CornerArt(art, picture);

        var icon = new Border { Background = picture };
        icon.Classes.Add("CardIcon");
        var title = new TextBlock { Text = launcher.Name };
        title.Classes.Add("CardTitle");
        var kind = new TextBlock { Text = CustomLaunchers.IsWindowsProgram(launcher.Path) && !OperatingSystem.IsWindows()
            ? "Your launcher · experimental · through Proton" : "Your launcher · experimental" };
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
            Text = (missing ? "Not found: " : "") + Win(launcher.Path)
                   + (string.IsNullOrWhiteSpace(launcher.Arguments) ? "" : "  " + launcher.Arguments)
        };
        description.Classes.Add("CardDescription");
        ToolTip.SetTip(description, Win(launcher.Path));

        var open = new Button
        {
            Theme = Dialogs.Theme("PatriotBlueButton"), IsEnabled = !missing && _openingCustomLauncher == null,
            Content = IconLabel("", "Open launcher")
        };
        open.Classes.Add("CardPrimary");
        AutomationPropertiesName(open, "Open " + launcher.Name);
        open.Click += async (_, _) => await OpenCustomLauncherAsync(launcher);

        var arguments = new MenuItem { Header = "Arguments" };
        arguments.Click += async (_, _) => await EditCustomLauncherArgumentsAsync(launcher);
        var rename = new MenuItem { Header = "Rename" };
        rename.Click += async (_, _) => await RenameCustomLauncherAsync(launcher);
        var remove = new MenuItem { Header = "Remove from Launchers" };
        remove.Click += async (_, _) => await RemoveCustomLauncherAsync(launcher);
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        foreach (var item in new[] { arguments, rename, remove }) menu.Items.Add(item);
        var more = new Button { Theme = Dialogs.Theme("SecondaryButton"), Content = "···", Flyout = menu };
        more.Classes.Add("CardSecondary");
        ToolTip.SetTip(more, "Arguments, rename or remove");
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
        // Right-click anywhere on the card: Open, Arguments, Rename, Remove.
        var card = new Border
        {
            Child = panel,
            ContextMenu = CardMenu(
                ("Open launcher", () => _ = OpenCustomLauncherAsync(launcher)),
                ("Arguments", () => _ = EditCustomLauncherArgumentsAsync(launcher)),
                ("Rename", () => _ = RenameCustomLauncherAsync(launcher)),
                null,
                ("Remove from Launchers", () => _ = RemoveCustomLauncherAsync(launcher)))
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
                    await CustomLauncherWebView2.EnsureWindowsAsync(NvidiaHttp, Note);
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

    internal async void AddCustomLauncher_Click()
    {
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

        var name = (await AskText("Add launcher", "Name on its card:", Path.GetFileNameWithoutExtension(path)))?.Trim();
        if (string.IsNullOrEmpty(name)) return;
        _config.Launchers ??= new();
        _config.Launchers.Add(new CustomLauncher { Id = CustomLauncher.NewId(), Name = name, Path = path });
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

    /// <summary>Takes the card off Launchers. The program itself stays where it is.</summary>
    private async Task RemoveCustomLauncherAsync(CustomLauncher launcher)
    {
        var answer = await LocBox.Show($"Remove {launcher.Name} from Launchers? Only the card goes: the program stays where it is.",
            LaunchersCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
        if (answer != MessageBoxResult.OK) return;
        _config.Launchers.Remove(launcher);
        _configService.Save(_config);
        RenderCustomLauncherCards();
    }
}
