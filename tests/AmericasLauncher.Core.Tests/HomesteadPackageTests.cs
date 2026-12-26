// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Homestead comes only from the creator's own release, checked against its SHA256SUMS.txt.</summary>
public sealed class HomesteadPackageTests
{
    private const string Dl = "https://git.gtahub.st/seven/homestead/releases/download/";
    private const string InstallerDl = "https://git.gtahub.st/seven/homestead-installer/releases/download/";

    private static string Asset(string name, string url, long size = 1000) => $$"""{"name":"{{name}}","size":{{size}},"browser_download_url":"{{url}}"}""";

    private static string Release(string tag, bool pre, params string[] assets) =>
        $$"""{"tag_name":"{{tag}}","draft":false,"prerelease":{{(pre ? "true" : "false")}},"assets":[{{string.Join(",", assets)}}]}""";

    [Fact]
    public void Current_standalone_installer_is_selected_from_its_own_repository()
    {
        var json = "[" + Release("app-v1.2.0", false,
                       Asset("Homestead.exe", InstallerDl + "app-v1.2.0/Homestead.exe", 6291456),
                       Asset("SHA256SUMS.txt", InstallerDl + "app-v1.2.0/SHA256SUMS.txt"))
                   + "," + Release("app-v1.1.0", false,
                       Asset("Homestead.exe", InstallerDl + "app-v1.1.0/Homestead.exe", 6000000),
                       Asset("SHA256SUMS.txt", InstallerDl + "app-v1.1.0/SHA256SUMS.txt")) + "]";

        var release = HomesteadPackage.NewestInstaller(JsonDocument.Parse(json).RootElement);

        Assert.NotNull(release);
        Assert.Equal("app-v1.2.0", release!.Tag);
        Assert.Equal("Homestead.exe", release.ZipName);
        Assert.True(release.IsSetup);
        Assert.Null(HomesteadPackage.NewestInstaller(JsonDocument.Parse("[" + Release("app-v1.3.0", false,
            Asset("Homestead.exe", Dl + "app-v1.3.0/Homestead.exe", 1000),
            Asset("SHA256SUMS.txt", InstallerDl + "app-v1.3.0/SHA256SUMS.txt")) + "]").RootElement));
    }

    [Fact]
    public void The_newest_release_with_one_windows_zip_and_sums_is_picked()
    {
        var json = "[" + Release("v0.2.0-rc.13", true,
                       Asset("Homestead-0.2.0-rc.13-windows-x64.zip", Dl + "v0.2.0-rc.13/Homestead-0.2.0-rc.13-windows-x64.zip", 84257282),
                       Asset("SHA256SUMS.txt", Dl + "v0.2.0-rc.13/SHA256SUMS.txt"))
                   + "," + Release("v0.2.0-rc.11", true,
                       Asset("Homestead-0.2.0-rc.11-windows-x64-1-setup.zip", Dl + "v0.2.0-rc.11/a.zip"),
                       Asset("SHA256SUMS.txt", Dl + "v0.2.0-rc.11/SHA256SUMS.txt")) + "]";

        var r = HomesteadPackage.Newest(JsonDocument.Parse(json).RootElement);

        Assert.NotNull(r);
        Assert.Equal("v0.2.0-rc.13", r!.Tag);
        Assert.Equal(84257282, r.Size);
        Assert.True(r.Prerelease);
    }

    [Fact]
    public void From_rc17_on_the_setup_app_is_downloaded_on_its_own()
    {
        // As the creator's page lists them on 2026-12-18: RC17 and RC18 have no Windows zip any more, only the setup
        // app beside the mod's zip; app-v1.0.0 is the app alone, without sums.
        var json = "[" + Release("v0.2.0-rc.18", false,
                       Asset("Homestead-0.2.0-rc.18.zip", Dl + "v0.2.0-rc.18/Homestead-0.2.0-rc.18.zip", 65949209),
                       Asset("Homestead.exe", Dl + "v0.2.0-rc.18/Homestead.exe", 6140928),
                       Asset("phone.jpg", Dl + "v0.2.0-rc.18/phone.jpg"),
                       Asset("SHA256SUMS.txt", Dl + "v0.2.0-rc.18/SHA256SUMS.txt"),
                       Asset("THIRD-PARTY.txt", Dl + "v0.2.0-rc.18/THIRD-PARTY.txt"))
                   + "," + Release("v0.2.0-rc.16", false,
                       Asset("Homestead-0.2.0-rc.16-windows-x64.zip", Dl + "v0.2.0-rc.16/Homestead-0.2.0-rc.16-windows-x64.zip", 72322969),
                       Asset("Homestead-0.2.0-rc.16.zip", Dl + "v0.2.0-rc.16/Homestead-0.2.0-rc.16.zip"),
                       Asset("Homestead.exe", Dl + "v0.2.0-rc.16/Homestead.exe", 6140928),
                       Asset("SHA256SUMS.txt", Dl + "v0.2.0-rc.16/SHA256SUMS.txt"))
                   + "," + Release("app-v1.0.0", false, Asset("Homestead.exe", Dl + "app-v1.0.0/Homestead.exe")) + "]";

        var r = HomesteadPackage.Newest(JsonDocument.Parse(json).RootElement);

        Assert.NotNull(r);
        Assert.Equal("v0.2.0-rc.18", r!.Tag);
        Assert.Equal("Homestead.exe", r.ZipName);
        Assert.True(r.IsSetup);
        Assert.Equal(6140928, r.Size);

        // RC16 still has its Windows zip, which is what is unpacked for it.
        var rc16 = HomesteadPackage.Newest(JsonDocument.Parse("[" + json[(json.IndexOf("},{\"tag_name\":\"v0.2.0-rc.16") + 2)..]).RootElement);
        Assert.Equal("Homestead-0.2.0-rc.16-windows-x64.zip", rc16!.ZipName);
        Assert.False(rc16.IsSetup);
    }

    [Fact]
    public void A_release_without_sums_or_in_split_zips_or_from_another_site_is_skipped()
    {
        var json = "[" + Release("v1.0.0", false, Asset("Homestead-1.0.0-windows-x64.zip", Dl + "v1.0.0/Homestead-1.0.0-windows-x64.zip")) + ","
                   + Release("v0.9.0", false,
                       Asset("Homestead-0.9.0-windows-x64.zip", "https://example.com/Homestead-0.9.0-windows-x64.zip"),
                       Asset("SHA256SUMS.txt", Dl + "v0.9.0/SHA256SUMS.txt")) + ","
                   + Release("v0.2.0-rc.11", true,
                       Asset("Homestead-0.2.0-rc.11-windows-x64-1-setup.zip", Dl + "v0.2.0-rc.11/a.zip"),
                       Asset("Homestead-0.2.0-rc.11-windows-x64-2-artwork.zip", Dl + "v0.2.0-rc.11/b.zip"),
                       Asset("SHA256SUMS.txt", Dl + "v0.2.0-rc.11/SHA256SUMS.txt")) + "]";

        Assert.Null(HomesteadPackage.Newest(JsonDocument.Parse(json).RootElement));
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
