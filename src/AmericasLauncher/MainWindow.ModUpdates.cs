// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Threading;
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods page > Mod updates: one Check for updates for every installed mod (each mod's newest release, nothing downloaded),
/// and Update all, which runs each mod's own Update for the runners it is installed for. A mod that is behind says so on its
/// card ("Update available: 4.2.0 → v4.3.1"). The first time the page is opened the check runs by itself, once a session.
/// A mod whose installed version is not known counts as one to update: updating it notes the version.
/// </summary>
public partial class MainWindow
{
    /// <summary>One mod of the page: its installed runners with their versions, how to read its newest tag, how to update it.</summary>
    private sealed record ModUpdater(
        string Name,
        Func<List<(string Runner, string? Version)>> Installed,
        Func<Task<string?>> FetchLatest,
        Func<string?> Latest,
        Func<Task> Update,
        Func<TextBlock?> Status);

    private List<ModUpdater>? _modUpdaters;
    private bool _modUpdatesBusy;
    private bool _modUpdatesAutoChecked;
    private bool _applyingModMarks;
    private DateTime? _modUpdatesCheckedAt;
    private readonly List<string> _modUpdateErrors = new();

    private List<ModUpdater> ModUpdaters()
    {
        if (_modUpdaters != null) return _modUpdaters;
        var list = new List<ModUpdater>
        {
            new("World Smith Trainer VI",
                () => WsInstalledRunners().Select(k => (WsRunnerName(k), (string?)_config.WorldSmithInstalled[k])).ToList(),
                async () =>
                {
                    var (tag, url) = WorldSmithReadRelease(await GetJsonAsync(WorldSmithApi));
                    if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no worldsmith.dll.");
                    (_wsLatestTag, _wsLatestUrl) = (tag, url);
                    return tag;
                },
                () => _wsLatestTag,
                async () => { if (_wsLatestTag != null && _wsLatestUrl != null) await WsInstallAsync(_wsLatestTag, _wsLatestUrl, WsInstalledRunners()); },
                () => WsStatusText),
            new(AchTitle,
                () => AchievementsInstalledRunners().Select(k => (AchievementsRunnerName(k), (string?)_config.AchievementsInstalled[k])).ToList(),
                async () =>
                {
                    var (tag, url) = AchievementsReadRelease(await GetJsonAsync(AchievementsApi));
                    if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no Achievements.dll.");
                    (_achLatestTag, _achLatestUrl) = (tag, url);
                    return tag;
                },
                () => _achLatestTag,
                async () => { if (_achLatestTag != null && _achLatestUrl != null) await AchievementsInstallAsync(_achLatestTag, _achLatestUrl, AchievementsInstalledRunners()); },
                () => _achStatusText),
            new("Kerosene",
                () => KeroseneInstalled().Select(t => (t.Name, (string?)KeroseneVersionOf(t))).ToList(),
                async () => _keroseneLatest = (await KeroseneService.FetchLatestAsync()).Tag,
                () => _keroseneLatest,
                KeroseneUpdateAsync,
                () => _kerosene?.Status),
            new("Menyoo DX12",
                () => MenyooInstalled().Select(t => (t.Name, MenyooVersionOf(t))).ToList(),
                async () => _menyooLatest = (await MenyooService.FetchLatestAsync()).Tag,
                () => _menyooLatest,
                () => MenyooRunAsync("update"),
                () => _menyoo?.Status),
            new("Vice Mod + Custom Radio",
                () => RadioInstalled().Select(t => (t.Name, _config.RadioInstalled.GetValueOrDefault(t.Name))).ToList(),
                async () => _radioLatest = JsonText(await GetJsonAsync(RadioApi), "tag_name"),
                () => _radioLatest,
                () => RadioRunAsync("/install", update: true),
                () => _radio?.Status),
            new("Truekeys",
                () => TrueKeysGameFolder() is { } dir && TrueKeysInstalledIn(dir) ? [("game folder", _config.TrueKeysInstalledTag)] : [],
                async () => _trueKeysLatest = (await TrueKeysService.FetchLatestAsync()).Tag,
                () => _trueKeysLatest,
                () => TrueKeysRunAsync(true),
                () => _trueKeys?.Status),
            new(LeonidaTitle,
                () => LeonidaInstalled().Select(m => (m.Runner, (string?)m.Tag)).ToList(),
                async () => _leonidaLatest = (await LeonidaPackage.LatestAsync(NvidiaHttp)).Tag,
                () => _leonidaLatest,
                () => LeonidaInstallAsync(LeonidaInstalled().Select(m => m.Runner).ToList()),
                () => _leonida?.Status),
        };
        foreach (var s in _releaseMods)
        {
            var state = s;
            list.Add(new(state.Mod.Title,
                () => ReleaseModInstalled(state.Mod).Select(t => (t.Name, _config.ModVersions.GetValueOrDefault(ModVersionKey(state.Mod.Title, t.Name)))).ToList(),
                async () => state.Latest = JsonText(await GetJsonAsync(state.Mod.LatestApi), "tag_name"),
                () => state.Latest,
                () => ReleaseModInstallAsync(state, update: true),
                () => state.Card?.Status));
        }
        // A card's own refresh writes its status line again: the update mark is put back on it.
        foreach (var updater in list)
            if (updater.Status() is { } status)
                status.PropertyChanged += (_, e) =>
                {
                    if (e.Property == TextBlock.TextProperty && !_applyingModMarks) Dispatcher.UIThread.Post(ApplyModUpdateMarks);
                };
        return _modUpdaters = list;
    }

    internal static string ModVersionKey(string mod, string runner) => mod + "|" + runner;

    /// <summary>The version.txt Menyoo keeps in its menyooStuff (the mods folder's when the launcher copied it, else beside the exe).</summary>
    private static string? MenyooVersionOf(ModTarget t)
    {
        foreach (var stuff in new[] { Path.Combine(t.ModsDir, "menyooStuff"), Path.Combine(t.ExeDir, "menyooStuff") })
            try
            {
                var file = Path.Combine(stuff, "version.txt");
                if (File.Exists(file)) return File.ReadAllText(file).Trim();
            }
            catch (IOException) { }
        return null;
    }

    /// <summary>The mods with at least one runner behind its newest known release, with the versions that are behind.</summary>
    private List<(ModUpdater Mod, List<string> From, string Latest)> ModsBehind()
    {
        var behind = new List<(ModUpdater, List<string>, string)>();
        foreach (var mod in ModUpdaters())
        {
            if (mod.Latest() is not { Length: > 0 } latest) continue;
            var from = mod.Installed().Where(i => ModUpdates.Behind(i.Version, latest)).Select(i => ModUpdates.Shown(i.Version)).Distinct().ToList();
            if (from.Count > 0) behind.Add((mod, from, latest));
        }
        return behind;
    }

    /// <summary>Marks the cards of the mods that are behind, and sums it up in the bar above them.</summary>
    private void ApplyModUpdateMarks()
    {
        if (ModsUpdateText == null || !_modCardsBuilt) return;
        ModUpdaters();
        _applyingModMarks = true;
        try
        {
            var behind = ModsBehind();
            foreach (var mod in _modUpdaters)
            {
                if (mod.Status() is not { } status) continue;
                var entry = behind.FirstOrDefault(b => ReferenceEquals(b.Mod, mod));
                var isBehind = entry.Mod != null;
                status.Classes.Set("ModUpdate", isBehind);
                if (isBehind && status.Text != Localizer.T("Working..."))
                {
                    status.Text = string.Format(Localizer.T("Update available: {0} → {1}"), string.Join(", ", entry.From), entry.Latest);
                    status.IsVisible = true;
                }
            }
            ModsUpdateAllButton.IsEnabled = !_modUpdatesBusy && behind.Count > 0;
            ModsUpdateAllButton.Content = behind.Count > 0 ? string.Format(Localizer.T("Update all ({0})"), behind.Count) : Localizer.T("Update all");
            ModsCheckUpdatesButton.IsEnabled = !_modUpdatesBusy;
            if (_modUpdatesBusy) return;
            var installed = _modUpdaters.Count(m => m.Installed().Count > 0);
            var text = installed == 0 && _modUpdatesCheckedAt == null ? Localizer.T("No mods are installed yet.")
                : installed == 0 ? string.Format(Localizer.T("No mods are installed yet (checked at {0}). Each card shows its newest version."), _modUpdatesCheckedAt!.Value.ToString("HH:mm"))
                : _modUpdatesCheckedAt == null ? Localizer.T("Check every installed mod for a newer release.")
                : behind.Count == 0 ? string.Format(Localizer.T("All {0} installed mods are up to date (checked at {1})."), installed, _modUpdatesCheckedAt.Value.ToString("HH:mm"))
                : string.Format(Localizer.T("Updates for: {0}"), string.Join(", ", behind.Select(b => b.Mod.Name)));
            if (_modUpdateErrors.Count > 0) text += " " + string.Format(Localizer.T("Could not check: {0}."), string.Join(", ", _modUpdateErrors));
            ModsUpdateText.Text = text;
        }
        finally { _applyingModMarks = false; }
    }

    /// <summary>
    /// Reads the newest release of every installed mod, or with <paramref name="all"/> of every mod (the button: each card then
    /// shows its newest version). Nothing is downloaded.
    /// </summary>
    private async Task CheckModUpdatesAsync(bool all = false)
    {
        if (_modUpdatesBusy || ModsUpdateText == null) return;
        _modUpdatesBusy = true;
        _modUpdateErrors.Clear();
        ApplyModUpdateMarks();
        try
        {
            foreach (var mod in ModUpdaters().Where(m => all || m.Installed().Count > 0))
            {
                ModsUpdateText.Text = string.Format(Localizer.T("Checking {0}..."), mod.Name);
                try { await mod.FetchLatest(); }
                catch (Exception ex)
                {
                    _modUpdateErrors.Add(mod.Name);
                    Log($"[Mods] Could not read the newest release of {mod.Name}: {ex.Message}");
                }
            }
            _modUpdatesCheckedAt = DateTime.Now;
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

    internal async void ModsCheckUpdates_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => await CheckModUpdatesAsync(all: true);

    /// <summary>Runs each behind mod's own Update, one after another, for the runners it is installed for.</summary>
    internal async void ModsUpdateAll_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_modUpdatesBusy) return;
        var behind = ModsBehind();
        if (behind.Count == 0) return;
        if (await LocBox.Show(Localizer.T("Update these mods for the runners they are installed for?") + "\n\n" +
                              string.Join("\n", behind.Select(b => $"  {b.Mod.Name}: {string.Join(", ", b.From)} → {b.Latest}")) +
                              "\n\n" + Localizer.T("Close the game first."),
                "Mod updates", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _modUpdatesBusy = true;
        ApplyModUpdateMarks();
        try
        {
            foreach (var (mod, _, latest) in behind)
            {
                ModsUpdateText.Text = string.Format(Localizer.T("Updating {0} to {1}..."), mod.Name, latest);
                Log($"[Mods] Updating {mod.Name} to {latest}.");
                await mod.Update();
            }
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

    /// <summary>The Mods page was opened: the marks are shown, and the first time in a session the check runs by itself.</summary>
    private void OnModsPageShown()
    {
        ApplyModUpdateMarks();
        if (_modUpdatesAutoChecked) return;
        _modUpdatesAutoChecked = true;
        if (ModUpdaters().Any(m => m.Installed().Count > 0)) _ = CheckModUpdatesAsync();
    }
}
