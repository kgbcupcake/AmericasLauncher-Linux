// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>SixM's official setup, checksum parsing, and installed launcher discovery.</summary>
public sealed class SixMPackageTests
{
    private const string Dl = "https://github.com/PlaySixM/launcher/releases/download/";
    private static string Asset(string name, string url, long size = 1000) => $$"""{"name":"{{name}}","size":{{size}},"browser_download_url":"{{url}}"}""";
    private static JsonElement Release(string tag, params string[] assets) =>
        JsonDocument.Parse($$"""{"tag_name":"{{tag}}","assets":[{{string.Join(",", assets)}}]}""").RootElement;

    [Fact]
    public void The_setup_and_its_checksum_are_picked()
    {
        var r = SixMPackage.FromLatest(Release("v0.2.41",
            Asset("SixM-Setup-v0.2.41.exe", Dl + "v0.2.41/SixM-Setup-v0.2.41.exe", 273142003),
            Asset("SixM-Setup-v0.2.41.exe.sha256", Dl + "v0.2.41/SixM-Setup-v0.2.41.exe.sha256", 89)));
        Assert.NotNull(r);
        Assert.Equal("v0.2.41", r.Tag);
        Assert.Equal("SixM-Setup-v0.2.41.exe", r.SetupName);
        Assert.Equal(273142003, r.Size);
    }

    [Fact]
    public void Missing_checksum_and_unofficial_setup_are_rejected()
    {
        Assert.Null(SixMPackage.FromLatest(Release("v1", Asset("SixM-Setup-v1.exe", Dl + "v1/SixM-Setup-v1.exe"))));
        Assert.Null(SixMPackage.FromLatest(Release("v1",
            Asset("SixM-Setup-v1.exe", "https://example.com/SixM-Setup-v1.exe"),
            Asset("SixM-Setup-v1.exe.sha256", Dl + "v1/SixM-Setup-v1.exe.sha256"))));
    }

    [Fact]
    public void Checksums_accept_the_filename_or_a_bare_hash()
    {
        var hash = new string('A', 64);
        Assert.Equal(hash.ToLowerInvariant(), SixMPackage.ParseSum(hash + "  SixM-Setup-v0.2.41.exe\n", "SixM-Setup-v0.2.41.exe"));
        Assert.Equal(hash.ToLowerInvariant(), SixMPackage.ParseSum(hash + "\n", "SixM-Setup-v0.2.41.exe"));
        Assert.Equal("", SixMPackage.ParseSum("nonsense", "SixM-Setup-v0.2.41.exe"));
    }

    [Fact]
    public void Download_page_requires_an_official_setup_and_checksum()
    {
        var hash = new string('b', 64);
        var html = $"<a href=\"https://downloads.sixm.win/releases/0.2.43.3/SixM%20Setup.exe\">Download</a><code class=\"installer-checksum\">{hash}</code>";
        var r = SixMPackage.FromDownloadPage(html);
        Assert.NotNull(r);
        Assert.Equal("v0.2.43.3", r.Tag);
        Assert.Equal("SixM-Setup-v0.2.43.3.exe", r.SetupName);
        Assert.Equal("https://downloads.sixm.win/releases/0.2.43.3/SixM%20Setup.exe", r.SetupUrl);
        Assert.Equal(hash, r.Sha256);
        Assert.Null(SixMPackage.FromDownloadPage(html.Replace("downloads.sixm.win", "example.com")));
    }

    [Fact]
    public void Autostart_is_disabled_without_replacing_other_settings()
    {
        var dir = Directory.CreateTempSubdirectory("sixm-settings-");
        try
        {
            var file = Path.Combine(dir.FullName, "launcher.json");
            File.WriteAllText(file, """{"settings":{"start_with_windows":true,"language":"en"}}""");
            Assert.True(SixMPackage.TurnOffStartWithWindows(file));
            using var json = JsonDocument.Parse(File.ReadAllText(file));
            Assert.False(json.RootElement.GetProperty("settings").GetProperty("start_with_windows").GetBoolean());
            Assert.Equal("en", json.RootElement.GetProperty("settings").GetProperty("language").GetString());
            Assert.False(SixMPackage.TurnOffStartWithWindows(file));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void Installed_launcher_and_version_are_found_in_the_prefix()
    {
        var prefix = Directory.CreateTempSubdirectory("sixm-prefix-");
        try
        {
            Assert.Null(SixMPackage.InstalledExe(prefix.FullName));
            var dir = Path.Combine(prefix.FullName, "drive_c", "users", "steamuser", "AppData", "Local", "Programs", "SixM Launcher");
            Directory.CreateDirectory(dir);
            var exe = Path.Combine(dir, "SixM.exe");
            File.WriteAllText(exe, "");
            File.WriteAllText(Path.Combine(dir, "sixm-install.json"), """{"active":"release-4219a687622a48239332e079acc6cbfe","previous":null,"highest":"0.2.41"}""");
            Assert.Equal(exe, SixMPackage.InstalledExe(prefix.FullName));
            Assert.Equal("v0.2.41", SixMPackage.InstalledVersion(exe));
        }
        finally { prefix.Delete(true); }
    }
}
