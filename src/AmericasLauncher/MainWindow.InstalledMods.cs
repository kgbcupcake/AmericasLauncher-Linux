// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using AmericasLauncher.Controls;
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
        string Version, PortwatchRunner Runner, IReadOnlyList<string> Files, PortwatchInstall? Install);

    private PortwatchCatalog? _installedModsCatalog;
    private bool _installedModsLoading, _installedModsInitializingPicker;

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
        if ((InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner is not { } runner)
        {
            InstalledModsStatus.Text = "Choose a runner to see its installed mods.";
            return;
        }

        var entries = new List<InstalledModEntry>();
        var installs = PortwatchInstalls.Load().Where(i => i.Build == runner.Build).ToList();
        var installedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var install in installs)
        {
            var mod = _installedModsCatalog?.Mods.FirstOrDefault(m => m.Id.Equals(install.ModId, StringComparison.OrdinalIgnoreCase));
            entries.Add(new(mod, install.ModId, install.ModName,
                mod?.Description ?? "Installed from a local file or source build.", install.Version, runner,
                install.Files.Select(f => f.Path).ToList(), install));
            installedKeys.Add(install.ModId);
        }

        if (_installedModsCatalog is { } catalog)
        {
            var skip = new HashSet<string>(installs.SelectMany(i => i.Files.SelectMany(f => new[]
            {
                f.Path, PortwatchModSwitches.DisabledPath(f.Path)
            })), StringComparer.OrdinalIgnoreCase);
            foreach (var found in PortwatchDetect.Find(catalog.Mods, [runner], skip, includeBuiltIns: true)
                         .Where(f => f.Build == runner.Build && installedKeys.Add(f.ModId)))
            {
                var mod = catalog.Mods.FirstOrDefault(m => m.Id.Equals(found.ModId, StringComparison.OrdinalIgnoreCase));
                if (mod == null) continue;
                entries.Add(new(mod, found.ModId, mod.Name, mod.Description, "Detected in runner folder", runner, found.Files, null));
            }
        }

        foreach (var entry in entries.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
            InstalledModsCards.Children.Add(BuildInstalledModCard(entry));

        if (entries.Count == 0)
            InstalledModsStatus.Text = _installedModsCatalog == null
                ? $"No launcher-recorded mods found for {runner.Name}. Portwatch could not be reached to scan other installed mods."
                : $"No installed mods found for {runner.Name}. Add mods from Mods or Library → Mods → Folders.";
        else
            InstalledModsStatus.Text = $"{entries.Count} installed mod{(entries.Count == 1 ? "" : "s")} for {runner.Name} · changes apply while the game is closed.";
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
        var category = entry.Mod == null ? "LOCAL MOD" : PortwatchCatalog.Categories.GetValueOrDefault(entry.Mod.Category, "Other").ToUpperInvariant();
        hero.Children.Add(new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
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
        var meta = entry.Mod == null ? entry.Runner.Name : $"{entry.Mod.Author}  ·  {entry.Version}";
        body.Children.Add(new TextBlock { Text = meta, Classes = { "InstalledMeta" } });
        var description = new TextBlock
        {
            Text = entry.Description.Length > 0 ? entry.Description : "No description provided.",
            Classes = { "InstalledDescription" }, MaxLines = 2, MinHeight = 31, Margin = new Avalonia.Thickness(0, 4, 0, 7)
        };
        ToolTip.SetTip(description, entry.Description);
        body.Children.Add(description);

        bool enabled = PortwatchModSwitches.IsEnabled(entry.Files);
        var state = new TextBlock { Text = enabled ? "Enabled" : "Disabled", Classes = { "InstalledState" } };
        var toggle = new ToggleButton
        {
            Theme = Dialogs.Theme("SwitchToggleStyle"), Content = enabled ? "ON" : "OFF", IsChecked = enabled,
            MinWidth = 68, Padding = new Avalonia.Thickness(11, 5), Tag = entry
        };
        toggle.Click += InstalledModToggle_Click;
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        footer.Children.Add(state);
        Grid.SetColumn(toggle, 1);
        footer.Children.Add(toggle);
        body.Children.Add(footer);

        var cardBody = new StackPanel();
        cardBody.Children.Add(new Border { Child = hero, CornerRadius = new Avalonia.CornerRadius(9, 9, 0, 0), ClipToBounds = true });
        cardBody.Children.Add(body);
        var card = new Border { Classes = { "InstalledCard" }, Child = cardBody, ClipToBounds = true };
        ToolTip.SetTip(toggle, "Switch this mod on or off. The game must be closed.");
        return card;
    }

    private async void InstalledModToggle_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not ToggleButton toggle || toggle.Tag is not InstalledModEntry entry) return;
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
}
