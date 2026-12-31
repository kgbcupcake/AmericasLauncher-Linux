// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Homestead comes only from the creator's own release, checked against its SHA256SUMS.txt.</summary>
public sealed class HomesteadPackageTests
{
    private const string Dl = "https://git.gtahub.st/seven/homestead/releases/download/";
    private static string Asset(string name, string url, long size = 1000) => $$"""{"name":"{{name}}","size":{{size}},"browser_download_url":"{{url}}"}""";

    private static string Release(string tag, bool pre, params string[] assets) =>
        $$"""{"tag_name":"{{tag}}","draft":false,"prerelease":{{(pre ? "true" : "false")}},"assets":[{{string.Join(",", assets)}}]}""";

    [Fact]
    public void The_newest_release_with_the_mod_zip_and_sums_is_picked_not_the_pengvin_zip()
    {
        var json = "[" + Release("v0.6.0", false,
                       Asset("Homestead-0.6.0-pengvin.zip", Dl + "v0.6.0/Homestead-0.6.0-pengvin.zip"),
                       Asset("Homestead-0.6.0.zip", Dl + "v0.6.0/Homestead-0.6.0.zip", 52_000_000),
                       Asset("SHA256SUMS.txt", Dl + "v0.6.0/SHA256SUMS.txt"))
                   + "," + Release("v0.5.8", false,
                       Asset("Homestead-0.5.8.zip", Dl + "v0.5.8/Homestead-0.5.8.zip"),
                       Asset("SHA256SUMS.txt", Dl + "v0.5.8/SHA256SUMS.txt")) + "]";
        var r = HomesteadFiles.NewestMod(JsonDocument.Parse(json).RootElement)!;
        Assert.Equal(("v0.6.0", "Homestead-0.6.0.zip", 52_000_000L, false), (r.Tag, r.ZipName, r.Size, r.Prerelease));
        Assert.Equal(Dl + "v0.6.0/SHA256SUMS.txt", r.SumsUrl);
    }

    [Fact]
    public void A_release_without_sums_or_from_another_site_is_skipped()
    {
        var json = "[" + Release("v0.7.0", false, Asset("Homestead-0.7.0.zip", Dl + "v0.7.0/Homestead-0.7.0.zip"))
                   + "," + Release("v0.6.1", false,
                       Asset("Homestead-0.6.1.zip", "https://evil.example/seven/homestead/releases/download/v0.6.1/Homestead-0.6.1.zip"),
                       Asset("SHA256SUMS.txt", Dl + "v0.6.1/SHA256SUMS.txt"))
                   + "," + Release("v0.6.0", false,
                       Asset("Homestead-0.6.0.zip", Dl + "v0.6.0/Homestead-0.6.0.zip"),
                       Asset("SHA256SUMS.txt", Dl + "v0.6.0/SHA256SUMS.txt")) + "]";
        Assert.Equal("v0.6.0", HomesteadFiles.NewestMod(JsonDocument.Parse(json).RootElement)!.Tag);
    }

    private static string Sha(string text) =>
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    /// <summary>A release ZIP as Homestead publishes it: its files and Homestead/MANIFEST.txt listing them.</summary>
    private static string ModZip(string folder, string version, Dictionary<string, string> files, string? tamper = null)
    {
        var manifest = $"Homestead {version} | abc123\n" + string.Concat(files.Select(f =>
            $"{Sha(f.Value)} {System.Text.Encoding.UTF8.GetByteCount(f.Value),10}  {f.Key}\n"));
        var path = Path.Combine(folder, $"Homestead-{version}.zip");
        using var zip = System.IO.Compression.ZipFile.Open(path, System.IO.Compression.ZipArchiveMode.Create);
        foreach (var (name, text) in files.Append(new("Homestead/MANIFEST.txt", manifest)))
            using (var w = new StreamWriter(zip.CreateEntry(name).Open()))
                w.Write(name == tamper ? text + "!" : text);
        return path;
    }

    [Fact]
    public void An_update_replaces_the_listed_files_drops_old_ones_and_keeps_the_players()
    {
        var root = Directory.CreateTempSubdirectory("al-hsinstall-").FullName;
        try
        {
            var mods = Path.Combine(root, "mods");
            var v1 = ModZip(root, "0.5.0", new() { ["homestead.dll"] = "dll 1", ["Homestead/a.tsv"] = "a1", ["Homestead/old.tsv"] = "old" });
            Assert.Equal("0.5.0", HomesteadFiles.Install(v1, mods));
            Assert.True(HomesteadPackage.IsInstalledIn(mods));
            File.WriteAllText(Path.Combine(mods, "Homestead", "homestead.log"), "log");
            File.WriteAllText(Path.Combine(mods, "Other.asi"), "another mod");

            var v2 = ModZip(root, "0.6.0", new() { ["homestead.dll"] = "dll 2", ["Homestead/a.tsv"] = "a2", ["Homestead/new.tsv"] = "new" });
            Assert.Equal("0.6.0", HomesteadFiles.Install(v2, mods));
            Assert.Equal("0.6.0", HomesteadFiles.InstalledVersion(mods));
            Assert.Equal("dll 2", File.ReadAllText(Path.Combine(mods, "homestead.dll")));
            Assert.Equal("a2", File.ReadAllText(Path.Combine(mods, "Homestead", "a.tsv")));
            Assert.True(File.Exists(Path.Combine(mods, "Homestead", "new.tsv")));
            Assert.False(File.Exists(Path.Combine(mods, "Homestead", "old.tsv")));      // only the old list named it
            Assert.True(File.Exists(Path.Combine(mods, "Homestead", "homestead.log"))); // no list names it

            HomesteadFiles.Remove(mods);
            Assert.False(HomesteadPackage.IsInstalledIn(mods));
            Assert.False(Directory.Exists(Path.Combine(mods, "Homestead")));
            Assert.True(File.Exists(Path.Combine(mods, "Other.asi")));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void A_changed_file_in_the_download_stops_the_install_before_the_mods_folder_changes()
    {
        var root = Directory.CreateTempSubdirectory("al-hsinstall-").FullName;
        try
        {
            var mods = Path.Combine(root, "mods");
            Directory.CreateDirectory(mods);
            var bad = ModZip(root, "0.6.0", new() { ["homestead.dll"] = "dll", ["Homestead/a.tsv"] = "a" }, tamper: "Homestead/a.tsv");
            var e = Assert.Throws<InvalidDataException>(() => HomesteadFiles.Install(bad, mods));
            Assert.Contains("Homestead/a.tsv", e.Message);
            Assert.Empty(Directory.EnumerateFileSystemEntries(mods));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void The_newest_x64_fixed_runtime_on_microsofts_page_is_picked()
    {
        // As the page embeds them: JSON with "/" written as \u002F.
        static string Link(string guid, string ver, string arch) =>
            $"\"https:\\u002F\\u002Fmsedge.sf.dl.delivery.mp.microsoft.com\\u002Ffilestreamingservice\\u002Ffiles\\u002F{guid}\\u002FMicrosoft.WebView2.FixedVersionRuntime.{ver}.{arch}.cab\"";
        var page = "<script>" + Link("23187849-6448-4ddb-a795-f73e2e5381e5", "159.0.4402.55", "x64") + ","
                   + Link("ac3b827d-394c-4103-8157-3e1829794589", "159.0.4402.55", "x86") + ","
                   + Link("11111111-2222-3333-4444-555555555555", "158.0.4300.10", "x64") + ","
                   + "\"https:\\u002F\\u002Fevil.example.com\\u002Ffilestreamingservice\\u002Ffiles\\u002F99999999-2222-3333-4444-555555555555\\u002FMicrosoft.WebView2.FixedVersionRuntime.999.0.0.0.x64.cab\"</script>";

        var found = HomesteadPackage.FixedRuntime(page);

        Assert.NotNull(found);
        Assert.Equal(new Version(159, 0, 4402, 55), found!.Value.Version);
        Assert.StartsWith("https://msedge.sf.dl.delivery.mp.microsoft.com/filestreamingservice/files/23187849-", found.Value.Url);
        Assert.EndsWith(".x64.cab", found.Value.Url);
        Assert.Null(HomesteadPackage.FixedRuntime("<html>nothing here</html>"));
    }

    [Fact]
    public void A_cab_is_unpacked_with_cabextract_then_7z_then_bsdtar()
    {
        Assert.Equal("/usr/bin/cabextract", HomesteadPackage.CabTool("a.cab", "/d", n => n == "cabextract" ? "/usr/bin/cabextract" : "/usr/bin/" + n)!.Value.Tool);
        Assert.Equal("/usr/bin/7z", HomesteadPackage.CabTool("a.cab", "/d", n => n == "7z" ? "/usr/bin/7z" : null)!.Value.Tool);
        Assert.Null(HomesteadPackage.CabTool("a.cab", "/d", _ => null));
    }

    [Fact]
    public void The_unpacked_fixed_runtime_is_found_in_the_prefix()
    {
        var prefix = Directory.CreateTempSubdirectory("al-prefix-").FullName;
        try
        {
            Assert.Null(HomesteadPackage.FixedRuntimeFolder(prefix));
            var folder = Path.Combine(HomesteadPackage.FixedRuntimeRoot(prefix), "Microsoft.WebView2.FixedVersionRuntime.159.0.4402.55.x64", "Microsoft.WebView2.FixedVersionRuntime.159.0.4402.55.x64");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "msedgewebview2.exe"), "x");
            Assert.Equal(folder, HomesteadPackage.FixedRuntimeFolder(prefix));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }

    [Fact]
    public void WebView2_is_found_in_the_prefix_only_when_its_runtime_is_there()
    {
        var prefix = Directory.CreateTempSubdirectory("al-prefix-").FullName;
        try
        {
            Assert.False(HomesteadPackage.HasWebView2(prefix));
            var app = Path.Combine(prefix, "drive_c", "Program Files (x86)", "Microsoft", "EdgeWebView", "Application", "131.0.2903.70");
            Directory.CreateDirectory(app);
            Assert.False(HomesteadPackage.HasWebView2(prefix));
            File.WriteAllText(Path.Combine(app, "msedgewebview2.exe"), "x");
            Assert.True(HomesteadPackage.HasWebView2(prefix));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }

    [Fact]
    public void Vodkas_settings_are_written_for_the_setup_only_when_vodka_has_none()
    {
        var roaming = Directory.CreateTempSubdirectory("al-roaming-").FullName;
        try
        {
            Assert.True(HomesteadPackage.WriteVodkaSettings(roaming, "Vodka", @"Z:\home\me\Games\game", @"C:\v\vodka.exe", @"C:\v\data"));
            var file = Path.Combine(roaming, "app.skuza.vodka", "launcher-config.json");
            var json = JsonDocument.Parse(File.ReadAllText(file)).RootElement;
            Assert.Equal(@"Z:\home\me\Games\game", json.GetProperty("paths").GetProperty("gameDir").GetString());
            Assert.Equal(@"C:\v\vodka.exe", json.GetProperty("paths").GetProperty("larpExe").GetString());
            Assert.Equal(@"C:\v\data", json.GetProperty("paths").GetProperty("dataDir").GetString());
            Assert.False(json.GetProperty("launch").GetProperty("disableNativeMods").GetBoolean());

            // Settings that exist (Vodka's own launcher wrote them) are never changed.
            File.WriteAllText(file, "{\"mine\":true}");
            Assert.False(HomesteadPackage.WriteVodkaSettings(roaming, "Vodka", "a", "b", "c"));
            Assert.Equal("{\"mine\":true}", File.ReadAllText(file));
            Assert.True(HomesteadPackage.WriteVodkaSettings(roaming, "Vodka RDNA", "a", "b", "c"));
            Assert.True(File.Exists(Path.Combine(roaming, "app.vglalala.vodka-rdna", "launcher-config.json")));
            Assert.False(HomesteadPackage.WriteVodkaSettings(roaming, "LarpCity", "a", "b", "c"));
        }
        finally { Directory.Delete(roaming, recursive: true); }
    }

    [Fact]
    public void An_install_is_found_by_either_layout()
    {
        var mods = Directory.CreateTempSubdirectory("al-hsmods-").FullName;
        try
        {
            Assert.False(HomesteadPackage.IsInstalledIn(mods));
            File.WriteAllText(Path.Combine(mods, "homestead.dll"), "x");
            Assert.False(HomesteadPackage.IsInstalledIn(mods));            // the dll alone is not Homestead's install
            Directory.CreateDirectory(Path.Combine(mods, "Homestead"));
            Assert.True(HomesteadPackage.IsInstalledIn(mods));             // RC17 on, as on VODKA after RC18's Update
            File.Delete(Path.Combine(mods, "homestead.dll"));
            File.WriteAllText(Path.Combine(mods, "HomesteadStart.dll"), "x");
            Assert.True(HomesteadPackage.IsInstalledIn(mods));             // up to RC16
            Assert.False(HomesteadPackage.IsInstalledIn(Path.Combine(mods, "missing")));
        }
        finally { Directory.Delete(mods, recursive: true); }
    }
}
