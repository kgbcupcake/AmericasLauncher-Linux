// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>VIctory Suspect's launcher comes only from the project's own release, with its SHA256SUMS.txt.</summary>
public sealed class SuspectPackageTests
{
    private const string Dl = "https://git.victorybogdy.com/victory-bogdy/victory-suspect/releases/download/";

    private static string Asset(string tag, string name, long size = 1000) =>
        $$"""{"name":"{{name}}","size":{{size}},"browser_download_url":"{{Dl}}{{tag}}/{{name}}"}""";

    private static string Rel(string tag, string flags, params string[] assets) =>
        $$"""{"tag_name":"{{tag}}",{{flags}}"assets":[{{string.Join(",", assets)}}]}""";

    private static JsonElement List(params string[] releases) => JsonDocument.Parse("[" + string.Join(",", releases) + "]").RootElement;

    [Fact]
    public void The_newest_version_release_with_the_launcher_is_picked()
    {
        // As the server lists them on 2026-12-18: deps-v1 first (not a version), then v1.0.0.
        var r = SuspectPackage.Latest(List(
            Rel("deps-v1", "", Asset("deps-v1", "SDL3.dll"), Asset("deps-v1", "SHA256SUMS.txt")),
            Rel("v1.0.0", "",
                Asset("v1.0.0", "BogdyMenu-1.0.0-suspect-source.zip"),
                Asset("v1.0.0", "SHA256SUMS.txt", 640),
                Asset("v1.0.0", "VIctory-Suspect-Launcher.exe", 23036416),
                Asset("v1.0.0", "VIctory-Suspect-v1.0.0.zip"))));

        Assert.NotNull(r);
        Assert.Equal("v1.0.0", r!.Tag);
        Assert.Equal(23036416, r.Size);
        Assert.Equal(Dl + "v1.0.0/VIctory-Suspect-Launcher.exe", r.ExeUrl);
        Assert.Equal(Dl + "v1.0.0/SHA256SUMS.txt", r.SumsUrl);
    }

    [Fact]
    public void Drafts_prereleases_and_releases_without_sums_are_skipped()
    {
        var r = SuspectPackage.Latest(List(
            Rel("v1.2.0", "\"draft\":true,", Asset("v1.2.0", "VIctory-Suspect-Launcher.exe"), Asset("v1.2.0", "SHA256SUMS.txt")),
            Rel("v1.1.0", "\"prerelease\":true,", Asset("v1.1.0", "VIctory-Suspect-Launcher.exe"), Asset("v1.1.0", "SHA256SUMS.txt")),
            Rel("v1.0.1", "", Asset("v1.0.1", "VIctory-Suspect-Launcher.exe")),
            Rel("v1.0.0", "", Asset("v1.0.0", "VIctory-Suspect-Launcher.exe"), Asset("v1.0.0", "SHA256SUMS.txt"))));

        Assert.Equal("v1.0.0", r?.Tag);
    }

    [Fact]
    public void A_launcher_from_elsewhere_is_refused()
    {
        var json = Rel("v1.0.0", "",
            """{"name":"VIctory-Suspect-Launcher.exe","size":1,"browser_download_url":"https://example.com/VIctory-Suspect-Launcher.exe"}""",
            Asset("v1.0.0", "SHA256SUMS.txt"));
        Assert.Null(SuspectPackage.Latest(List(json)));
        Assert.Null(SuspectPackage.Latest(JsonDocument.Parse("{}").RootElement));
    }

    [Fact]
    public void The_data_folder_is_found_in_the_prefix()
    {
        var prefix = Directory.CreateTempSubdirectory("suspect-prefix-").FullName;
        try
        {
            Assert.Null(SuspectPackage.DataFolder(prefix));
            var dir = Path.Combine(prefix, "drive_c", "users", "steamuser", "AppData", "Local", "VIctorySuspect");
            Directory.CreateDirectory(dir);
            Assert.Equal(dir, SuspectPackage.DataFolder(prefix));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }
}
