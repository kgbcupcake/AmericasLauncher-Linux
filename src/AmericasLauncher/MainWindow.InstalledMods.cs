// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Library > Mods > Installed: cards for recognized installed mods in one selected runner.</summary>
public partial class MainWindow
{
    private sealed record InstalledRunnerChoice(PortwatchRunner Runner)
    {
        public override string ToString() => Runner.Name;
    }

    private sealed record InstalledModEntry(PortwatchMod? Mod, string ModId, string Name, string Description,
        string Version, PortwatchRunner Runner, IReadOnlyList<string> Files, PortwatchInstall? Install,
        string? ExternalFolder = null);

    private PortwatchCatalog? _installedModsCatalog;
    private bool _installedModsLoading, _installedModsInitializingPicker, _installedModsRemoving;

    internal async void RefreshInstalledMods_Click(object? sender, RoutedEventArgs e) =>
        await RefreshInstalledModsPageAsync(forceCatalog: true);

    internal void InstalledModsRunnerChanged()
    {
        if (!_installedModsInitializingPicker) RefreshInstalledModsCards();
    }

    private async Task RefreshInstalledModsPageAsync(bool forceCatalog = false)
    {
        if (_installedModsLoading || InstalledModsRunnerBox == null) return;
        OnInstalledModsPageShown();
        _installedModsLoading = true;
        try
        {
            var runners = PortwatchRunners();
            var currentBuild = (InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner.Build;
            _installedModsInitializingPicker = true;
            InstalledModsRunnerBox.ItemsSource = runners.Select(r => new InstalledRunnerChoice(r)).ToList();
            InstalledModsRunnerBox.SelectedItem = InstalledModsRunnerBox.Items
                .OfType<InstalledRunnerChoice>().FirstOrDefault(c => c.Runner.Build == currentBuild)
                ?? InstalledModsRunnerBox.Items.OfType<InstalledRunnerChoice>().FirstOrDefault();
            _installedModsInitializingPicker = false;

            if (runners.Count == 0)
            {
                InstalledModsCards.Children.Clear();
                InstalledModsStatus.Text = "No compatible runner folders are available yet. Install a runner first.";
                return;
            }
            if (forceCatalog || _installedModsCatalog == null)
            {
                InstalledModsStatus.Text = "Reading the Portwatch catalog…";
                try { _installedModsCatalog = await new PortwatchClient().FetchAsync(CancellationToken.None); }
                catch (Exception ex) when (ex is IOException or HttpRequestException or InvalidDataException)
                {
                    _installedModsCatalog = null;
                    Log($"[Installed Mods] Portwatch catalog unavailable: {ex.Message}");
                }
            }
            RefreshInstalledModsCards();
        }
        finally
        {
            _installedModsInitializingPicker = false;
            _installedModsLoading = false;
        }
    }

    private void RefreshInstalledModsCards()
    {
        if (InstalledModsCards == null || InstalledModsStatus == null) return;
        InstalledModsCards.Children.Clear();
        InstalledVodkaLauncherButton.IsVisible = (InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner.Build == "vodka";
        if ((InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner is not { } runner)
        {
            InstalledModsStatus.Text = "Choose a runner to see its installed mods.";
            return;
        }

        var entries = new List<InstalledModEntry>();
        var installs = PortwatchInstalls.Load().Where(i => i.Build == runner.Build).ToList();
        var installedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var claimed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var install in installs)
        {
            var mod = _installedModsCatalog?.Mods.FirstOrDefault(m => m.Id.Equals(install.ModId, StringComparison.OrdinalIgnoreCase));
            entries.Add(new(mod, install.ModId, install.ModName,
                mod?.Description ?? "Installed from a local file or source build.", install.Version, runner,
                install.Files.Select(f => f.Path).ToList(), install));
            installedKeys.Add(install.ModId);
            foreach (var file in install.Files) claimed.Add(file.Path);
        }

        if (_installedModsCatalog is { } catalog)
        {
            foreach (var found in PortwatchDetect.Find(catalog.Mods, [runner], claimed, includeBuiltIns: true)
                         .Where(f => f.Build == runner.Build))
            {
                foreach (var file in found.Files) claimed.Add(file);
                if (!installedKeys.Add(found.ModId)) continue;
                var mod = catalog.Mods.FirstOrDefault(m => m.Id.Equals(found.ModId, StringComparison.OrdinalIgnoreCase));
                if (mod == null) continue;
                entries.Add(new(mod, found.ModId, mod.Name, mod.Description, "Detected in runner folder", runner, found.Files, null));
            }
        }

        foreach (var found in PortwatchDetect.FindUnlisted(runner, claimed))
            entries.Add(new(null, "local:" + found.Name, found.Name, "Manually installed mod file in this runner's load folder.",
                "Manual install", runner, found.Files, null));

        // Some Windows installers use VODKA's own AppData folder, while this launcher keeps its VODKA runner
        // in CNF-Vodka. Show those files without claiming that this runner loads them or allowing an unsafe switch.
        if (runner.Build == "vodka")
        {
            var externalFolder = Path.Combine(Platforms.Current.RunnerLocalAppData, "VODKA", "mods");
            if (!string.Equals(Path.GetFullPath(externalFolder), runner.Mods == null ? null : Path.GetFullPath(runner.Mods),
                    OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                foreach (var found in PortwatchDetect.FindUnlistedInModsFolder(externalFolder, claimed))
                    entries.Add(new(null, "external:" + found.Name, found.Name,
                        "Found in the VODKA installer folder. This is outside the selected runner's mod folder; loading is unconfirmed.",
                        "Other folder", runner, found.Files, null, externalFolder));
        }

        foreach (var entry in entries.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
            InstalledModsCards.Children.Add(BuildInstalledModCard(entry));

        var folderNote = runner.Mods is { } modsFolder ? $" Runner mod folder: {Win(modsFolder)}." : "";
        var externalCount = entries.Count(e => e.ExternalFolder != null);
        var externalNote = externalCount > 0 ? $" {externalCount} found in a separate installer folder; loading is unconfirmed." : "";
        if (entries.Count == 0)
            InstalledModsStatus.Text = _installedModsCatalog == null
                ? $"No mod files found for {runner.Name}. Portwatch could not be reached to identify catalog mods.{folderNote}"
                : $"No installed mods found for {runner.Name}. Add mods from Mods or Library → Mods → Folders.{folderNote}";
        else
            InstalledModsStatus.Text = $"{entries.Count - externalCount} installed mod{(entries.Count - externalCount == 1 ? "" : "s")} for {runner.Name}.{externalNote} Changes apply while the game is closed.{folderNote}";
    }

    private Border BuildInstalledModCard(InstalledModEntry entry)
    {
        var hero = new Grid { Height = 100 };
        if (entry.Mod is { } mod && (mod.ImageUrl.Length > 0 || mod.AvatarUrl.Length > 0))
        {
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Children.Add(image);
            _ = LoadPortwatchImageAsync(image, mod.ImageUrl, mod.AvatarUrl);
        }
        else hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#46203F"));
        hero.Children.Add(new Border { Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#990D0814")) });
        var category = entry.ExternalFolder != null ? "OTHER FOLDER" : entry.Mod == null ? "LOCAL MOD" : PortwatchCatalog.Categories.GetValueOrDefault(entry.Mod.Category, "Other").ToUpperInvariant();
        var homesteadIcon = entry.Name.Equals("Homestead", StringComparison.OrdinalIgnoreCase);
        if (homesteadIcon)
        {
            var icon = new Image
            {
                Height = 55, Width = 170, Stretch = Avalonia.Media.Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top
            };
            hero.Children.Add(icon);
            _ = LoadPortwatchImageAsync(icon, HomesteadPackage.IconUrl);
        }
        hero.Children.Add(new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = homesteadIcon ? VerticalAlignment.Bottom : VerticalAlignment.Center,
            Children =
            {
                new TextBlock { Text = category, FontSize = 9.5, FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = Avalonia.Media.Brushes.LightPink, HorizontalAlignment = HorizontalAlignment.Center },
                new TextBlock { Text = entry.Name.ToUpperInvariant(), FontSize = 18, FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = Avalonia.Media.Brushes.White, TextAlignment = Avalonia.Media.TextAlignment.Center,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxLines = 2, Margin = new Avalonia.Thickness(10, 3, 10, 0) }
            }
        });

        var body = new StackPanel { Margin = new Avalonia.Thickness(10, 8, 10, 10) };
        var meta = entry.Mod == null ? $"{entry.Runner.Name}  ·  {entry.Version}" : $"{entry.Mod.Author}  ·  {entry.Version}";
        body.Children.Add(new TextBlock { Text = meta, Classes = { "InstalledMeta" } });
        var description = new TextBlock
        {
            Text = entry.Description.Length > 0 ? entry.Description : "No description provided.",
            Classes = { "InstalledDescription" }, MaxLines = 2, MinHeight = 31, Margin = new Avalonia.Thickness(0, 4, 0, 7)
        };
        ToolTip.SetTip(description, entry.Mod == null && entry.Install == null
            ? string.Join(Environment.NewLine, entry.Files.Select(Win)) : entry.Description);
        body.Children.Add(description);

        bool enabled = PortwatchModSwitches.IsEnabled(entry.Files);
        var state = new TextBlock { Text = entry.ExternalFolder != null ? "Outside runner folder" : enabled ? "Enabled" : "Disabled", Classes = { "InstalledState" } };
        var toggle = new ToggleButton
        {
            Theme = Dialogs.Theme("SwitchToggleStyle"), Content = enabled ? "ON" : "OFF", IsChecked = enabled,
            MinWidth = 68, Padding = new Avalonia.Thickness(11, 5), Tag = entry
        };
        toggle.Click += InstalledModToggle_Click;
        bool homestead = entry.ExternalFolder == null && entry.Name.Equals("Homestead", StringComparison.OrdinalIgnoreCase);
        bool viceLiving = entry.ExternalFolder == null && entry.Mod?.Name.Equals("Vice Living", StringComparison.OrdinalIgnoreCase) == true;
        var remove = new Button
        {
            Theme = Dialogs.Theme("SecondaryButton"), Content = homestead ? "Open setup" : "Remove", FontSize = 11,
            MinWidth = homestead ? 86 : 66, Height = 32, Padding = new Avalonia.Thickness(6, 0),
            Margin = new Avalonia.Thickness(6, 0, 0, 0), Tag = entry
        };
        ToolTip.SetTip(remove, homestead ? "Open Homestead's setup to install, update or remove it." : $"Remove {entry.Name}");
        remove.Click += homestead ? InstalledHomesteadSetup_Click : InstalledModRemove_Click;
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto") };
        footer.Children.Add(state);
        if (viceLiving)
        {
            var update = new Button
            {
                Theme = Dialogs.Theme("SecondaryButton"), Content = "Install / update", FontSize = 11,
                Height = 32, Padding = new Avalonia.Thickness(6, 0), Tag = entry
            };
            ToolTip.SetTip(update, "Open Vice Living in Mods and choose the release file for this runner.");
            update.Click += InstalledViceLiving_Click;
            Grid.SetColumn(update, 1);
            footer.Children.Add(update);
        }
        if (entry.ExternalFolder == null && !homestead)
        {
            Grid.SetColumn(toggle, 2);
            footer.Children.Add(toggle);
        }
        Grid.SetColumn(remove, 3);
        footer.Children.Add(remove);
        body.Children.Add(footer);

        var cardBody = new StackPanel();
        cardBody.Children.Add(new Border { Child = hero, CornerRadius = new Avalonia.CornerRadius(9, 9, 0, 0), ClipToBounds = true });
        cardBody.Children.Add(body);
        var card = new Border { Classes = { "InstalledCard" }, Child = cardBody, ClipToBounds = true };
        ToolTip.SetTip(toggle, "Switch this mod on or off. The game must be closed.");
        return card;
    }

    internal async void InstalledVodkaLauncher_Click(object? sender, RoutedEventArgs e)
    {
        if ((InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner.Build == "vodka")
            await OpenVodkaLauncherAsync();
    }

    private async void InstalledHomesteadSetup_Click(object? sender, RoutedEventArgs e)
    {
        await HomesteadInstallAsync();
        RefreshInstalledModsCards();
    }

    private void InstalledViceLiving_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: InstalledModEntry { Mod: { } mod } entry }) return;
        ModsNavButton.IsChecked = true;
        _portwatchBrowser?.ShowMod(mod.Id, entry.Runner.Build);
    }

    private async void InstalledModToggle_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not ToggleButton toggle || toggle.Tag is not InstalledModEntry entry) return;
        if (_installedModsRemoving)
        {
            toggle.IsChecked = toggle.IsChecked != true;
            return;
        }
        bool enabled = toggle.IsChecked == true;
        toggle.IsEnabled = false;
        if (CheckPortwatchRunner(entry.Runner.Build) is not { } runner)
        {
            toggle.IsChecked = !enabled;
            toggle.IsEnabled = true;
            InstalledModsStatus.Text = $"Close {entry.Runner.Name} and wait for launcher operations to finish before switching a mod.";
            return;
        }
        try
        {
            await Task.Run(() =>
            {
                if (entry.Install != null) PortwatchInstalls.SetEnabled(entry.Install, runner, enabled);
                else PortwatchModSwitches.SetEnabled(entry.Files, runner, enabled);
            });
            RefreshInstalledModsCards();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            toggle.IsChecked = !enabled;
            toggle.IsEnabled = true;
            InstalledModsStatus.Text = $"Could not switch {entry.Name}: {ex.Message}";
            Log($"[Installed Mods] Toggle failed for {entry.Name} in {entry.Runner.Name}: {ex}");
        }
    }

    private async void InstalledModRemove_Click(object? sender, RoutedEventArgs e)
    {
        if (_installedModsRemoving || sender is not Button { Tag: InstalledModEntry entry } button) return;
        _installedModsRemoving = true;
        button.IsEnabled = false;
        try
        {
            var files = entry.Install?.Files.Select(f => f.Path).ToList() ?? entry.Files.ToList();
            var note = entry.Install == null
                ? "Only these detected mod files will be removed. Companion data and settings folders will remain."
                : "Files changed since installation will be kept.";
            var question = $"Remove {entry.Name} from {entry.Runner.Name}?\n\n{note}\n\n"
                + string.Join("\n", files.Select(Win));
            if (await LocBox.Show(question, "Remove mod", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            if (CheckPortwatchRunner(entry.Runner.Build) == null)
            {
                InstalledModsStatus.Text = $"Close {entry.Runner.Name} and wait for launcher operations to finish before removing a mod.";
                return;
            }

            var kept = await Task.Run(() => entry.Install != null
                ? PortwatchInstalls.Remove(entry.Install)
                : PortwatchDetect.Remove(new PortwatchFound(entry.ModId, entry.Runner.Build, entry.Runner.Name, files)));
            RefreshInstalledModsCards();
            _portwatchBrowser?.RefreshInstalled();
            InstalledModsStatus.Text = kept.Count == 0
                ? $"Removed {entry.Name}." + (entry.Install == null ? " Companion data and settings folders were left in place." : "")
                : $"Some {entry.Name} files were kept because they changed or could not be removed: "
                  + string.Join(", ", kept.Select(Win));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            InstalledModsStatus.Text = $"Could not remove {entry.Name}: {ex.Message}";
            Log($"[Installed Mods] Remove failed for {entry.Name} in {entry.Runner.Name}: {ex}");
        }
        finally
        {
            button.IsEnabled = true;
            _installedModsRemoving = false;
        }
    }
}
