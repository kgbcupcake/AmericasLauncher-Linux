// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Update badges for the runners. The runners installed from a release (Darner, FoxHound, Original CNF, Larpcity) are
/// looked up with the other watches (<see cref="WatchAsync"/>: shortly after the start, then every 30 minutes). When one
/// is behind its newest release, an "Update" badge shows beside its page in the sidebar (and on its CNF card), and a
/// desktop notification says so once per release. The VIctory-based runners get their badge on Launch from their
/// cards, which <see cref="WatchRunnersAsync"/> turns yellow when they have new commits. A "Check for updates" on a
/// page feeds the same badges.
/// </summary>
public partial class MainWindow
{
    private const string DarnerReleaseKey = "darner";
    private const string FoxHoundReleaseKey = "foxhound";
    private const string CnfReleaseKey = "cnf";
    private const string CnfCommunityReleaseKey = "cnf-community";
    private const string CnfVodkaReleaseKey = "cnf-vodka";
    private const string CnfVodkaRdnaReleaseKey = "cnf-vodka-rdna";
    private const string CnfGimzzyReleaseKey = "cnf-gimzzy";
    private const string CnfBogdyReleaseKey = "cnf-bogdy";
    private const string CnfMiniXsReleaseKey = "cnf-minixs";
    private const string CnfLmbReleaseKey = "cnf-lmb";

    /// <summary>The newest release tag seen for each runner (key as above).</summary>
    private readonly Dictionary<string, string> _latestRelease = new();

    private (string Key, string Name, string Installed)[] ReleaseRunners() =>
    [
        (DarnerReleaseKey, "Darner", _config.NvidiaTag),
        (FoxHoundReleaseKey, "FoxHound", _config.FoxHoundTag),
        (CnfReleaseKey, "Original CNF", _config.CnfTag),
        (CnfCommunityReleaseKey, "Larpcity (Community)", _config.CnfCommunityTag),
        (CnfVodkaReleaseKey, "VODKA", VodkaInstalledTag),
        (CnfVodkaRdnaReleaseKey, "Vodka-RDNA", _config.CnfVodkaRdnaTag),
        (CnfGimzzyReleaseKey, "Gimzzy", _config.CnfGimzzyTag),
        (CnfBogdyReleaseKey, "VIctory - Bogdy", BogdyPackage.InstalledTag ?? ""),
        (CnfMiniXsReleaseKey, "MiniXS", _config.CnfMiniXsTag),
        (CnfLmbReleaseKey, "Larp More Better", _config.CnfLmbTag),
    ];

    /// <summary>Notes the newest release a page found with its own "Check for updates".</summary>
    private void NoteLatestRelease(string key, string tag)
    {
        if (tag.Length == 0) return;
        _latestRelease[key] = tag;
        RefreshUpdateBadges();
    }

    private async Task<string> LatestReleaseTagAsync(string key) => key switch
    {
        DarnerReleaseKey => (await GetLatestNvidiaAsync()).Tag,
        FoxHoundReleaseKey => (await GetLatestFoxHoundAsync()).Tag,
        CnfReleaseKey => JsonText(await GetCnfApiAsync("releases/latest"), "tag_name"),
        CnfVodkaReleaseKey => JsonText(await GetVodkaAsync("releases/latest", "releases/latest"), "tag_name"),
        CnfVodkaRdnaReleaseKey => JsonText(await GetVodkaRdnaAsync("releases/latest", "releases/latest"), "tag_name"),
        CnfGimzzyReleaseKey => JsonText(await GetGiteaAsync(GimzzyRepo, "releases/latest"), "tag_name"),
        CnfBogdyReleaseKey => BogdyPackage.Parse(await GetJsonAsync(BogdyPackage.ReleasesApi)).FirstOrDefault(r => !r.Prerelease)?.Tag ?? "",
        CnfMiniXsReleaseKey => JsonText(await GetJsonAsync($"{MiniXsApi}/releases/latest"), "tag_name"),
        CnfLmbReleaseKey => JsonText(await GetJsonAsync($"{LmbPackage.Api}/releases/latest"), "tag_name"),
        _ => CnfService.PickCommunityLatest(await GetCommunityReleasesAsync(), linux: !OperatingSystem.IsWindows())?.Tag ?? "",
    };

    /// <summary>Looks up the newest release of each installed runner; badges, and one notification per new release.</summary>
    private async Task WatchReleasesAsync()
    {
        var news = new List<string>();
        foreach (var (key, name, installed) in ReleaseRunners())
        {
            if (!ReleaseTags.CanCompare(installed)) continue;   // not installed, or not from a release
            string latest;
            try { latest = await LatestReleaseTagAsync(key); }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LauncherUpdateService.LogProblem($"update check of {name}: {ex.Message}");   // offline, the site is down: next time
                continue;
            }
            if (latest.Length == 0) continue;
            _latestRelease[key] = latest;
            if (!ReleaseTags.IsNewer(installed, latest)) continue;
            if (_config.NotifiedRunnerRevisions.TryGetValue("release:" + key, out var told) && told == latest) continue;
            _config.NotifiedRunnerRevisions["release:" + key] = latest;
            news.Add($"{name} {latest}");
        }
        RefreshUpdateBadges();
        if (news.Count == 0) return;
        _configService.Save(_config);
        if (_config.NotifyRunnerUpdates)
            Notify(news.Count == 1 ? $"{news[0]} is out" : "New runner releases are out",
                (news.Count == 1 ? "" : string.Join(", ", news) + ". ") + "Install it from its page in the launcher.");
    }

    /// <summary>The newer release of a runner, or null when it is up to date (or nothing is known yet).</summary>
    private string? NewerRelease(string key, string installed) =>
        _latestRelease.TryGetValue(key, out var latest) && ReleaseTags.IsNewer(installed, latest) ? latest : null;

    /// <summary>Shows or hides the update badges, from what is known now. Cheap: called whenever a tag may have changed.</summary>
    private void RefreshUpdateBadges()
    {
        RefreshHomeUpdates();
        if (DarnerUpdateBadge == null) return;
        var darner = NewerRelease(DarnerReleaseKey, _config.NvidiaTag);
        var fox = NewerRelease(FoxHoundReleaseKey, _config.FoxHoundTag);
        var cnf = NewerRelease(CnfReleaseKey, _config.CnfTag);
        var community = NewerRelease(CnfCommunityReleaseKey, _config.CnfCommunityTag);
        var vodka = NewerRelease(CnfVodkaReleaseKey, VodkaInstalledTag);
        var vodkaRdna = NewerRelease(CnfVodkaRdnaReleaseKey, _config.CnfVodkaRdnaTag);
        var gimzzy = NewerRelease(CnfGimzzyReleaseKey, _config.CnfGimzzyTag);
        var bogdy = NewerRelease(CnfBogdyReleaseKey, BogdyPackage.InstalledTag ?? "");
        var miniXs = NewerRelease(CnfMiniXsReleaseKey, _config.CnfMiniXsTag);
        var lmb = NewerRelease(CnfLmbReleaseKey, _config.CnfLmbTag);

        SetUpdateBadge(DarnerUpdateBadge, darner == null ? null : $"Darner: {_config.NvidiaTag} -> {darner}");
        SetUpdateBadge(FoxHoundUpdateBadge, fox == null ? null : $"FoxHound: {_config.FoxHoundTag} -> {fox}");
        var cnfLines = new List<string>();
        if (cnf != null) cnfLines.Add($"Original CNF: {_config.CnfTag} -> {cnf}");
        if (community != null) cnfLines.Add($"Larpcity (Community): {_config.CnfCommunityTag} -> {community}");
        if (vodka != null) cnfLines.Add($"VODKA: {VodkaInstalledTag} -> {vodka}");
        if (vodkaRdna != null) cnfLines.Add($"Vodka-RDNA: {_config.CnfVodkaRdnaTag} -> {vodkaRdna}");
        if (gimzzy != null) cnfLines.Add($"Gimzzy: {_config.CnfGimzzyTag} -> {gimzzy}");
        if (bogdy != null) cnfLines.Add($"VIctory - Bogdy: {BogdyPackage.InstalledTag} -> {bogdy}");
        if (miniXs != null) cnfLines.Add($"MiniXS: {_config.CnfMiniXsTag} -> {miniXs}");
        if (lmb != null) cnfLines.Add($"Larp More Better: {_config.CnfLmbTag} -> {lmb}");
        SetUpdateBadge(CnfUpdateBadge, cnfLines.Count == 0 ? null : string.Join("\n", cnfLines));

        var victory = (_launchProfiles ?? []).Where(p => p.HealthState == RunnerHealthState.UpdateAvailable).Select(p => p.Name).ToList();
        SetUpdateBadge(LaunchUpdateBadge, victory.Count == 0 ? null : Localizer.T("New commits:") + " " + string.Join(", ", victory));

        if (CnfCardOriginalUpdate == null) return;
        SetCardUpdate(CnfCardOriginalUpdate, cnf);
        SetCardUpdate(CnfCardCommunityUpdate, community);
        SetCardUpdate(CnfCardVodkaUpdate, vodka);
        SetCardUpdate(CnfCardVodkaRdnaUpdate, vodkaRdna);
        SetCardUpdate(CnfCardGimzzyUpdate, gimzzy);
        SetCardUpdate(CnfCardBogdyUpdate, bogdy);
        SetCardUpdate(CnfCardMiniXsUpdate, miniXs);
        SetCardUpdate(CnfCardLmbUpdate, lmb);
    }

    private static void SetUpdateBadge(Control badge, string? tip)
    {
        badge.IsVisible = tip != null;
        ToolTip.SetTip(badge, tip);
    }

    private static void SetCardUpdate(TextBlock text, string? latest)
    {
        text.IsVisible = latest != null;
        if (latest != null) text.Text = string.Format(Localizer.T("Update available: {0}"), latest);
    }
}
