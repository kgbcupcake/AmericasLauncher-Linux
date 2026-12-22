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

        var viseVersion = ViseBundle.InstalledVersion(Path.GetDirectoryName(runner.Exe)!);
        if (viseVersion != null)
            InstalledModsCards.Children.Add(BuildInstalledViseCard(runner, viseVersion));
        foreach (var entry in entries.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
            InstalledModsCards.Children.Add(BuildInstalledModCard(entry));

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

    private Border BuildInstalledViseCard(PortwatchRunner runner, Version version)
    {
        var loaderReady = LeonidaPackage.HasViseLoader(Path.GetDirectoryName(runner.Exe)!);
        var hero = new Grid { Height = 100, Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#142439")) };
        using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/mods/vise-banner.jpg"));
        var image = new Image { Stretch = Avalonia.Media.Stretch.Uniform, Source = new Avalonia.Media.Imaging.Bitmap(stream) };
        hero.Children.Add(image);

        var body = new StackPanel { Margin = new Avalonia.Thickness(10, 8, 10, 10) };
        body.Children.Add(new TextBlock { Text = $"{runner.Name}  ·  v{version}", Classes = { "InstalledMeta" } });
        body.Children.Add(new TextBlock
        {
            Text = loaderReady
                ? "VI Script Extender. Check for the newest official release and update this runner with VISE's installer."
                : "VISE's loader was replaced. Repair it before playing so phone apps and pages load.",
            Classes = { "InstalledDescription" }, MaxLines = 2, MinHeight = 31, Margin = new Avalonia.Thickness(0, 4, 0, 7)
        });
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        footer.Children.Add(new TextBlock { Text = loaderReady ? "Installed" : "Loader needs repair", Classes = { "InstalledState" } });
        var update = new Button
        {
            Theme = Dialogs.Theme("SecondaryButton"), Content = loaderReady ? "Check / update" : "Repair / update", FontSize = 11,
            Height = 32, Padding = new Avalonia.Thickness(6, 0), Tag = runner, IsEnabled = !_viseBusy
        };
        ToolTip.SetTip(update, "Use VISE's official installer. It preserves your VISE settings and other mods.");
        update.Click += InstalledViseUpdate_Click;
        Grid.SetColumn(update, 1);
        footer.Children.Add(update);
        body.Children.Add(footer);

        var cardBody = new StackPanel();
        cardBody.Children.Add(new Border { Child = hero, CornerRadius = new Avalonia.CornerRadius(9, 9, 0, 0), ClipToBounds = true });
        cardBody.Children.Add(body);
        var card = new Border { Classes = { "InstalledCard" }, Child = cardBody, ClipToBounds = true };
        MakeCardOpenPage(card, ModPageByName("VISE"));
        return card;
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

    private async void InstalledViseUpdate_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: PortwatchRunner choice } button) return;
        if (CheckPortwatchRunner(choice.Build) is not { } runner)
        {
            InstalledModsStatus.Text = $"Close {choice.Name} and wait for launcher operations to finish before updating VISE.";
            return;
        }
        button.IsEnabled = false;
        try
        {
            InstalledModsStatus.Text = "Checking the latest VISE release…";
            var release = await ViseBundle.LatestAsync(NvidiaHttp);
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
        finally { button.IsEnabled = true; }
    }

    /// <summary>
    /// A mod the launcher installed from PortWatch: its record has the catalog's id, where a local file's is "local:…" and
    /// GTA6 Mods' "gta6-mods:…". Without the catalog (the site unreachable) such a mod was called a local mod.
    /// </summary>
    internal static bool IsPortwatchInstall(string modId) =>
        modId.Length > 0 && !modId.Contains(':', StringComparison.Ordinal);

    private static bool IsHomestead(InstalledModEntry entry) => entry.Name.Equals("Homestead", StringComparison.OrdinalIgnoreCase);

    private Border BuildInstalledModCard(InstalledModEntry entry)
    {
        var hero = new Grid { Height = 100 };
        var customImage = entry.Mod == null ? CustomModImages.Find(entry.ModId) : null;
        var known = entry.Mod == null && entry.Install == null ? LocalModImages.Known(entry.Name) : null;
        if (customImage != null)
        {
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#46203F"));
            hero.Children.Add(image);
            _ = LoadLocalModImageAsync(image, customImage);
        }
        else if (entry.Mod is { } mod && (mod.ImageUrl.Length > 0 || mod.AvatarUrl.Length > 0))
        {
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Children.Add(image);
            _ = LoadPortwatchImageAsync(image, mod.ImageUrl, mod.AvatarUrl);
        }
        else if (entry.Install?.ImageUrl is { Length: > 0 } installImage)
        {
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#46203F"));
            hero.Children.Add(image);
            _ = LoadPortwatchImageAsync(image, installImage);
        }
        else if (known?.ViseBanner == true)
        {
            // VISE's own bundled plugins: the VISE banner, like the VISE card.
            hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#142439"));
            using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/mods/vise-banner.jpg"));
            hero.Children.Add(new Image { Stretch = Avalonia.Media.Stretch.Uniform, Source = new Avalonia.Media.Imaging.Bitmap(stream) });
        }
        else if (known?.Gta6Slug is { } slug && LocalModImages.Gta6Image(slug, _installedModsGta6Listing) is { } listedImage)
        {
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#46203F"));
            hero.Children.Add(image);
            _ = LoadPortwatchImageAsync(image, listedImage);
        }
        else if (!IsHomestead(entry) && LocalModImages.Find(entry.Name, _installedModsCatalog?.Mods, _installedModsGta6Listing) is { } matchedImage)
        {
            // A hand-installed mod whose name matches a catalog entry: show that entry's art.
            var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#46203F"));
            hero.Children.Add(image);
            _ = LoadPortwatchImageAsync(image, matchedImage);
        }
        else
        {
            hero.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#46203F"));
            // No picture anywhere: a large icon for what the mod is (phone app, script or plugin) instead of a blank card.
            if (entry.Mod == null && !IsHomestead(entry))
                hero.Children.Add(new TextBlock
                {
                    Text = known?.Glyph ?? LocalModImages.FallbackGlyph(entry.Files),
                    FontFamily = new Avalonia.Media.FontFamily(Program.IconFont), FontSize = 72, Opacity = 0.35,
                    Foreground = Avalonia.Media.Brushes.LightPink,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                });
        }
        hero.Children.Add(new Border { Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse("#990D0814")) });
        var category = entry.ExternalFolder != null ? "OTHER FOLDER"
            : entry.Mod == null && entry.ModId.StartsWith("gta6-mods:", StringComparison.Ordinal) ? "GTA6 MODS"
            : entry.Mod == null && entry.Install != null && IsPortwatchInstall(entry.ModId) ? "PORTWATCH"
            : entry.Mod == null ? known?.Label ?? "LOCAL MOD" : PortwatchCatalog.Categories.GetValueOrDefault(entry.Mod.Category, "Other").ToUpperInvariant();
        var homesteadIcon = customImage == null && IsHomestead(entry);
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

        // Mods without catalog art can be given a picture by the player.
        if (entry.Mod == null) hero.Children.Add(BuildModImageButton(entry, customImage != null));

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
        if (BuildInstalledUpdateButton(entry) is { } updateOne)
        {
            Grid.SetColumn(updateOne, 1);
            footer.Children.Add(updateOne);
        }
        else if (viceLiving)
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
        // Homestead too: its loader file is renamed off like any mod's, and its setup stays a click away beside it.
        if (entry.ExternalFolder == null)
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
        MakeCardOpenPage(card, InstalledModPage(entry));
        return card;
    }

    /// <summary>
    /// An Update button for a card whose mod has a newer release (found by Check for updates), so one mod can be updated
    /// without Update all. Null when the mod is current or was not checked yet.
    /// </summary>
    private Button? BuildInstalledUpdateButton(InstalledModEntry entry)
    {
        if (entry.ExternalFolder != null) return null;
        string? tip = null;
        Func<Task>? update = null;
        if (entry.Install != null && _portwatchBrowser?.UpdateTag(entry.ModId, entry.Runner.Build) is { } tag)
        {
            tip = string.Format(Localizer.T("Update {0} from {1} to {2} for {3}."), entry.Name, entry.Install.Version, tag, entry.Runner.Name);
            var browser = _portwatchBrowser;
            update = () => browser.UpdateOneAsync(entry.ModId, entry.Runner.Build);
        }
        else if (!_modUpdatesBusy && ModsBehind().FirstOrDefault(b =>
                     b.Mod.Name.Equals(entry.Mod?.Name ?? entry.Name, StringComparison.OrdinalIgnoreCase)) is { Mod: { } builtIn } behind)
        {
            tip = string.Format(Localizer.T("Update {0} from {1} to {2} for the runners it is installed for."),
                builtIn.Name, string.Join(", ", behind.From), behind.Latest);
            update = () => UpdateBuiltInModAsync(builtIn, behind.From, behind.Latest);
        }
        if (update == null) return null;

        var button = new Button
        {
            Theme = Dialogs.Theme("PatriotBlueButton"), Content = "Update", FontSize = 11, Height = 32, MinWidth = 0,
            Padding = new Avalonia.Thickness(8, 0), Margin = new Avalonia.Thickness(0, 0, 6, 0)
        };
        ToolTip.SetTip(button, tip);
        button.Click += async (_, _) =>
        {
            button.IsEnabled = false;
            try { await update(); }
            finally { RefreshInstalledModsCards(); }
        };
        return button;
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

    private Button BuildModImageButton(InstalledModEntry entry, bool hasCustom)
    {
        var button = new Button
        {
            Theme = Dialogs.Theme("SecondaryButton"), Content = "Image…", FontSize = 10, Height = 24, MinWidth = 0,
            Padding = new Avalonia.Thickness(7, 0), Margin = new Avalonia.Thickness(0, 6, 6, 0), Opacity = 0.85,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top
        };
        ToolTip.SetTip(button, $"Choose the picture shown on {entry.Name}'s card.");
        var menu = new ContextMenu();
        var choose = new MenuItem { Header = "Choose image…" };
        choose.Click += async (_, _) => await ChooseModImageAsync(entry);
        menu.Items.Add(choose);
        if (hasCustom)
        {
            var reset = new MenuItem { Header = "Use default image" };
            reset.Click += (_, _) =>
            {
                try { CustomModImages.Clear(entry.ModId); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    InstalledModsStatus.Text = "Could not remove the picture: " + ex.Message;
                    return;
                }
                RefreshInstalledModsCards();
            };
            menu.Items.Add(reset);
        }
        button.ContextMenu = menu;
        button.Click += (_, _) => menu.Open(button);
        return button;
    }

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
