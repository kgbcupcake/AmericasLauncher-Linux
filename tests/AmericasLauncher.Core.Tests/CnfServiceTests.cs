// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>CNF: which file of a release is installed, how zips are unpacked, and how settings.ini is edited.</summary>
public sealed class CnfServiceTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("cnf-tests-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    private static JsonElement Json(string json)
    {
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.Clone();
    }

    private static string Asset(string name, long size = 1000) =>
        $$"""{"name":"{{name}}","size":{{size}},"browser_download_url":"https://example.test/{{name}}"}""";

    private static JsonElement Release(string tag, string published, params string[] assets) =>
        Json($$"""{"tag_name":"{{tag}}","published_at":"{{published}}","assets":[{{string.Join(",", assets)}}]}""");

    [Fact]
    public void The_runner_zip_is_larp_zip_else_the_first_zip()
    {
        Assert.Equal("https://example.test/LARP.zip", CnfService.AssetUrl(Release("v1", "", Asset("other.zip"), Asset("LARP.zip"))));
        Assert.Equal("https://example.test/other.zip", CnfService.AssetUrl(Release("v1", "", Asset("notes.txt"), Asset("other.zip"))));
        Assert.Equal("", CnfService.AssetUrl(Release("v1", "", Asset("larp.exe"))));
        Assert.Equal("", CnfService.AssetUrl(Json("""{"tag_name":"v1"}""")));
    }

    /// <summary>A zip in the temp folder with the given entries (a name ending in / is a folder).</summary>
    private string MakeZip(params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".zip");
        using (var zip = ZipFile.Open(path, ZipArchiveMode.Create))
            foreach (var (name, text) in entries)
            {
                var entry = zip.CreateEntry(name);
                if (name.EndsWith('/')) continue;
                using var writer = new StreamWriter(entry.Open());
                writer.Write(text);
            }
        return path;
    }

    [Fact]
    public void A_zip_is_unpacked_over_what_is_there()
    {
        var target = Path.Combine(_dir, "CNF-Larp");
        Directory.CreateDirectory(Path.Combine(target, "bin"));
        File.WriteAllText(Path.Combine(target, "bin", "larp.exe"), "old");
        File.WriteAllText(Path.Combine(target, "game-dir.txt"), "Z:\\games\\vi");

        var count = CnfService.ExtractInto(MakeZip(("bin/larp.exe", "new"), ("empty/", ""), ("series-s.cmd", "bin\\larp.exe"), ("data\\win\\style.txt", "x")), target);

        Assert.Equal(3, count);
        Assert.Equal("new", File.ReadAllText(Path.Combine(target, "bin", "larp.exe")));
        Assert.True(Directory.Exists(Path.Combine(target, "empty")));
        Assert.True(File.Exists(Path.Combine(target, "data", "win", "style.txt")));
        Assert.Equal("Z:\\games\\vi", File.ReadAllText(Path.Combine(target, "game-dir.txt")));   // not in the zip: kept
    }

    [Fact]
    public void A_zip_spelled_in_another_case_writes_to_the_folder_that_is_there()
    {
        var target = Path.Combine(_dir, "CNF-Larp");
        Directory.CreateDirectory(Path.Combine(target, "bin"));
        File.WriteAllText(Path.Combine(target, "bin", "larp.exe"), "old");

        CnfService.ExtractInto(MakeZip(("Bin/LARP.exe", "new")), target);

        Assert.Equal("new", File.ReadAllText(Path.Combine(target, "bin", "larp.exe")));
        Assert.Single(Directory.GetDirectories(target));
        Assert.Single(Directory.GetFiles(Path.Combine(target, "bin")));
    }

    [Theory]
    [InlineData("../outside.txt")]
    [InlineData("bin/../../outside.txt")]
    [InlineData("..\\outside.txt")]
    [InlineData("C:/outside.txt")]
    public void A_zip_cannot_write_outside_the_folder(string name)
    {
        var target = Path.Combine(_dir, "CNF-Larp");
        Assert.Throws<InvalidDataException>(() => CnfService.ExtractInto(MakeZip((name, "x")), target));
        Assert.False(File.Exists(Path.Combine(_dir, "outside.txt")));
    }

    [Theory]
    [InlineData("exit 0", true)]
    [InlineData("  EXIT -1073741819  ", true)]
    [InlineData("\u001b[0mexit 3\r", true)]
    [InlineData("Press any key to continue . . .", true)]
    [InlineData("exit", false)]
    [InlineData("the game will exit 3 times", false)]
    [InlineData("[renderer] exit 0 pending", false)]
    public void The_scripts_last_line_is_recognised(string line, bool expected) =>
        Assert.Equal(expected, CnfService.IsGameExitLine(line));

    private const string Ini = "; made by the game\r\n[picture]\r\nresolution = 1920x1080 ; output\r\nupscaler=dlss\r\n\r\n[untested]\r\ntree_quality = high\r\n";

    [Fact]
    public void Ini_values_are_read_without_their_comments()
    {
        var values = CnfService.ParseIniValues(Ini);
        Assert.Equal("1920x1080", values["resolution"]);
        Assert.Equal("dlss", values["UPSCALER"]);
        Assert.Equal("high", values["tree_quality"]);
        Assert.Equal(3, values.Count);
    }

    [Fact]
    public void A_value_that_is_there_is_replaced_in_place()
    {
        var text = CnfService.SetIniValue(Ini, "picture", "upscaler", "fsr");
        Assert.Equal("fsr", CnfService.ParseIniValues(text)["upscaler"]);
        Assert.Contains("; made by the game\n[picture]\nresolution = 1920x1080 ; output\nupscaler = fsr\n\n[untested]", text);
    }

    [Fact]
    public void A_new_value_goes_to_the_end_of_its_section()
    {
        var text = CnfService.SetIniValue(Ini, "picture", "reflex", "boost");
        Assert.Contains("upscaler=dlss\nreflex = boost\n\n[untested]", text);
    }

    [Fact]
    public void A_missing_section_is_added_at_the_end()
    {
        Assert.Equal("[picture]\nreflex = on", CnfService.SetIniValue("", "picture", "reflex", "on"));
        Assert.EndsWith("a = 1\n\n[untested]\nvrs_enabled = off", CnfService.SetIniValue("[picture]\na = 1", "untested", "vrs_enabled", "off"));
    }

    [Fact]
    public void Every_setting_has_a_default_first_and_its_own_key()
    {
        var all = CnfSettings.Picture.Concat(CnfSettings.Untested).ToList();
        Assert.All(all, s => Assert.Equal("default", s.Default));
        Assert.All(all, s => Assert.Equal(s.Values.Length, s.Values.Select(v => v.Value).Distinct().Count()));
        Assert.Equal(all.Count, all.Select(s => s.Key).Distinct().Count());
    }

    // ---- Larpcity (Community): its FULL builds

    private const long Full = 127L * 1024 * 1024;

    private static string CommunityReleases => $$"""
        [
          {"tag_name":"v1.2.3","assets":[{{Asset("larp-v1.2.3-windows-FULL.zip", Full)}},{{Asset("larp-v1.2.3-windows-UPDATE.zip", 16_000_000)}}]},
          {"tag_name":"v1.2.3-linux.1","prerelease":true,"assets":[{{Asset("larp-v1.2.3-linux.1-linux-FULL.zip", Full)}}]},
          {"tag_name":"v1.2.3-amd.2","prerelease":true,"assets":[{{Asset("larp-v1.2.3-amd.2-windows-amd-FULL.zip", Full)}}]},
          {"tag_name":"v1.2.1","assets":[{{Asset("larp-v1.2.1-linux-FULL.zip", Full)}},{{Asset("larp-v1.2.1-windows-amd-FULL.zip", Full)}},
              {{Asset("larp-v1.2.1-windows-FULL.zip", Full)}},{{Asset("larp-v1.2.1-windows-UPDATE.zip", 16_000_000)}}]},
          {"tag_name":"v1.1.1","draft":true,"assets":[{{Asset("larp-v1.1.1-windows-nvidia-FULL.zip", Full)}}]}
        ]
        """;

    [Fact]
    public void Install_old_lists_the_Windows_and_Linux_builds_with_their_updates_but_no_AMD_build()
    {
        var builds = Json(CommunityReleases).EnumerateArray().SelectMany(CnfService.CommunityBuilds).ToList();
        Assert.Equal(["v1.2.3 Windows FULL", "v1.2.3 Windows UPDATE", "v1.2.3-linux.1 Linux FULL", "v1.2.1 Windows FULL", "v1.2.1 Windows UPDATE", "v1.2.1 Linux FULL"],
            builds.Select(b => b.Label));
        var full = builds[0];
        Assert.False(full.Update);
        Assert.Equal("https://example.test/larp-v1.2.3-windows-UPDATE.zip", full.UpdateUrl);
        Assert.True(builds[1].Update);
        Assert.Equal(full.UpdateUrl, builds[1].Url);
        Assert.Null(builds[2].UpdateUrl);
    }

    [Fact]
    public void A_Linux_build_has_its_own_update_zip()
    {
        var release = Json($$"""{"tag_name":"v1.2.6-linux-rc.2","assets":[{{Asset("larp-v1.2.6-linux-rc.2-linux-FULL.zip", Full)}},{{Asset("larp-v1.2.6-linux-rc.2-linux-UPDATE.zip", 17_000_000)}},{{Asset("sha256.txt")}}]}""");
        var builds = CnfService.CommunityBuilds(release);
        Assert.Equal(["v1.2.6-linux-rc.2 Linux FULL", "v1.2.6-linux-rc.2 Linux UPDATE"], builds.Select(b => b.Label));
        Assert.All(builds, b => Assert.Equal("Linux", b.Platform));
    }

    [Fact]
    public void Install_last_on_Windows_is_the_newest_stable_Windows_build()
    {
        var build = CnfService.PickCommunityLatest(Json(CommunityReleases), linux: false)!;
        Assert.Equal(("v1.2.3", "https://example.test/larp-v1.2.3-windows-FULL.zip"), (build.Tag, build.Url));
    }

    [Fact]
    public void Install_last_on_Linux_is_the_Linux_build_of_that_version()
    {
        var build = CnfService.PickCommunityLatest(Json(CommunityReleases), linux: true)!;
        Assert.Equal(("v1.2.3-linux.1", "https://example.test/larp-v1.2.3-linux.1-linux-FULL.zip"), (build.Tag, build.Url));
        var older = Json(CommunityReleases).EnumerateArray().Skip(3).Take(1).ToList();
        var inRelease = CnfService.PickCommunityLatest(Json("[" + older[0].GetRawText() + "]"), linux: true)!;
        Assert.Equal("v1.2.1 Linux FULL", inRelease.Label);
    }

    [Fact]
    public void Install_last_on_Linux_takes_the_Windows_build_when_there_is_no_Linux_one()
    {
        var releases = Json($$"""[{"tag_name":"v9","assets":[{{Asset("larp-v9-windows-nvidia-FULL.zip", Full)}}]}]""");
        Assert.Equal("v9 Windows FULL", CnfService.PickCommunityLatest(releases, linux: true)!.Label);
        Assert.Null(CnfService.PickCommunityLatest(Json("""{"message":"rate limited"}"""), linux: true));
    }

    [Fact]
    public void An_install_keeps_the_users_saves_mods_and_options()
    {
        var target = Path.Combine(_dir, "keep");
        Directory.CreateDirectory(Path.Combine(target, "data", "T1"));
        File.WriteAllText(Path.Combine(target, "data", "T1", "settings.ini"), "mine");
        File.WriteAllText(Path.Combine(target, "options.ini"), "frame_rate = 40");
        var zip = MakeZip(("Larp/bin/larp.exe", "new"), ("Larp/options.ini", "frame_rate = 60"), ("Larp/data/T1/settings.ini", "theirs"),
            ("Larp/data/T1/new.ini", "added"), ("Larp/mods/readme.txt", "x"));
        Assert.Equal(3, CnfService.ExtractInto(zip, target));
        Assert.Equal("mine", File.ReadAllText(Path.Combine(target, "data", "T1", "settings.ini")));
        Assert.Equal("frame_rate = 40", File.ReadAllText(Path.Combine(target, "options.ini")));
        Assert.Equal("added", File.ReadAllText(Path.Combine(target, "data", "T1", "new.ini")));
        Assert.True(CnfService.IsKeptFile("mods\\a.dll"));
        Assert.False(CnfService.IsKeptFile("bin/options.ini"));
    }

    [Fact]
    public void The_folder_a_full_build_is_wrapped_in_is_left_out()
    {
        Assert.Equal("Larp", CnfService.WrappingFolder(["Larp/", "Larp/bin/larp.exe", "Larp/series-s.cmd", "Larp/linux/run.sh"]));
        Assert.Equal("Larp", CnfService.WrappingFolder(["Larp\\bin\\larp.exe", "Larp\\options.ini"]));
        // An update holds bin/... itself: bin is not a wrapper.
        Assert.Null(CnfService.WrappingFolder(["bin/shader-replace/a.dxil", "bin/larp.exe"]));
        Assert.Null(CnfService.WrappingFolder(["bin/larp.exe", "series-s.cmd"]));
        Assert.Null(CnfService.WrappingFolder(["docs/readme.txt", "docs/linux.md"]));
        Assert.Null(CnfService.WrappingFolder([]));
        // An UPDATE zip has a note next to its Larp folder.
        Assert.Equal("Larp", CnfService.WrappingFolder(["Larp/bin/larp.exe", "INSTALL-UPDATE.txt", "Larp/BUILD.txt"]));

        var target = Path.Combine(_dir, "CNF-Larp");
        var zip = MakeZip(("Larp/", ""), ("Larp/bin/larp.exe", "MZ"), ("Larp/series-s.cmd", "s"), ("Larp/options.ini", "frame_rate = 60"));
        Assert.True(CnfService.HoldsRunner(zip));
        Assert.Equal(3, CnfService.ExtractInto(zip, target));
        Assert.True(File.Exists(Path.Combine(target, "bin", "larp.exe")));
        Assert.True(File.Exists(Path.Combine(target, "series-s.cmd")));
        Assert.False(Directory.Exists(Path.Combine(target, "Larp")));
    }

    [Fact]
    public void A_zip_without_larp_exe_is_not_the_runner()
    {
        Assert.True(CnfService.HoldsRunner(MakeZip(("bin/LARP.EXE", "MZ"), ("series-x.cmd", "x"))));
        Assert.False(CnfService.HoldsRunner(MakeZip(("bin/shader-replace/a.dxil", "x"))));
        Assert.False(CnfService.HoldsRunner(MakeZip(("holiday/photo.jpg", "x"))));
    }

    // ---- VODKA (github.com/skuza-oss/vodka): vodka-win64.zip is flat, vodka.exe at the top

    [Fact]
    public void A_vodka_zip_holds_vodka_exe_at_the_top()
    {
        var zip = MakeZip(("vodka.exe", "MZ"), ("vodka-launcher.exe", "MZ"), ("shader-replace/a.dxil", "x"));
        Assert.True(CnfService.HoldsRunner(zip, CnfService.VodkaExe));
        Assert.False(CnfService.HoldsRunner(zip));
        Assert.False(CnfService.HoldsRunner(MakeZip(("bin/larp.exe", "MZ")), CnfService.VodkaExe));
        var target = Path.Combine(_dir, "CNF-Vodka");
        Assert.Equal(3, CnfService.ExtractInto(zip, target));
        Assert.True(File.Exists(Path.Combine(target, "vodka.exe")));
    }

    [Fact]
    public void The_vodka_zip_is_picked_by_name()
    {
        var release = Release("v0.5.5", "", Asset("other.zip"), Asset("vodka-win64.zip"), Asset("SHA256SUMS.txt"));
        Assert.Equal("https://example.test/vodka-win64.zip", CnfService.AssetUrl(release, CnfService.VodkaZipName));
    }

    [Fact]
    public void Vodka_starts_with_its_own_folders_and_leaves_the_frame_rate_to_settings_ini()
    {
        var v = CnfService.PlanVodkaStart("C:\\VODKA\\", Game, seriesS: true);
        Assert.Equal($"run \"{Game}\" --execute --console series-s", v.Arguments);
        Assert.Equal("C:\\VODKA\\dlss", v.Environment["LARP_DLSS_PATH"]);
        Assert.Equal("C:\\VODKA\\data", v.Environment["LARP_DATA_DIR"]);
        Assert.False(v.Environment.ContainsKey("LARP_FRAME_RATE"));
        Assert.Equal($"run \"{Game}\" --execute", CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false).Arguments);
    }

    [Fact]
    public void Vodka_starts_without_streamline_when_dlss_frame_generation_is_off()
    {
        var on = CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false);
        Assert.Equal("C:\\VODKA\\streamline", on.Environment["LARP_STREAMLINE_DIR"]);
        Assert.Equal("C:\\VODKA\\mfg\\MFGUnlocker.dll", on.Environment["LARP_MFG_UNLOCKER"]);

        var off = CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false, streamline: false);
        Assert.Equal("C:\\VODKA\\streamline-off", off.Environment["LARP_STREAMLINE_DIR"]);
        Assert.False(off.Environment.ContainsKey("LARP_MFG_UNLOCKER"));
        Assert.Equal("C:\\VODKA\\dlss", off.Environment["LARP_DLSS_PATH"]);
    }

    [Fact]
    public void Uninstall_removes_the_runner_and_keeps_saves_mods_and_the_players_ini_files()
    {
        var root = Directory.CreateTempSubdirectory("cnf-uninstall-").FullName;
        try
        {
            foreach (var dir in new[] { "bin", "cache", "logs", "dlss", "data/7952987A/saves", "mods/a" })
                Directory.CreateDirectory(Path.Combine(root, dir));
            foreach (var file in new[] { "vodka.exe", "bin/larp.exe", "cache/p.bin", "data/7952987A/saves/s0", "mods/a/m.txt",
                         "options.ini", "controls.ini", "game-dir.txt", "README.md" })
                File.WriteAllText(Path.Combine(root, file), "x");

            var names = CnfService.UninstallEntries(root).Select(Path.GetFileName).ToArray();
            Assert.Equal(new[] { "README.md", "bin", "cache", "dlss", "logs", "vodka.exe" }, names);

            CnfService.Uninstall(root);
            Assert.Equal(new[] { "controls.ini", "data", "game-dir.txt", "mods", "options.ini" },
                Directory.EnumerateFileSystemEntries(root).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray());
            Assert.True(File.Exists(Path.Combine(root, "data/7952987A/saves/s0")));
            Assert.Empty(CnfService.UninstallEntries(Path.Combine(root, "not-there")));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    /// <summary>
    /// What VODKA's folder held when an uninstall deleted the mod setup VODKA Linux runs with: VISE and its loader,
    /// plugins, scripts, Leonida Exchange, key bindings, a mod's file beside the exe, and the runtimes.
    /// </summary>
    private static string VodkaFolderWithMods()
    {
        var root = Directory.CreateTempSubdirectory("cnf-uninstall-mods-").FullName;
        foreach (var dir in new[] { "plugins", "scripts/phone_kit", "packages", "profiles", "LeonidaExchange", "Leonida-backups",
                     "companion-gta6_rpc", "vise-backup-0.8.0", "D3D12", "dlss", "fsr", "cache", "linux", "data", "mods" })
            Directory.CreateDirectory(Path.Combine(root, dir));
        foreach (var file in new[] { "vodka.exe", "vodka-launcher.exe", "README.md", "vise_core.dll", "vise.ini", ".vise-manage-manifest.json",
                     "xinput1_4.dll", "xinput1_4.dll.pre-vise.bak", "bindings.ini", "RTX40MFG-UI.ini", "LeonidaExchange.history",
                     "SDL3.dll", "unlocker_original.dll", "plugins/drug-inv.asi", "scripts/drug_phone.luau" })
            File.WriteAllText(Path.Combine(root, file), "x");
        return root;
    }

    [Fact]
    public void Uninstall_keeps_the_mod_setup_and_the_files_mods_installed()
    {
        var root = VodkaFolderWithMods();
        try
        {
            // unlocker_original.dll was put beside the exe by a mod: the install record says so.
            var modFiles = new[] { Path.Combine(root, "unlocker_original.dll"), Path.Combine(root, "plugins", "drug-inv.asi"), "/elsewhere/x.dll" };
            var removed = CnfService.UninstallEntries(root, modFiles).Select(Path.GetFileName).ToArray();
            Assert.Equal(new[] { "D3D12", "README.md", "SDL3.dll", "cache", "dlss", "fsr", "linux", "vodka-launcher.exe", "vodka.exe" }, removed);

            CnfService.Uninstall(root, modFiles);
            foreach (var kept in new[] { "vise_core.dll", "vise.ini", "xinput1_4.dll", "bindings.ini", "RTX40MFG-UI.ini",
                         "unlocker_original.dll", "plugins/drug-inv.asi", "scripts/drug_phone.luau", "LeonidaExchange.history" })
                Assert.True(File.Exists(Path.Combine(root, kept)), kept);
            Assert.False(File.Exists(Path.Combine(root, "vodka.exe")));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void A_folder_another_runner_runs_from_keeps_its_runtimes_too()
    {
        var root = VodkaFolderWithMods();
        try
        {
            var removed = CnfService.UninstallEntries(root, usedByFork: true).Select(Path.GetFileName).ToArray();
            Assert.Equal(new[] { "README.md", "cache", "linux", "unlocker_original.dll", "vodka-launcher.exe", "vodka.exe" }, removed);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void Vodka_options_not_chosen_are_left_to_vodka()
    {
        var v = CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false);
        foreach (var key in new[] { "LARP_RT", "LARP_WEATHER_FIX", "LARP_VSYNC", "LARP_NO_TEARING", "LARP_ASYNC_COMPUTE", "LARP_RAIN_FIX" })
            Assert.False(v.Environment.ContainsKey(key));
        Assert.Equal($"run \"{Game}\" --execute", v.Arguments);
        Assert.Equal("C:\\VODKA\\xess", v.Environment["LARP_XESS_PATH"]);
    }

    [Fact]
    public void Vodka_options_write_their_on_and_off_values_and_skip_intro_goes_after_the_dashes()
    {
        var choices = new Dictionary<string, bool>
        {
            ["LARP_RT"] = false, ["LARP_WEATHER_FIX"] = true, ["LARP_VSYNC"] = true, ["LARP_NO_TEARING"] = false,
            ["LARP_ASYNC_COMPUTE"] = false, ["LARP_RAIN_FIX"] = true, [CnfService.VodkaSkipIntroKey] = true,
        };
        var v = CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: true, options: choices);
        Assert.Equal("off", v.Environment["LARP_RT"]);
        Assert.Equal("1", v.Environment["LARP_WEATHER_FIX"]);
        Assert.Equal("1", v.Environment["LARP_VSYNC"]);
        Assert.Equal("1", v.Environment["LARP_NO_TEARING"]);      // tearing not allowed
        Assert.Equal("0", v.Environment["LARP_ASYNC_COMPUTE"]);
        Assert.Equal("1", v.Environment["LARP_RAIN_FIX"]);
        Assert.Equal($"run \"{Game}\" --execute --console series-s -- -skipToIIS", v.Arguments);

        var back = new Dictionary<string, bool> { ["LARP_RT"] = true, ["LARP_NO_TEARING"] = true, ["LARP_ASYNC_COMPUTE"] = true, ["LARP_RAIN_FIX"] = true };
        var r = CnfService.PlanVodkaStart("C:\\RDNA", Game, seriesS: false, options: back, rainFix: false);
        Assert.Equal("hardware", r.Environment["LARP_RT"]);
        Assert.False(r.Environment.ContainsKey("LARP_NO_TEARING"));
        Assert.False(r.Environment.ContainsKey("LARP_ASYNC_COMPUTE"));
        Assert.False(r.Environment.ContainsKey("LARP_RAIN_FIX"));   // Vodka-RDNA has no rain fix
        Assert.DoesNotContain("-skipToIIS", r.Arguments);
        Assert.True(CnfService.VodkaOptionOn(CnfService.VodkaOptions[0], null));   // ray tracing: on by default

        // VODKA turns its rain fix on unless told 0, so off must reach it as "0", and the toggle starts on as VODKA does.
        var noRain = CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false,
            options: new Dictionary<string, bool> { ["LARP_RAIN_FIX"] = false });
        Assert.Equal("0", noRain.Environment["LARP_RAIN_FIX"]);
        Assert.True(CnfService.VodkaOptionOn(CnfService.VodkaOptions.First(o => o.Key == "LARP_RAIN_FIX"), null));
    }

    [Fact]
    public void Vodka_performance_options_reach_the_environment_and_stay_out_of_the_grid()
    {
        Assert.DoesNotContain(CnfService.VodkaOptions, o => CnfService.VodkaPerformanceOptions.Any(p => p.Key == o.Key));
        var low = CnfService.VodkaProfiles.First(p => p.Id == "low-vram");
        var env = CnfService.PlanVodkaStart("C:\\V", Game, seriesS: true, options: low.Choices).Environment;
        Assert.False(env.ContainsKey("LARP_DLSS_KEEP_SR"));          // not named by the profile: left to VODKA
        Assert.Equal("0", env["LARP_RR_PREWARM_SR"]);
        Assert.Equal("1", env["LARP_LAZY_PIPELINES"]);
        Assert.Equal("2", env["LARP_IN_WORLD_PIPELINE_WORKERS"]);
        Assert.Equal("768", env["LARP_HOST_RAM_FLOOR_MB"]);
        Assert.False(env.ContainsKey("LARP_KEEP_GRAPHICS_PIPELINES"));
        var fx = CnfService.PlanVodkaStart("C:\\V", Game, seriesS: true, options: CnfService.VodkaProfiles.First(p => p.Id == "few-effects").Choices).Environment;
        Assert.Equal("0", fx["LARP_HEAT_HAZE"]);
        Assert.Equal("0", fx["LARP_DEPTH_OF_FIELD"]);

        var panel = CnfService.PlanVodkaStart("C:\\V", Game, seriesS: true, options: new Dictionary<string, bool> { ["LARP_PERF_OVERLAY"] = true }).Environment;
        Assert.Equal("mini", panel["LARP_PERF_OVERLAY"]);
        var panelOff = CnfService.PlanVodkaStart("C:\\V", Game, seriesS: true, options: new Dictionary<string, bool> { ["LARP_PERF_OVERLAY"] = false }).Environment;
        Assert.False(panelOff.ContainsKey("LARP_PERF_OVERLAY"));   // turned off again: left out, so the panel starts off

        var none = CnfService.PlanVodkaStart("C:\\V", Game, seriesS: true).Environment;   // nothing chosen: all left to VODKA
        // ...except LARP_LAZY_PIPELINES=0, upstream v3.5.1's start default (CnfService.ApplyVodkaDefaults).
        Assert.All(CnfService.VodkaPerformanceOptions.Where(o => o.Key != "LARP_LAZY_PIPELINES"), o => Assert.False(none.ContainsKey(o.Key)));
        Assert.Equal("0", none["LARP_LAZY_PIPELINES"]);
    }
    [Fact]
    public void Gimzzy_starts_as_its_launch_script_does()
    {
        const string defaults = "# comment\nLARP_SLFG_MATRICES=1\nLARP_AUDIO_BUFFER_MS = 250\nNOT_LARP=1\n";
        var g = CnfService.PlanGimzzyStart("frame_rate = 40\nstream_budget = 2000\nray_tracing = reduced ; less\nunknown = x\n", defaults,
            "C:\\CNF-Gimzzy\\", Game, seriesS: true, hasMfg: true);
        Assert.Equal($"run \"{Game}\" --execute --console series-s --stream-budget 2000 -- -skipToIIS", g.Arguments);
        Assert.Equal("40", g.FrameRate);
        Assert.Equal("1", g.Environment["LARP_SLFG_MATRICES"]);
        Assert.Equal("250", g.Environment["LARP_AUDIO_BUFFER_MS"]);
        Assert.False(g.Environment.ContainsKey("NOT_LARP"));
        Assert.Equal("reduced", g.Environment["LARP_RAY_TRACING"]);
        Assert.Equal("C:\\CNF-Gimzzy\\cache", g.Environment["LARP_CACHE_DIR"]);
        Assert.Equal("C:\\CNF-Gimzzy\\data", g.Environment["LARP_DATA_DIR"]);
        Assert.Equal("C:\\CNF-Gimzzy\\bin\\bindings.ini", g.Environment["LARP_MNK_BINDINGS"]);
        Assert.Equal("C:\\CNF-Gimzzy\\bin\\dlss", g.Environment["LARP_DLSS_PATH"]);
        Assert.Equal("C:\\CNF-Gimzzy\\bin\\mfg\\MFGUnlocker.dll", g.Environment["LARP_MFG_UNLOCKER_DLL"]);
        Assert.False(g.Environment.ContainsKey("LARP_SUBRENDER_WORKERS"));
    }

    [Fact]
    public void Gimzzy_performance_switch_turned_off_drops_its_extra_env_variables()
    {
        const string defaults = "LARP_COMPILE_ASYNC=1\nLARP_URGENT_THREADS=1\nLARP_URGENT_HELP=1\nLARP_ASYNC_GRACE=8\nLARP_KEEP_SIBLINGS=1\nLARP_SLFG_MATRICES=1\nLARP_AUDIO_BUFFER_MS=250\n";
        var off = new Dictionary<string, bool> { ["LARP_COMPILE_ASYNC"] = false, ["LARP_SLFG_MATRICES"] = false };
        var env = CnfService.PlanGimzzyStart("", defaults, "C:\\G", Game, false, performance: off).Environment;
        foreach (var key in new[] { "LARP_COMPILE_ASYNC", "LARP_URGENT_THREADS", "LARP_URGENT_HELP", "LARP_ASYNC_GRACE", "LARP_KEEP_SIBLINGS" })
            Assert.False(env.ContainsKey(key), key);
        Assert.Equal("0", env["LARP_SLFG_MATRICES"]);
        Assert.Equal("250", env["LARP_AUDIO_BUFFER_MS"]);   // never chosen: left to the file

        // On without the defaults file (a personal extra-env.txt without them): the whole set is put in.
        var on = CnfService.PlanGimzzyStart("", "", "C:\\G", Game, false, performance: new Dictionary<string, bool> { ["LARP_COMPILE_ASYNC"] = true }).Environment;
        Assert.Equal("8", on["LARP_ASYNC_GRACE"]);
        Assert.Equal("1", on["LARP_COMPILE_ASYNC"]);
    }

    [Fact]
    public void Larpcity_performance_choices_go_into_its_start()
    {
        var choices = new Dictionary<string, bool> { ["LARP_TEXTURE_DETAIL"] = true, ["LARP_KEEP_DRAWN_PIPELINES"] = false, ["LARP_DSP_REVERB"] = true };
        var env = CnfService.PlanStart("", "C:\\L", Game, false, performance: choices).Environment;
        Assert.Equal("1", env["LARP_TEXTURE_DETAIL"]);
        Assert.Equal("0", env["LARP_KEEP_DRAWN_PIPELINES"]);
        Assert.False(env.ContainsKey("LARP_DSP_REVERB"));   // on is Larpcity's own default: nothing set
        Assert.False(CnfService.PlanStart("", "C:\\L", Game, false).Environment.ContainsKey("LARP_TEXTURE_DETAIL"));
    }

    [Fact]
    public void Vodka_rdna_uses_its_own_performance_switches()
    {
        var choices = new Dictionary<string, bool> { ["LARP_GUARD_RT_DISPATCH"] = true, ["LARP_DLSS_KEEP_SR"] = true };
        var rdna = CnfService.PlanVodkaStart("C:\\R", Game, false, streamline: false, options: choices,
            performance: CnfService.PerformanceFor(CnfRunner.VodkaRdna).Options).Environment;
        Assert.Equal("1", rdna["LARP_GUARD_RT_DISPATCH"]);
        Assert.False(rdna.ContainsKey("LARP_DLSS_KEEP_SR"));   // VODKA's NVIDIA switch is not RDNA's
        var vodka = CnfService.PlanVodkaStart("C:\\V", Game, false, options: choices).Environment;
        Assert.Equal("1", vodka["LARP_DLSS_KEEP_SR"]);
    }

    [Theory]
    [InlineData(CnfRunner.Vodka)]
    [InlineData(CnfRunner.VodkaRdna)]
    [InlineData(CnfRunner.Community)]
    [InlineData(CnfRunner.Gimzzy)]
    [InlineData(CnfRunner.Original)]
    [InlineData(CnfRunner.Lmb)]
    public void Each_performance_page_has_unique_switches_and_its_default_profile_first(CnfRunner runner)
    {
        var page = CnfService.PerformanceFor(runner, "X", CnfService.CheckedVariables.ToHashSet());
        Assert.Equal(page.Options.Length, page.Options.Select(o => o.Key).Distinct().Count());
        Assert.Equal("default", page.Profiles[0].Id);
        Assert.Same(page.Profiles[0], CnfService.MatchingProfile(page, null));
        foreach (var profile in page.Profiles)
            Assert.All(profile.Choices.Keys, k => Assert.Contains(page.Options, o => o.Key == k));
    }

    [Theory]
    [InlineData(CnfRunner.Original)]
    [InlineData(CnfRunner.MiniXs)]
    [InlineData(CnfRunner.Bogdy)]
    [InlineData(CnfRunner.Lmb)]
    public void Other_runners_get_the_shared_switches_their_exe_reads(CnfRunner runner)
    {
        Assert.Empty(CnfService.PerformanceFor(runner, "X").Options);   // not installed: nothing offered
        var reads = new HashSet<string> { "LARP_TEXTURE_DETAIL", "LARP_PERF_OVERLAY", "LARP_NO_TEARING" };
        var page = CnfService.PerformanceFor(runner, "X", reads);
        Assert.Equal(["LARP_TEXTURE_DETAIL", "LARP_PERF_OVERLAY"], page.Options.Select(o => o.Key));
        Assert.Equal("X default", page.Profiles[0].Name);
        Assert.Contains(page.Profiles, p => p.Id == "low-vram");      // its one switch is there
        Assert.DoesNotContain(page.Profiles, p => p.Id == "smooth");  // its switches are not
        Assert.Equal(["LARP_NO_TEARING"], CnfService.GameOptionsFor(reads).Select(o => o.Key));
    }

    [Fact]
    public void Exe_check_finds_whole_names_also_when_run_together()
    {
        var bytes = System.Text.Encoding.ASCII.GetBytes("xxLARP_RT_WHOLE\0LARP_ALIAS_SHARELARP_PACK_COPIES\0LARP_HDR_MAX_NITS");
        Assert.True(CnfService.Names(bytes, "LARP_ALIAS_SHARE"));
        Assert.True(CnfService.Names(bytes, "LARP_PACK_COPIES"));
        Assert.True(CnfService.Names(bytes, "LARP_HDR_MAX_NITS"));
        Assert.False(CnfService.Names(bytes, "LARP_RT"));    // only a longer name starts with it
        Assert.False(CnfService.Names(bytes, "LARP_HDR"));
    }

    [Fact]
    public void Env_ini_keeps_the_players_lines_and_replaces_the_launchers()
    {
        var switches = CnfService.LarpPerformanceOptions;
        var values = CnfService.EnvIniValues(switches, new Dictionary<string, bool> { ["LARP_TEXTURE_DETAIL"] = true, ["LARP_DSP_REVERB"] = false }, "1920x1080");
        var once = CnfService.WithEnvIniValues("LARP_MINE = 1\n", values);
        Assert.Contains("LARP_MINE = 1\n", once);
        Assert.Contains("LARP_TEXTURE_DETAIL = 1 " + CnfService.EnvIniMark, once);
        Assert.Contains("LARP_DSP_REVERB = 0 " + CnfService.EnvIniMark, once);
        Assert.Contains("LARP_RESOLUTION = 1920x1080 " + CnfService.EnvIniMark, once);
        var again = CnfService.WithEnvIniValues(once, []);
        Assert.Equal("LARP_MINE = 1\n", again);
    }

    [Fact]
    public void Larpcity_resolution_only_as_a_series_s()
    {
        Assert.Equal("1920x1080", CnfService.PlanStart("", "C:\\L", Game, true, resolution: "1920x1080").Environment["LARP_RESOLUTION"]);
        Assert.False(CnfService.PlanStart("", "C:\\L", Game, false, resolution: "1920x1080").Environment.ContainsKey("LARP_RESOLUTION"));
    }

    [Fact]
    public void Gimzzy_core_ultra_gets_five_recording_threads_unless_options_ini_says_otherwise()
    {
        Assert.Equal("5", CnfService.PlanGimzzyStart("", null, "C:\\G", Game, false, coreUltra: true).Environment["LARP_SUBRENDER_WORKERS"]);
        Assert.Equal("7", CnfService.PlanGimzzyStart("recording_threads = 7", null, "C:\\G", Game, false, coreUltra: true).Environment["LARP_SUBRENDER_WORKERS"]);
        var plain = CnfService.PlanGimzzyStart("keyboard = off\ngraphics = ultra\nshader_wait = skip", null, "C:\\G", Game, false, intro: true);
        Assert.False(plain.Environment.ContainsKey("LARP_MNK_BINDINGS"));
        Assert.Equal("ultra", plain.Environment["LARP_GRAPHICS"]);
        Assert.Equal("0", plain.Environment["LARP_PIPELINE_STARTUP_WAIT"]);
        Assert.EndsWith(" --", plain.Arguments);
        Assert.Throws<InvalidDataException>(() => CnfService.PlanGimzzyStart("ray_tracing = maybe", null, "C:\\G", Game, false));
    }

    [Fact]
    public void Title_watchdog_is_left_on_unless_the_player_turns_it_off()
    {
        const string key = "LARP_TITLE_WATCHDOG";
        Assert.False(CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false).Environment.ContainsKey(key));
        Assert.False(CnfService.PlanMiniXsStart("C:\\MiniXS", Game, seriesS: false).Environment.ContainsKey(key));
        Assert.False(CnfService.PlanStart("", Home, Game, seriesS: true).Environment.ContainsKey(key));

        Assert.Equal("0", CnfService.PlanVodkaStart("C:\\VODKA", Game, seriesS: false, watchdogOff: true).Environment[key]);
        Assert.Equal("0", CnfService.PlanMiniXsStart("C:\\MiniXS", Game, seriesS: false, watchdogOff: true).Environment[key]);
        Assert.Equal("0", CnfService.PlanStart("", Home, Game, seriesS: true, watchdogOff: true).Environment[key]);
    }

    [Theory]
    [InlineData("off", "dlss", false)]
    [InlineData("default", "default", false)]
    [InlineData("2x", "fsr", false)]
    [InlineData("2x", "xess", false)]
    [InlineData("2x", "default", true)]
    [InlineData("3x", "dlss", true)]
    public void Dlss_frame_generation_is_read_from_settings_ini(string generation, string generator, bool wanted)
    {
        var ini = CnfService.ParseIniValues($"upscaler = dlss\nframe_generation = {generation}\nframe_generator = {generator}\n");
        Assert.Equal(wanted, CnfService.WantsDlssFrameGeneration(ini));
    }

    [Fact]
    public void MiniXs_is_a_bare_exe_with_a_sha256_file_and_starts_with_play()
    {
        var release = Release("v2.1.2", "", Asset("MiniXS.exe.sha256"), Asset("MiniXS.exe"));
        Assert.Equal("https://example.test/MiniXS.exe", CnfService.NamedAssetUrl(release, CnfService.MiniXsExe));
        Assert.Equal("", CnfService.NamedAssetUrl(Release("v1", "", Asset("other.exe")), CnfService.MiniXsExe));
        var hash = new string('A', 64);
        Assert.Equal(new string('a', 64), CnfService.ParseSha256(hash + "  MiniXS.exe\n"));
        Assert.Equal("", CnfService.ParseSha256("not a hash"));
        var m = CnfService.PlanMiniXsStart("C:\\MiniXS\\", Game, seriesS: false);
        Assert.Equal($"play \"{Game}\" --series-x", m.Arguments);
        Assert.Equal("C:\\MiniXS\\data", m.Environment["LARP_DATA_DIR"]);
        Assert.Equal($"play \"{Game}\" --series-s", CnfService.PlanMiniXsStart("C:\\MiniXS", Game, seriesS: true).Arguments);
    }

    // ---- starting larp.exe without the PowerShell script (Proton)

    private const string Home = "C:\\users\\steamuser\\AppData\\Local\\CNF-Larp";
    private const string Game = "Z:\\games\\GTA VI\\game_scarlett_master.exe";

    [Fact]
    public void The_start_is_what_launch_ps1_starts()
    {
        var x = CnfService.PlanStart("", Home, Game, seriesS: false);
        Assert.Equal($"run \"{Game}\" --execute -- -skipToIIS", x.Arguments);
        Assert.Equal(Home + "\\cache", x.Environment["LARP_CACHE_DIR"]);
        Assert.Equal(Home + "\\data", x.Environment["LARP_DATA_DIR"]);
        Assert.Equal(Home + "\\bin\\dlss", x.Environment["LARP_DLSS_PATH"]);
        Assert.Equal(Home + "\\bin\\fsr", x.Environment["LARP_FSR_PATH"]);
        Assert.Equal("60", x.Environment["LARP_FRAME_RATE"]);

        var s = CnfService.PlanStart("; comment\r\nframe_rate = 40 ; cap\r\nSTREAM_BUDGET = 2000\r\n", Home + "\\", Game, seriesS: true, intro: true);
        Assert.Equal($"run \"{Game}\" --execute --console series-s --stream-budget 2000 --", s.Arguments);
        Assert.Equal("40", s.Environment["LARP_FRAME_RATE"]);
        Assert.Equal(Home + "\\cache", s.Environment["LARP_CACHE_DIR"]);
        // The game's path stays one argument although it has a space in it.
        Assert.Equal(Game, AmericasLauncher.Platform.CommandLine.Split(s.Arguments)[1]);
    }

    [Theory]
    [InlineData("frame_rate = 144")]
    [InlineData("stream_budget = lots")]
    [InlineData("stream_budget = 0")]
    [InlineData("resolution = 4k")]
    [InlineData("frame_rate")]
    public void An_options_ini_the_script_refuses_is_refused(string options) =>
        Assert.Throws<InvalidDataException>(() => CnfService.PlanStart(options, Home, Game, seriesS: false));

    [Fact]
    public void An_update_zip_unpacks_into_the_folder_and_leaves_its_note_out()
    {
        var target = Path.Combine(_dir, "update-target");
        var zip = MakeZip(("INSTALL-UPDATE.txt", "read me"), ("Larp/bin/larp.exe", "new"), ("Larp/BUILD.txt", "LarpCity v2 - Windows NVIDIA (UPDATE)"));
        Assert.Equal(2, CnfService.ExtractInto(zip, target));
        Assert.Equal("new", File.ReadAllText(Path.Combine(target, "bin", "larp.exe")));
        Assert.False(File.Exists(Path.Combine(target, "INSTALL-UPDATE.txt")));
        Assert.False(Directory.Exists(Path.Combine(target, "Larp")));
        Assert.True(CnfService.HoldsRunner(zip));
    }

    private string FullInstall(string name, string buildLine, bool withDlss = true)
    {
        var folder = Path.Combine(_dir, name);
        Directory.CreateDirectory(Path.Combine(folder, "bin"));
        File.WriteAllText(Path.Combine(folder, "bin", "larp.exe"), "x");
        File.WriteAllText(Path.Combine(folder, "BUILD.txt"), buildLine + "\nOfficial LarpCity builds ...");
        foreach (var dir in withDlss ? new[] { "dlss", "fsr", "D3D12" } : new[] { "fsr", "D3D12" })
        {
            Directory.CreateDirectory(Path.Combine(folder, "bin", dir));
            File.WriteAllText(Path.Combine(folder, "bin", dir, "a.dll"), "x");
        }
        return folder;
    }

    [Fact]
    public void The_update_zip_only_goes_over_a_full_build_of_the_same_platform()
    {
        var windows = FullInstall("win", "LarpCity v1.2.4 - Windows NVIDIA (FULL)");
        Assert.True(CnfService.CommunityCanUpdate(windows, "Windows"));
        Assert.False(CnfService.CommunityCanUpdate(windows, "Linux"));

        var linux = FullInstall("lin", "LarpCity v1.2.6-linux-rc.2 - Linux/Proton [Test] (FULL)");
        Assert.True(CnfService.CommunityCanUpdate(linux, "Linux"));
        Assert.False(CnfService.CommunityCanUpdate(linux, "Windows"));

        Assert.False(CnfService.CommunityCanUpdate(FullInstall("amd", "LARP v1.2.3 (FULL - Windows AMD)"), "Windows"));
        Assert.False(CnfService.CommunityCanUpdate(FullInstall("nodlss", "LarpCity v1.2.4 - Windows NVIDIA (FULL)", withDlss: false), "Windows"));
        Assert.False(CnfService.CommunityCanUpdate(Path.Combine(_dir, "missing"), "Windows"));
    }

    [Theory]
    [InlineData("# Changelog\n\n## 0.7.5 - 1-click Reflex 2 Frame Warp runtime installer\n\n- x\n\n## 0.7.4 - older\n", "v0.7.5")]
    [InlineData("## v0.7.6 - Driving texture streaming\n", "v0.7.6")]
    [InlineData("## 1.10.2\n", "v1.10.2")]
    [InlineData("# Changelog\n\n## Unreleased\n\n## 0.7.5 - later heading is not read\n", "")]
    [InlineData("# Changelog\n\nNo releases yet.\n", "")]
    public void InstalledVodkaTagReadsTheFirstChangelogHeading(string changelog, string expected)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_dir, "vodka")).FullName;
        File.WriteAllText(Path.Combine(folder, "CHANGELOG.md"), changelog);
        Assert.Equal(expected, CnfService.InstalledVodkaTag(folder));
    }

    [Fact]
    public void InstalledVodkaTagIsEmptyWithoutAChangelog()
    {
        Assert.Equal("", CnfService.InstalledVodkaTag(Path.Combine(_dir, "missing")));
        Assert.Equal("", CnfService.InstalledVodkaTag(Directory.CreateDirectory(Path.Combine(_dir, "empty")).FullName));
    }
}
