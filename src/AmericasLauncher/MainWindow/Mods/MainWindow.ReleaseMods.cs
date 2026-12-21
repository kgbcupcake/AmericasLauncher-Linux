// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods Installer: the mods upstream v3.4 added whose release is plain files for one folder of the runner, so no
/// installer script is run: VarIable Weather Everywhere and FasterMP (the runner's mods folder) and the Modmee Character
/// Editor (the plugins folder beside the game exe, which the VICE mod loads). One flow serves all three: pick the
/// runner, read the newest GitHub release, download its file, put what the mod needs in place. Update does the same
/// for every runner it is installed for; Delete removes only the mod's own files.
/// </summary>
public partial class MainWindow
{
    /// <summary>One such mod. <paramref name="Place"/> gets the downloaded asset and the release (for a second file).</summary>
    private sealed record ReleaseMod(
        string Title, string Description, string Page, string LatestApi,
        Func<ModTarget, string> Dir, string[] Files, string[] Folders,
        Func<JsonElement, string?> Asset, Func<JsonElement, string, string, Task> Place,
        Func<List<ModTarget>> Targets, Func<ModTarget, string?>? Problem = null, (string Label, Action Click)? Extra = null);

    private sealed class ReleaseModState(ReleaseMod mod)
    {
        public ReleaseMod Mod { get; } = mod;
        public ModCardHandles? Card;
        public bool Busy;
        public string? Latest;
    }

    private readonly List<ReleaseModState> _releaseMods = new();

    private const string VarIableDll = "VarIableWeather.dll";
    private const string VarIableIni = "VarIableWeather.ini";

    /// <summary>The larp runners, VODKA's and MiniXS (all have a mods folder the runner loads), not Darner.</summary>
    private List<ModTarget> LarpModTargets() => ModTargetsWithExe().Where(t => t.Larp).ToList();

    private static string? AssetNamed(JsonElement release, Func<string, bool> match)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        foreach (var asset in assets.EnumerateArray())
            if (match(JsonText(asset, "name")) && JsonText(asset, "browser_download_url") is { Length: > 0 } url) return url;
        return null;
    }

    private void BuildReleaseModCards()
    {
        // upstream v3.4.8 renamed SixM to FasterMP: keep the versions it was installed with.
        foreach (var key in _config.ModVersions.Keys.Where(k => k.StartsWith("SixM|", StringComparison.Ordinal)).ToList())
        {
            _config.ModVersions.TryAdd(ModVersionKey("FasterMP", key[5..]), _config.ModVersions[key]);
            _config.ModVersions.Remove(key);
        }

        AddReleaseMod(new ReleaseMod(
            "VarIable Weather Everywhere",
            "Weather that changes everywhere in the world. Install puts VarIableWeather.dll and its VarIableWeather.ini into the mods folder of the runner you pick; an ini you already have is kept. While it is installed for VODKA or Vodka-RDNA, that runner's own Weather fix is turned off, as the two would fight over the weather. Delete removes both files.",
            "https://github.com/Adstar123/VarIable-Weather-Everywhere",
            "https://api.github.com/repos/Adstar123/VarIable-Weather-Everywhere/releases/latest",
            t => t.ModsDir, [VarIableDll, VarIableIni], [],
            r => AssetNamed(r, n => n.Equals(VarIableDll, StringComparison.OrdinalIgnoreCase)),
            async (release, file, dir) =>
            {
                ModCopyFile(file, Path.Combine(dir, VarIableDll), overwrite: true);
                // The ini comes with the release's zip (or on its own); one the player has is kept.
                var ini = Path.Combine(dir, VarIableIni);
                if (File.Exists(ini)) return;
                if (AssetNamed(release, n => n.Equals(VarIableIni, StringComparison.OrdinalIgnoreCase)) is { } iniUrl)
                    await File.WriteAllBytesAsync(ini, await NvidiaHttp.GetByteArrayAsync(iniUrl));
                else if (AssetNamed(release, n => n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) is { } zipUrl)
                {
                    var zip = Path.Combine(Path.GetDirectoryName(file)!, "package.zip");
                    await File.WriteAllBytesAsync(zip, await NvidiaHttp.GetByteArrayAsync(zipUrl));
                    await CheckReleaseSumAsync(release, zip, Path.GetFileName(new Uri(zipUrl).LocalPath));
                    using var archive = ZipFile.OpenRead(zip);
                    archive.Entries.FirstOrDefault(e => e.Name.Equals(VarIableIni, StringComparison.OrdinalIgnoreCase))?.ExtractToFile(ini);
                }
            },
            LarpModTargets,
            Extra: ("Weather settings", () =>
            {
                var dir = LarpModTargets().Select(t => t.ModsDir).FirstOrDefault(d => File.Exists(Path.Combine(d, VarIableIni)));
                if (dir != null) OpenFolder(dir);
            })));

        AddReleaseMod(new ReleaseMod(
            "FasterMP",
            "Multiplayer for larp: press F8 in the game to open the FasterMP menu, choose a server and play together. Install puts sixm.dll and sixm_host.dll from the release into the mods folder of the runner you pick. Delete removes those two files.",
            "https://github.com/traidy2222/sixm",
            "https://api.github.com/repos/traidy2222/sixm/releases/latest",
            t => t.ModsDir, ["sixm.dll", "sixm_host.dll"], [],
            r => AssetNamed(r, n => n.StartsWith("sixm-mod-", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)),
            (_, zip, dir) => Task.Run(() =>
            {
                var unpacked = Path.Combine(Path.GetDirectoryName(zip)!, "unpacked");
                ZipFile.ExtractToDirectory(zip, unpacked, overwriteFiles: true);
                foreach (var name in new[] { "sixm.dll", "sixm_host.dll" })
                {
                    var found = Directory.EnumerateFiles(unpacked, name, SearchOption.AllDirectories).FirstOrDefault()
                                ?? throw new FileNotFoundException($"{name} is not in the release.");
                    ModCopyFile(found, Path.Combine(dir, name), overwrite: true);
                }
            }),
            LarpModTargets,
            Extra: ("Hosting guide", () => ExternalLink.Open("https://github.com/traidy2222/sixm/blob/main/apps/sixm-server/HOSTING.md"))));

        AddReleaseMod(new ReleaseMod(
            "Modmee Character Editor",
            "A character editor. Only works with the VICE mod: install VICE first (Portwatch mod browser). Install puts modmee.asi and its modmee_core folder into the plugins folder beside the runner's game exe, where VICE loads them. Delete removes both.",
            "https://github.com/Modmee/modmee-character-editor",
            "https://api.github.com/repos/Modmee/modmee-character-editor/releases/latest",
            t => Path.Combine(t.ExeDir, "plugins"), ["modmee.asi"], ["modmee_core"],
            r => AssetNamed(r, n => n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)),
            (_, zip, dir) => Task.Run(() =>
            {
                var unpacked = Path.Combine(Path.GetDirectoryName(zip)!, "unpacked");
                ZipFile.ExtractToDirectory(zip, unpacked, overwriteFiles: true);
                var asi = Directory.EnumerateFiles(unpacked, "modmee.asi", SearchOption.AllDirectories).FirstOrDefault()
                          ?? throw new FileNotFoundException("modmee.asi is not in the release.");
                ModCopyFile(asi, Path.Combine(dir, "modmee.asi"), overwrite: true);
                ModCopyTree(Path.Combine(Path.GetDirectoryName(asi)!, "modmee_core"), Path.Combine(dir, "modmee_core"), overwrite: true);
            }),
            () => ModTargetsWithExe().Where(t => t.Larp && !t.ByName).ToList(),
            Problem: t => File.Exists(Path.Combine(t.ExeDir, "vise_core.dll")) ? null
                : $"VICE is not installed for {t.Name} (vise_core.dll is missing next to {t.Exe}). Modmee only works with VICE: install it first (Portwatch mod browser), then Modmee."));
    }

    private void AddReleaseMod(ReleaseMod mod)
    {
        var state = new ReleaseModState(mod);
        state.Card = BuildModCard(mod.Title, mod.Description, mod.Page,
            () => ReleaseModInstallAsync(state, update: false), () => ReleaseModInstallAsync(state, update: true), () => ReleaseModDeleteAsync(state));
        if (mod.Extra is { } extra && state.Card.Delete.Parent is Avalonia.Controls.Panel row)
        {
            var button = new Avalonia.Controls.Button { Content = extra.Label, Theme = Dialogs.Theme("SecondaryButton"), Margin = new Avalonia.Thickness(0, 0, 10, 0) };
            button.Click += (_, _) => extra.Click();
            row.Children.Insert(row.Children.IndexOf(state.Card.Delete), button);
        }
        _releaseMods.Add(state);
        _modRefreshers.Add(() => RefreshReleaseMod(state));
        RefreshReleaseMod(state);
    }

    /// <summary>The runners whose folder has the mod's main file (its first; VarIable's ini can be missing).</summary>
    private List<ModTarget> ReleaseModInstalled(ReleaseMod mod) =>
        ModTargets().Where(t => File.Exists(Path.Combine(mod.Dir(t), mod.Files[0]))).ToList();

    private void RefreshReleaseMod(ReleaseModState s)
    {
        if (s.Card is not { } card) return;
        var installed = ReleaseModInstalled(s.Mod);
        card.Install.IsEnabled = !s.Busy;
        card.Update!.IsEnabled = !s.Busy && installed.Count > 0;
        card.Delete.IsEnabled = !s.Busy && installed.Count > 0;
        card.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(t => t.Name)));
        card.Status.Text = s.Busy ? Localizer.T("Working...") : s.Latest == null ? "" : string.Format(Localizer.T("Latest version: {0}"), s.Latest);
        card.Status.IsVisible = card.Status.Text.Length > 0;
        if (s.Mod.Files[0] == VarIableDll) ShowVodkaOptions();   // VODKA's Weather fix follows this mod
    }

    /// <summary>Install (asks the runner) or Update (every runner it is installed for) with the newest release.</summary>
    private async Task ReleaseModInstallAsync(ReleaseModState s, bool update)
    {
        if (s.Busy) return;
        var mod = s.Mod;
        List<ModTarget> targets;
        if (update) targets = ReleaseModInstalled(mod);
        else
        {
            var pick = await AskModInstallAsync("Install " + mod.Title, mod.Targets(), ask: $"Which runner is {mod.Title} for?");
            if (pick == null) return;
            targets = [pick.Value.Target];
        }
        if (targets.Count == 0) return;
        if (targets.Select(t => mod.Problem?.Invoke(t)).FirstOrDefault(p => p != null) is { } problem)
        {
            await LocBox.Show(problem, mod.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        s.Busy = true;
        RefreshReleaseMod(s);
        var work = Directory.CreateTempSubdirectory("al-mod-").FullName;
        try
        {
            var release = await GetJsonAsync(mod.LatestApi);
            s.Latest = JsonText(release, "tag_name");
            var url = mod.Asset(release) ?? throw new InvalidOperationException($"the newest release ({s.Latest}) has no file to install.");
            var file = Path.Combine(work, Path.GetFileName(new Uri(url).LocalPath));
            await File.WriteAllBytesAsync(file, await NvidiaHttp.GetByteArrayAsync(url));
            await CheckReleaseSumAsync(release, file, Path.GetFileName(file));
            foreach (var t in targets)
            {
                var dir = mod.Dir(t);
                Directory.CreateDirectory(dir);
                await mod.Place(release, file, dir);
                _config.ModVersions[ModVersionKey(mod.Title, t.Name)] = s.Latest;
                Log($"[{mod.Title}] {s.Latest} installed for {t.Name} in {dir}.");
            }
        }
        catch (Exception ex)
        {
            await LocBox.Show(mod.Title + ": " + ex.Message, mod.Title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); } catch (IOException) { /* a temp folder */ }
            s.Busy = false;
            _configService.Save(_config);
            RefreshReleaseMod(s);
        }
    }

    private async Task ReleaseModDeleteAsync(ReleaseModState s)
    {
        if (s.Busy) return;
        var mod = s.Mod;
        var installed = ReleaseModInstalled(mod);
        if (installed.Count == 0) return;
        var what = string.Join(", ", mod.Files.Concat(mod.Folders));
        if (await LocBox.Show($"Remove {mod.Title} ({what}) from: {string.Join(", ", installed.Select(t => t.Name))}? Other mods are not touched.",
                mod.Title, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var errors = new List<string>();
        foreach (var t in installed)
        {
            var dir = mod.Dir(t);
            try
            {
                foreach (var f in mod.Files) ModPackage.Delete(dir, f);
                foreach (var d in mod.Folders.Select(d => Path.Combine(dir, d)).Where(Directory.Exists)) RunnerService.DeleteDirectorySafe(d);
                _config.ModVersions.Remove(ModVersionKey(mod.Title, t.Name));
            }
            catch (Exception ex) { errors.Add(t.Name + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshReleaseMod(s);
        if (errors.Count > 0) await LocBox.Show("Could not delete everything: " + string.Join("; ", errors), mod.Title, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>
    /// When the release has a SHA256SUMS.txt that lists the file, the download must match it (VarIable and FasterMP publish
    /// one). A release without one, or a list without the file, is taken as it is.
    /// </summary>
    private static async Task CheckReleaseSumAsync(JsonElement release, string file, string name)
    {
        if (AssetNamed(release, n => n.Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase)) is not { } sumsUrl) return;
        if (VodkaShaders.ShaFor(await NvidiaHttp.GetStringAsync(sumsUrl), name) is not { } expected) return;
        await using var stream = File.OpenRead(file);
        var actual = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(stream)).ToLowerInvariant();
        if (actual != expected) throw new InvalidDataException($"{name} does not match the release's SHA256SUMS.txt.");
    }

    /// <summary>VarIable Weather Everywhere is in this VODKA-family runner's mods folder: its Weather fix stays off.</summary>
    private bool VarIableLocksWeatherFix() => File.Exists(Path.Combine(CnfFolderPath, "mods", VarIableDll));
}
