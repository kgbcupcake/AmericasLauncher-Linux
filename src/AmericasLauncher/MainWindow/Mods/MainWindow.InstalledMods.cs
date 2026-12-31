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
    // The saved GTA6 Mods listing, read once: only used to find art for hand-installed mods by name.
    private IReadOnlyList<Gta6ModsItem>? _installedModsGta6Listing;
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
                _installedRows = [];
                RenderInstalledRows();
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
            if (forceCatalog || _installedModsGta6Listing == null)
                _installedModsGta6Listing = await Task.Run(() => (IReadOnlyList<Gta6ModsItem>?)Gta6ModsCatalog.LoadCache()?.Mods ?? []);
            RefreshInstalledModsCards();
        }
        finally
        {
            _installedModsInitializingPicker = false;
            _installedModsLoading = false;
        }
    }


    /// <summary>A newer release for one installed mod: the versions shown in the banner and the action that installs it.</summary>
    private sealed record InstalledUpdate(string From, string To, string Tip, bool Portwatch, Func<Task> Run);

    /// <summary>One row of the page: a mod (or VISE itself), whether it is switched on, and its update, if any.</summary>
    private sealed record InstalledRow(InstalledModEntry? Entry, Version? ViseVersion, PortwatchRunner Runner, string Name,
        bool Enabled, bool External, bool Catalog, InstalledUpdate? Update);

    private List<InstalledRow> _installedRows = [];

    private static readonly Avalonia.Media.IBrush InstalledRowHover = Avalonia.Media.SolidColorBrush.Parse("#132230"),
        InstalledDivider = Avalonia.Media.SolidColorBrush.Parse("#1E3340");

    internal void InstalledModsFilterChanged() => RenderInstalledRows();

    private void RefreshInstalledModsCards()
    {
        if (InstalledModsView?.EnabledModsList == null || InstalledModsStatus == null) return;
        _installedRows = [];
        if ((InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner is not { } runner)
        {
            RenderInstalledRows();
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
                mod?.Description ?? (install.ModId.StartsWith("gta6-mods:", StringComparison.Ordinal) ? "Installed from GTA6 Mods."
                    : IsPortwatchInstall(install.ModId) ? "Installed from PortWatch. Its description and picture show when portwatch-vi.xyz can be reached."
                    : "Installed from a local file or source build."), install.Version, runner,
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
        {
            entries.Add(new(null, "local:" + found.Name, found.Name, "Manually installed mod file in this runner's load folder.",
                "Manual install", runner, found.Files, null));
            foreach (var file in found.Files) claimed.Add(file);
        }

        // Mods that are only a folder (game data VISE loads, or a VISE package), matched to the catalog by name when it lists them.
        foreach (var (found, package) in PortwatchDetect.FindFolders(runner, claimed, entries.Select(e => e.Name).Concat(entries.Select(e => e.ModId))))
        {
            var mod = _installedModsCatalog?.Mods.FirstOrDefault(m => m.BuiltIn == null && (PortwatchDetect.Key(m.Name) == PortwatchDetect.Key(found.Name)
                || PortwatchDetect.Key(m.Repo.Split('/').Last()) == PortwatchDetect.Key(found.Name)));
            if (mod != null && !installedKeys.Add(mod.Id)) continue;
            entries.Add(mod != null
                ? new(mod, mod.Id, mod.Name, mod.Description, "Detected in runner folder", runner, found.Files, null)
                : new(null, "local:" + found.Name, found.Name,
                    package ? "VISE package in this runner's packages folder." : "Folder in this runner's mods folder (game data that VISE loads).",
                    "Manual install", runner, found.Files, null));
        }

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

        var viseVersion = ViseBundle.InstalledVersion(Path.GetDirectoryName(runner.Exe)!);
        var rows = new List<InstalledRow>();
        if (viseVersion != null)
            rows.Add(new(null, viseVersion, runner, "VISE", true, false, true, null));
        foreach (var entry in entries)
            rows.Add(new(entry, null, runner, entry.Name, entry.ExternalFolder == null && PortwatchModSwitches.IsEnabled(entry.Files),
                entry.ExternalFolder != null, entry.Mod != null || entry.Install != null && IsPortwatchInstall(entry.ModId),
                InstalledUpdateFor(entry)));
        _installedRows = rows.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
        RenderInstalledRows();

        var folderNote = runner.Mods is { } modsFolder ? $" Runner mod folder: {Win(modsFolder)}." : "";
        var externalCount = entries.Count(e => e.ExternalFolder != null);
        var installedCount = entries.Count - externalCount + (viseVersion == null ? 0 : 1);
        var externalNote = externalCount > 0 ? $" {externalCount} found in a separate installer folder; loading is unconfirmed." : "";
        if (entries.Count == 0 && viseVersion == null)
            InstalledModsStatus.Text = _installedModsCatalog == null
                ? $"No mod files found for {runner.Name}. Portwatch could not be reached to identify catalog mods.{folderNote}"
                : $"No installed mods found for {runner.Name}. Add mods from Mods or Library → Mods → Folders.{folderNote}";
        else
            InstalledModsStatus.Text = $"{installedCount} installed mod{(installedCount == 1 ? "" : "s")} for {runner.Name}.{externalNote} Changes apply while the game is closed.{folderNote}";
    }

    /// <summary>Fills the counters, the update banner and the two columns from the rows read last.</summary>
    private void RenderInstalledRows()
    {
        var view = InstalledModsView;
        if (view?.EnabledModsList == null) return;
        var runnerName = (InstalledModsRunnerBox.SelectedItem as InstalledRunnerChoice)?.Runner.Name ?? "this runner";
        var rows = _installedRows;
        var enabled = rows.Where(r => r.Enabled).ToList();
        var disabled = rows.Where(r => !r.Enabled).ToList();
        var updates = rows.Where(r => r.Update != null).ToList();

        view.InstalledCountText.Text = rows.Count(r => !r.External).ToString();
        view.InstalledCountNote.Text = "Total mods in " + runnerName;
        view.EnabledCountText.Text = enabled.Count.ToString();
        view.UpdateCountText.Text = updates.Count.ToString();
        view.UpdateCountTitle.Text = updates.Count == 1 ? "Update available" : "Updates available";
        view.UpdateCountTile.Classes.Set("HasUpdates", updates.Count > 0);
        view.EnabledHeading.Text = $"Enabled ({enabled.Count})";
        view.DisabledHeading.Text = $"Disabled ({disabled.Count})";

        FillInstalledList(view.EnabledModsList, view.EnabledEmptyText, enabled, view.EnabledFilterBox.SelectedIndex, "No enabled mods.");
        FillInstalledList(view.DisabledModsList, view.DisabledEmptyText, disabled, view.DisabledFilterBox.SelectedIndex, "No disabled mods.");
        RenderInstalledBanner(updates, runnerName);
    }

    private void FillInstalledList(Panel list, TextBlock empty, List<InstalledRow> rows, int filter, string emptyText)
    {
        list.Children.Clear();
        var shown = rows.Where(r => filter switch
        {
            1 => r.Update != null,
            2 => r.Catalog,
            3 => !r.Catalog,
            _ => true
        }).ToList();
        // Two mods side by side: a line under every row but the last, and one between the two mods of a row.
        int lastRowStart = (shown.Count - 1) / 2 * 2;
        for (int i = 0; i < shown.Count; i++)
            list.Children.Add(BuildInstalledRow(shown[i], bottomLine: i < lastRowStart, rightLine: i % 2 == 0));
        empty.IsVisible = shown.Count == 0;
        empty.Text = rows.Count > 0 && shown.Count == 0 ? "No mods match this filter." : emptyText;
    }

    private void RenderInstalledBanner(List<InstalledRow> updates, string runnerName)
    {
        var view = InstalledModsView!;
        bool busy = _modUpdatesBusy || _portwatchBrowser?.IsBusy == true;
        bool any = updates.Count > 0;
        view.UpdateBannerThumb.IsVisible = view.UpdateBannerDivider.IsVisible = any;
        view.BannerUpdateAllButton.IsVisible = any;
        view.BannerCheckButton.IsVisible = !any;
        view.BannerUpdateAllButton.IsEnabled = view.BannerCheckButton.IsEnabled = !busy;
        view.UpdateBannerIcon.Text = any ? ModCatalogKit.Download : ModCatalogKit.Check;
        view.UpdateBannerIcon.Foreground = any ? Avalonia.Media.SolidColorBrush.Parse("#F2C14E") : ModCatalogKit.Accent;
        if (any)
        {
            var first = updates[0];
            view.UpdateBannerThumb.Child = BuildInstalledHero(first, 60, 7, 13.5);
            view.UpdateBannerTitle.Text = updates.Count == 1
                ? $"Update available — {first.Name}"
                : $"{updates.Count} updates available";
            view.UpdateBannerText.Text = updates.Count == 1
                ? $"A newer version is available for {first.Name} ({ShownVersion(first.Update!.From)} → {ShownVersion(first.Update.To)})."
                : "Newer versions are available for " + string.Join(", ", updates.Select(u => $"{u.Name} ({ShownVersion(u.Update!.To)})")) + ".";
            view.BannerUpdateAllText.Text = $"Update all ({updates.Count})";
        }
        else
        {
            view.UpdateBannerThumb.Child = null;
            view.UpdateBannerTitle.Text = busy ? "Checking for updates…" : _modUpdatesCheckedAt != null ? "All mods are up to date" : "Mod updates";
            view.UpdateBannerText.Text = _modUpdatesCheckedAt is { } at
                ? $"No newer releases were found for {runnerName}'s mods (checked at {at:HH:mm})."
                : "Check every installed mod for a newer release. Nothing is downloaded until you update.";
        }
    }

    private static string ShownVersion(string version) =>
        version.Length > 0 && char.IsDigit(version[0]) ? "v" + version : version;

    /// <summary>Banner: Update all for this runner's mods (built-in updates, then Portwatch installs).</summary>
    internal async void InstalledBannerUpdateAll_Click()
    {
        var updates = _installedRows.Where(r => r.Update != null).Select(r => r.Update!).ToList();
        if (updates.Count == 0) return;
        try
        {
            if (updates.Any(u => !u.Portwatch)) await ModsUpdateAllAsync();
            if (updates.Any(u => u.Portwatch) && _portwatchBrowser is { } browser) await browser.UpdateAllAsync();
        }
        finally { RefreshInstalledModsCards(); }
    }

    /// <summary>Banner: reads the newest release of every installed mod (built-in and Portwatch). Nothing is downloaded.</summary>
    internal async void InstalledBannerCheck_Click()
    {
        InstalledModsView!.BannerCheckButton.IsEnabled = false;
        InstalledModsView.UpdateBannerTitle.Text = "Checking for updates…";
        try
        {
            await CheckModUpdatesAsync();
            if (_portwatchBrowser is { } browser) await browser.CheckUpdatesAsync();
        }
        finally { RefreshInstalledModsCards(); }
    }

    /// <summary>A newer release of this mod (found by Check for updates), or null when it is current or was not checked.</summary>
    private InstalledUpdate? InstalledUpdateFor(InstalledModEntry entry)
    {
        if (entry.ExternalFolder != null) return null;
        if (entry.Install != null && _portwatchBrowser?.UpdateTag(entry.ModId, entry.Runner.Build) is { } tag)
        {
            var browser = _portwatchBrowser;
            return new(entry.Install.Version, tag,
                string.Format(Localizer.T("Update {0} from {1} to {2} for {3}."), entry.Name, entry.Install.Version, tag, entry.Runner.Name),
                true, () => browser.UpdateOneAsync(entry.ModId, entry.Runner.Build));
        }
        if (!_modUpdatesBusy && ModsBehind().FirstOrDefault(b =>
                b.Mod.Name.Equals(entry.Mod?.Name ?? entry.Name, StringComparison.OrdinalIgnoreCase)) is { Mod: { } builtIn } behind)
            return new(string.Join(", ", behind.From), behind.Latest,
                string.Format(Localizer.T("Update {0} from {1} to {2} for the runners it is installed for."),
                    builtIn.Name, string.Join(", ", behind.From), behind.Latest),
                false, () => UpdateBuiltInModAsync(builtIn, behind.From, behind.Latest));
        return null;
    }

    /// <summary>
    /// The picture of a mod: its own art (catalog, install record, chosen picture or a matched listing), else a large icon,
    /// with the category and name over it.
    /// </summary>
    private Grid BuildInstalledHero(InstalledRow row, double height, double categorySize, double nameSize)
    {
        var hero = new Grid { Height = height, ClipToBounds = true };
        Avalonia.Media.IBrush plum = Avalonia.Media.SolidColorBrush.Parse("#46203F");
        if (row.Entry is not { } entry)
        {
            // VISE itself.
            hero.Background = Avalonia.Media.SolidColorBrush.Parse("#142439");
            using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/mods/vise-banner.jpg"));
            hero.Children.Add(new Image { Stretch = Avalonia.Media.Stretch.UniformToFill, Source = new Avalonia.Media.Imaging.Bitmap(stream) });
            return hero;
        }

        Image Picture()
        {
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Background = plum;
            hero.Children.Add(image);
            return image;
        }
        var customImage = entry.Mod == null ? CustomModImages.Find(entry.ModId) : null;
        var known = entry.Mod == null && entry.Install == null ? LocalModImages.Known(entry.Name) : null;
        if (customImage != null) _ = LoadLocalModImageAsync(Picture(), customImage);
        else if (entry.Mod is { } mod && (mod.ImageUrl.Length > 0 || mod.AvatarUrl.Length > 0))
            _ = LoadPortwatchImageAsync(Picture(), mod.ImageUrl, mod.AvatarUrl);
        else if (entry.Install?.ImageUrl is { Length: > 0 } installImage) _ = LoadPortwatchImageAsync(Picture(), installImage);
        else if (known?.ViseBanner == true)
        {
            // VISE's own bundled plugins: the VISE banner, like VISE's row.
            hero.Background = Avalonia.Media.SolidColorBrush.Parse("#142439");
            using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/mods/vise-banner.jpg"));
            hero.Children.Add(new Image { Stretch = Avalonia.Media.Stretch.UniformToFill, Source = new Avalonia.Media.Imaging.Bitmap(stream) });
        }
        else if (known?.Gta6Slug is { } slug && LocalModImages.Gta6Image(slug, _installedModsGta6Listing) is { } listedImage)
            _ = LoadPortwatchImageAsync(Picture(), listedImage);
        else if (!IsHomestead(entry) && LocalModImages.Find(entry.Name, _installedModsCatalog?.Mods, _installedModsGta6Listing) is { } matchedImage)
            _ = LoadPortwatchImageAsync(Picture(), matchedImage);
        else
        {
            hero.Background = plum;
            // No picture anywhere: a large icon for what the mod is (phone app, script or plugin) instead of a blank tile.
            if (entry.Mod == null && !IsHomestead(entry))
                hero.Children.Add(new TextBlock
                {
                    Text = known?.Glyph ?? LocalModImages.FallbackGlyph(entry.Files),
                    FontFamily = new Avalonia.Media.FontFamily(Program.IconFont), FontSize = height * 0.6, Opacity = 0.3,
                    Foreground = Avalonia.Media.Brushes.LightPink,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                });
        }
        hero.Children.Add(new Border { Background = Avalonia.Media.SolidColorBrush.Parse("#8C0D0814") });
        var category = entry.ExternalFolder != null ? "OTHER FOLDER"
            : entry.Mod == null && entry.ModId.StartsWith("gta6-mods:", StringComparison.Ordinal) ? "GTA6 MODS"
            : entry.Mod == null && entry.Install != null && IsPortwatchInstall(entry.ModId) ? "PORTWATCH"
            : entry.Mod == null ? known?.Label ?? "LOCAL MOD" : PortwatchCatalog.Categories.GetValueOrDefault(entry.Mod.Category, "Other").ToUpperInvariant();
        var homesteadIcon = customImage == null && IsHomestead(entry);
        if (homesteadIcon)
        {
            var icon = new Image
            {
                Height = height * 0.5, Stretch = Avalonia.Media.Stretch.Uniform, Opacity = 0.55, Margin = new Avalonia.Thickness(6, 3, 6, 0),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top
            };
            hero.Children.Add(icon);
            _ = LoadPortwatchImageAsync(icon, HomesteadPackage.IconUrl);
        }
        hero.Children.Add(new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Avalonia.Thickness(0, 0, 0, homesteadIcon ? 4 : 0),
            VerticalAlignment = homesteadIcon ? VerticalAlignment.Bottom : VerticalAlignment.Center,
            Children =
            {
                new TextBlock { Text = category, FontSize = categorySize, FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = Avalonia.Media.SolidColorBrush.Parse("#FF5A8A"), HorizontalAlignment = HorizontalAlignment.Center },
                new TextBlock { Text = entry.Name.ToUpperInvariant(), FontSize = nameSize, FontWeight = Avalonia.Media.FontWeight.Bold,
                    Foreground = Avalonia.Media.Brushes.White, TextAlignment = Avalonia.Media.TextAlignment.Center,
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxLines = 2, LineHeight = nameSize * 1.1,
                    Margin = new Avalonia.Thickness(6, 1, 6, 0) }
            }
        });
        return hero;
    }

    /// <summary>One list row: picture, name, author and description, the on/off switch, and a ⋯ menu with the rest.</summary>
    private Border BuildInstalledRow(InstalledRow row, bool bottomLine, bool rightLine)
    {
        var entry = row.Entry;
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto") };

        var thumb = new Border
        {
            Width = 146, Height = 70, CornerRadius = new Avalonia.CornerRadius(6), ClipToBounds = true,
            Child = BuildInstalledHero(row, 70, 7.5, 15), VerticalAlignment = VerticalAlignment.Center,
            Margin = new Avalonia.Thickness(0, 0, 16, 0)
        };
        grid.Children.Add(thumb);

        string author = entry?.Mod?.Author is { Length: > 0 } a ? a : row.Runner.Name;
        string description = entry == null
            ? LeonidaPackage.HasViseLoader(Path.GetDirectoryName(row.Runner.Exe)!)
                ? "VI Script Extender. Check for the newest official release and update this runner."
                : "VISE's loader was replaced. Repair it before playing so phone apps and pages load."
            : entry.Description.Length > 0 ? entry.Description : "No description provided.";
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Avalonia.Thickness(0, 0, 12, 0) };
        var title = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        title.Children.Add(new TextBlock
        {
            Text = row.Name, FontSize = 15, FontWeight = Avalonia.Media.FontWeight.Bold, Foreground = ModCatalogKit.Bright,
            TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis
        });
        if (row.Update != null)
        {
            var dot = new Avalonia.Controls.Shapes.Ellipse
            {
                Width = 8, Height = 8, Fill = Avalonia.Media.SolidColorBrush.Parse("#F2C14E"), VerticalAlignment = VerticalAlignment.Center
            };
            ToolTip.SetTip(dot, row.Update.Tip);
            title.Children.Add(dot);
        }
        text.Children.Add(title);
        text.Children.Add(new TextBlock
        {
            Text = "by " + author, FontSize = 12, Foreground = ModCatalogKit.Text, Margin = new Avalonia.Thickness(0, 2, 0, 3),
            TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis
        });
        var desc = new TextBlock
        {
            Text = description, FontSize = 12, Foreground = ModCatalogKit.Text, TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis, MaxLines = 2
        };
        if (entry != null)
            ToolTip.SetTip(desc, entry.Mod == null && entry.Install == null ? string.Join(Environment.NewLine, entry.Files.Select(Win)) : entry.Description);
        text.Children.Add(desc);
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        // The switch and its ON / OFF label.
        var switchPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Avalonia.Thickness(0, 0, 16, 0) };
        if (row.External)
            switchPanel.Children.Add(new TextBlock { Text = "Outside runner", FontSize = 12, Foreground = ModCatalogKit.Dim, VerticalAlignment = VerticalAlignment.Center });
        else
        {
            var toggle = new ToggleButton { Theme = Dialogs.Theme("PillSwitch"), IsChecked = row.Enabled, Tag = entry, VerticalAlignment = VerticalAlignment.Center };
            if (entry == null)
            {
                toggle.IsHitTestVisible = false;
                ToolTip.SetTip(switchPanel, "VISE loads whenever it is installed. Remove or update it with VISE's installer.");
            }
            else
            {
                ToolTip.SetTip(toggle, "Switch this mod on or off. The game must be closed.");
                toggle.Click += InstalledModToggle_Click;
            }
            switchPanel.Children.Add(toggle);
            switchPanel.Children.Add(new TextBlock
            {
                Text = row.Enabled ? "ON" : "OFF", FontSize = 12.5, FontWeight = Avalonia.Media.FontWeight.SemiBold, MinWidth = 26,
                Foreground = row.Enabled ? ModCatalogKit.Bright : ModCatalogKit.Text, VerticalAlignment = VerticalAlignment.Center
            });
        }
        Grid.SetColumn(switchPanel, 2);
        grid.Children.Add(switchPanel);

        var menu = ModCatalogKit.MenuButton(InstalledRowActions(row), 30);
        menu.BorderBrush = Avalonia.Media.SolidColorBrush.Parse("#3A5361");
        menu.VerticalAlignment = VerticalAlignment.Center;
        ToolTip.SetTip(menu, "More actions");
        Grid.SetColumn(menu, 3);
        grid.Children.Add(menu);

        var border = new Border
        {
            Child = grid, Padding = new Avalonia.Thickness(14, 12), Background = Avalonia.Media.Brushes.Transparent,
            BorderBrush = InstalledDivider, BorderThickness = new Avalonia.Thickness(0, 0, rightLine ? 1 : 0, bottomLine ? 1 : 0)
        };
        border.PointerEntered += (_, _) => border.Background = InstalledRowHover;
        border.PointerExited += (_, _) => border.Background = Avalonia.Media.Brushes.Transparent;
        MakeCardOpenPage(border, entry == null ? ModPageByName("VISE") : InstalledModPage(entry));
        return border;
    }

    /// <summary>The ⋯ menu of a row: update, setup, the mod's page, its picture, and Remove.</summary>
    private List<(string Label, Action Run)> InstalledRowActions(InstalledRow row)
    {
        var items = new List<(string, Action)>();
        if (row.Update is { } update)
            items.Add(($"Update to {ShownVersion(update.To)}", async () =>
            {
                try { await update.Run(); }
                finally { RefreshInstalledModsCards(); }
            }));
        if (row.Entry is not { } entry)
        {
            bool loaderReady = LeonidaPackage.HasViseLoader(Path.GetDirectoryName(row.Runner.Exe)!);
            if (!_viseBusy)
                items.Add((loaderReady ? $"Check / update VISE (v{row.ViseVersion})" : "Repair / update VISE", () => _ = UpdateInstalledViseAsync(row.Runner)));
            if (ModPageByName("VISE") is { } visePage) items.Add(("Open mod page", () => ExternalLink.Open(visePage)));
            return items;
        }

        bool homestead = entry.ExternalFolder == null && IsHomestead(entry);
        bool viceLiving = entry.ExternalFolder == null && entry.Mod?.Name.Equals("Vice Living", StringComparison.OrdinalIgnoreCase) == true;
        // A catalog mod the launcher did not install (by hand, or bundled with another mod, like ViceHook with Kerosene)
        // has no version to compare: its catalog page installs the newest release over its files.
        bool unrecorded = entry.ExternalFolder == null && entry.Install == null && entry.Mod is { CanCheckRelease: true, BuiltIn: null };
        if (row.Update == null && (viceLiving || unrecorded) && entry.Mod is { } catalogMod)
            items.Add(("Update / reinstall…", () =>
            {
                ModsNavButton.IsChecked = true;
                _portwatchBrowser?.ShowMod(catalogMod.Id, entry.Runner.Build);
            }));
        if (homestead)
            items.Add(("Install / update Homestead…", async () =>
            {
                await HomesteadInstallAsync();
                RefreshInstalledModsCards();
            }));
        if (InstalledModPage(entry) is { } page) items.Add(("Open mod page", () => ExternalLink.Open(page)));
        if (entry.Mod == null)
        {
            items.Add(("Choose image…", () => _ = ChooseModImageAsync(entry)));
            if (CustomModImages.Find(entry.ModId) != null)
                items.Add(("Use default image", () =>
                {
                    try { CustomModImages.Clear(entry.ModId); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        InstalledModsStatus.Text = "Could not remove the picture: " + ex.Message;
                        return;
                    }
                    RefreshInstalledModsCards();
                }));
        }
        if (homestead)
            items.Add(("Remove", async () =>
            {
                await HomesteadRemoveAsync();
                RefreshInstalledModsCards();
            }));
        else items.Add(("Remove", () => _ = RemoveInstalledModAsync(entry)));
        return items;
    }

    /// <summary>Runs one built-in mod's own update (like Update all, for that mod only).</summary>
    private async Task UpdateBuiltInModAsync(ModUpdater mod, List<string> from, string latest)
    {
        if (_modUpdatesBusy) return;
        if (await LocBox.Show(string.Format(Localizer.T("Update {0} from {1} to {2} for the runners it is installed for?"), mod.Name, string.Join(", ", from), latest)
                              + "\n\n" + Localizer.T("Close the game first."),
                "Mod updates", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _modUpdatesBusy = true;
        ApplyModUpdateMarks();
        try
        {
            ModsUpdateText.Text = string.Format(Localizer.T("Updating {0} to {1}..."), mod.Name, latest);
            Log($"[Mods] Updating {mod.Name} to {latest}.");
            await mod.Update();
        }
        finally
        {
            _modUpdatesBusy = false;
            foreach (var refresh in _modRefreshers) refresh();
            RefreshWsPanel();
            RefreshAchievementsPanel();
            ApplyModUpdateMarks();
        }
    }

    private async Task UpdateInstalledViseAsync(PortwatchRunner choice)
    {
        if (CheckPortwatchRunner(choice.Build) is not { } runner)
        {
            InstalledModsStatus.Text = $"Close {choice.Name} and wait for launcher operations to finish before updating VISE.";
            return;
        }
        try
        {
            InstalledModsStatus.Text = "Checking the latest VISE release…";
            var release = await ViseBundle.LatestAsync(SharedHttp);
            var current = ViseBundle.InstalledVersion(Path.GetDirectoryName(runner.Exe)!);
            if (current != null && LeonidaPackage.HasViseLoader(Path.GetDirectoryName(runner.Exe)!)
                && Version.TryParse(release.Tag.TrimStart('v', 'V'), out var latest) && current >= latest)
            {
                InstalledModsStatus.Text = $"VISE v{current} is up to date for {choice.Name}.";
                return;
            }
            if (release.Tag.Equals("v0.9.5", StringComparison.OrdinalIgnoreCase) &&
                current != null && current < new Version(0, 9, 5) &&
                await LocBox.Show("VISE 0.9.5 removes the visible Next Page phone tile. Phone pages instead turn with D-pad Down from the bottom row and D-pad Up from the top row. Update anyway?",
                    "VISE phone paging changed", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                InstalledModsStatus.Text = $"VISE v{current} remains installed for {choice.Name}.";
                return;
            }
            InstalledModsStatus.Text = $"Updating VISE to {release.Tag} for {choice.Name}…";
            var installed = await InstallViseAsync(choice.Name, Path.GetDirectoryName(runner.Exe)!, selectedRelease: release);
            RefreshInstalledModsCards();
            InstalledModsStatus.Text = installed
                ? $"VISE {release.Tag} is installed for {choice.Name}. Restart the game to use it."
                : "VISE was not updated. Check the launcher log for the installer result.";
        }
        catch (Exception ex) when (ex is IOException or HttpRequestException or InvalidDataException or InvalidOperationException)
        {
            InstalledModsStatus.Text = "Could not check VISE updates: " + ex.Message;
            Log("[Installed Mods] VISE update check failed: " + ex);
        }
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

    private async Task RemoveInstalledModAsync(InstalledModEntry entry)
    {
        if (_installedModsRemoving) return;
        _installedModsRemoving = true;
        try
        {
            var files = entry.Install?.Files.Select(f => f.Path).ToList() ?? entry.Files.ToList();
            var note = entry.Install == null
                ? "Only these detected mod files will be removed. Companion data and settings folders will remain."
                : "Files changed since installation will be kept.";
            var question = $"Remove {entry.Name} from {entry.Runner.Name}?\n\n{note}\n\n"
                + string.Join("\n", files.Take(20).Select(Win)) + (files.Count > 20 ? $"\n… and {files.Count - 20} more" : "");
            if (await LocBox.Show(question, "Remove mod", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            if (CheckPortwatchRunner(entry.Runner.Build) == null)
            {
                InstalledModsStatus.Text = $"Close {entry.Runner.Name} and wait for launcher operations to finish before removing a mod.";
                return;
            }

            var kept = await Task.Run(() =>
            {
                var left = entry.Install != null
                    ? PortwatchInstalls.Remove(entry.Install)
                    : PortwatchDetect.Remove(new PortwatchFound(entry.ModId, entry.Runner.Build, entry.Runner.Name, files));
                // A folder mod (mods/BriansMarina): its folders go too once they are empty.
                if (entry.Install == null) PortwatchDetect.RemoveEmptyFolders(files, entry.Runner);
                return left;
            });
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
        finally { _installedModsRemoving = false; }
    }

    /// <summary>
    /// The mod page for an installed mod: its PortWatch listing or its GTA6 Mods listing, never a source repository. Null
    /// when nothing identifies the mod well enough to send the player anywhere.
    /// </summary>
    private string? InstalledModPage(InstalledModEntry entry)
    {
        if (entry.Mod is { } mod) return mod.ProjectUrl;
        if (entry.ModId.StartsWith("gta6-mods:", StringComparison.Ordinal))
        {
            var id = entry.ModId["gta6-mods:".Length..];
            return _installedModsGta6Listing?.FirstOrDefault(m => m.Id.ToString() == id)?.PageUrl;
        }
        if (entry.Install != null && IsPortwatchInstall(entry.ModId))
            return $"https://portwatch-vi.xyz/mods/#{Uri.EscapeDataString(entry.ModId)}";
        if (entry.Install != null) return null;
        if (LocalModImages.Known(entry.Name)?.Gta6Slug is { } slug) return $"https://gta6-mods.fr/en/{slug}/";
        return ModPageByName(entry.Name);
    }

    /// <summary>The PortWatch or GTA6 Mods page of the one listed mod with this name, or null (none, or several).</summary>
    private string? ModPageByName(string name)
    {
        var key = PortwatchDetect.Key(Path.GetFileNameWithoutExtension(name.Trim()));
        if (key.Length < 4) return null;
        var portwatch = (_installedModsCatalog?.Mods ?? [])
            .Where(m => PortwatchDetect.Key(m.Id) == key || PortwatchDetect.Key(m.Name) == key)
            .Select(m => m.ProjectUrl).Distinct(StringComparer.Ordinal).ToList();
        if (portwatch.Count > 0) return portwatch.Count == 1 ? portwatch[0] : null;
        var gta6 = (_installedModsGta6Listing ?? [])
            .Where(m => PortwatchDetect.Key(m.Slug) == key || PortwatchDetect.Key(m.Name) == key)
            .Select(m => m.PageUrl).Distinct(StringComparer.Ordinal).ToList();
        return gta6.Count == 1 ? gta6[0] : null;
    }

    /// <summary>A click anywhere on the card that is not one of its buttons opens the mod's page.</summary>
    private static void MakeCardOpenPage(Border card, string? url)
    {
        if (url == null) return;
        card.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);
        ToolTip.SetTip(card, Localizer.T("Click to open the mod's page:") + " " + url);
        card.Tapped += (_, e) =>
        {
            for (var v = e.Source as Avalonia.Visual; v != null && v != card; v = Avalonia.VisualTree.VisualExtensions.GetVisualParent(v))
                if (v is Button or ToggleButton) return;
            e.Handled = true;
            ExternalLink.Open(url);
        };
    }

    /// <summary>
    /// A mod the launcher installed from PortWatch: its record has the catalog's id, where a local file's is "local:…" and
    /// GTA6 Mods' "gta6-mods:…". Without the catalog (the site unreachable) such a mod was called a local mod.
    /// </summary>
    internal static bool IsPortwatchInstall(string modId) =>
        modId.Length > 0 && !modId.Contains(':', StringComparison.Ordinal);

    private static bool IsHomestead(InstalledModEntry entry) => entry.Name.Equals("Homestead", StringComparison.OrdinalIgnoreCase);

    private async Task ChooseModImageAsync(InstalledModEntry entry)
    {
        var picked = await Dialogs.PickFileAsync(this, "Choose a picture for this mod", "Pictures",
            CustomModImages.Extensions.Select(ext => "*" + ext).ToArray());
        if (picked == null) return;
        try
        {
            CustomModImages.Set(entry.ModId, picked);
            RefreshInstalledModsCards();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            await LocBox.Show(Localizer.T("The picture was not saved:") + " " + ex.Message, entry.Name,
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    /// <summary>Shows a picture file from disk, scaled down while decoding so a huge photo does not hold memory.</summary>
    private static async Task LoadLocalModImageAsync(Image image, string path)
    {
        try
        {
            var bitmap = await Task.Run(() =>
            {
                using var stream = File.OpenRead(path);
                return Avalonia.Media.Imaging.Bitmap.DecodeToWidth(stream, 640);
            });
            image.Source = bitmap;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException
                                      or NotSupportedException)
        {
            /* unreadable picture: the card keeps its plain background */
        }
    }
}
