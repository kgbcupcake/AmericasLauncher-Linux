// SPDX-License-Identifier: GPL-2.0-only
using System.Formats.Tar;
using System.IO.Compression;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class LauncherUpdateTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-update-" + Guid.NewGuid().ToString("N"));

    public LauncherUpdateTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, true);

    private static JsonElement Release(params string[] assetNames) =>
        JsonDocument.Parse(JsonSerializer.Serialize(new
        {
            tag_name = "v2.2.0",
            assets = assetNames.Select(n => new { name = n, browser_download_url = "https://example.invalid/" + n, size = 1 })
        })).RootElement;

    [Fact]
    public void Each_system_gets_its_own_download()
    {
        var release = Release("AmericasLauncher-v2.2.0-win-x64.zip", "AmericasLauncher-v2.2.0-linux-x64.tar.gz");
        Assert.Equal("AmericasLauncher-v2.2.0-win-x64.zip", LauncherUpdateService.FindAsset(release, windows: true)?.GetProperty("name").GetString());
        Assert.Equal("AmericasLauncher-v2.2.0-linux-x64.tar.gz", LauncherUpdateService.FindAsset(release, windows: false)?.GetProperty("name").GetString());
    }

    [Fact]
    public void Linux_never_takes_the_Windows_zip() =>
        Assert.Null(LauncherUpdateService.FindAsset(Release("AmericasLauncher-v2.1.5-win-x64.zip"), windows: false));

    [Fact]
    public void Old_single_zip_releases_still_update_Windows() =>
        Assert.NotNull(LauncherUpdateService.FindAsset(Release("AmericasLauncher.zip"), windows: true));

    [Fact]
    public void The_repository_comes_from_the_build() =>
        Assert.Matches(@"^[\w.-]+/[\w.-]+$", LauncherUpdateService.Repository);

    [Fact]
    public void A_linux_package_unpacks_with_its_executable_bit()
    {
        if (OperatingSystem.IsWindows()) return;
        var publish = Path.Combine(_root, "publish");
        Directory.CreateDirectory(Path.Combine(publish, "Data"));
        var exe = Path.Combine(publish, "AmericasLauncher");
        File.WriteAllText(exe, "#!/bin/sh\n");
        File.SetUnixFileMode(exe, (UnixFileMode)0b111_101_101);
        File.WriteAllText(Path.Combine(publish, "Data", "runners.json"), "[]");
        var package = Path.Combine(_root, "AmericasLauncher-v2.2.0-linux-x64.tar.gz");
        using (var file = File.Create(package))
        using (var gzip = new GZipStream(file, CompressionLevel.Fastest))
            TarFile.CreateFromDirectory(publish, gzip, includeBaseDirectory: false);

        var staging = Path.Combine(_root, "staging");
        LauncherUpdateService.Extract(package, staging);
        var root = LauncherUpdateService.FindAppRoot(staging);
        Assert.Equal(staging, root);
        Assert.True(File.GetUnixFileMode(Path.Combine(staging, "AmericasLauncher")).HasFlag(UnixFileMode.UserExecute));
        Assert.True(File.Exists(Path.Combine(staging, "Data", "runners.json")));
    }

    [Fact]
    public void Apply_swaps_the_files_and_keeps_the_old_ones_for_cleanup()
    {
        var install = Path.Combine(_root, "install");
        var update = Path.Combine(_root, "update");
        Directory.CreateDirectory(install);
        Directory.CreateDirectory(Path.Combine(update, "Data"));
        File.WriteAllText(Path.Combine(install, "AmericasLauncher.dll"), "old");
        File.WriteAllText(Path.Combine(update, "AmericasLauncher.dll"), "new");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "Data", "runners.json"), Path.Combine(update, "Data", "runners.json"));

        LauncherUpdateService.Apply(update, install);

        Assert.Equal("new", File.ReadAllText(Path.Combine(install, "AmericasLauncher.dll")));
        Assert.Equal("old", File.ReadAllText(Path.Combine(install, "AmericasLauncher.dll.update-old")));
        Assert.True(File.Exists(Path.Combine(install, "Data", "runners.json")));
    }

    [Fact]
    public void A_launcher_that_runs_as_an_AppImage_updates_from_the_AppImage()
    {
        var release = Release("AmericasLauncher-v2.2.4-win-x64.zip", "AmericasLauncher-v2.2.4-linux-x64.tar.gz", "AmericasLauncher-v2.2.4-x86_64.AppImage");
        Assert.Equal("AmericasLauncher-v2.2.4-x86_64.AppImage",
            LauncherUpdateService.FindAsset(release, windows: false, appImage: true)?.GetProperty("name").GetString());
        Assert.Equal("AmericasLauncher-v2.2.4-linux-x64.tar.gz",
            LauncherUpdateService.FindAsset(release, windows: false)?.GetProperty("name").GetString());
        // An older release without one: nothing to install, never the tar.gz over an AppImage.
        Assert.Null(LauncherUpdateService.FindAsset(Release("AmericasLauncher-v2.2.3-linux-x64.tar.gz"), windows: false, appImage: true));
    }

    [Theory]
    [InlineData("/home/me/Apps/AL.AppImage", "/tmp/.mount_ALx1", "/tmp/.mount_ALx1/usr/bin/AmericasLauncher", "/home/me/Apps/AL.AppImage")]
    [InlineData("/home/me/Apps/Terminal.AppImage", "/tmp/.mount_Term", "/home/me/.local/opt/americas-launcher/AmericasLauncher", null)]   // started from another AppImage
    [InlineData("/home/me/Apps/AL.AppImage", "/tmp/.mount_AL", "/tmp/.mount_ALother/usr/bin/AmericasLauncher", null)]
    [InlineData(null, null, "/home/me/.local/opt/americas-launcher/AmericasLauncher", null)]
    [InlineData("AL.AppImage", "/tmp/.mount_AL", "/tmp/.mount_AL/usr/bin/AmericasLauncher", null)]
    public void The_AppImage_this_launcher_runs_from(string? appImage, string? appDir, string exe, string? expected) =>
        Assert.Equal(expected, LauncherUpdateService.AppImageOf(appImage, appDir, exe));
}
