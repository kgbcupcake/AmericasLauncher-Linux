// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

public sealed class CustomLauncherWebView2Tests : IDisposable
{
    private readonly string _prefix = Directory.CreateTempSubdirectory("al-custom-webview2-").FullName;
    public void Dispose() => Directory.Delete(_prefix, recursive: true);

    private string AddRuntime(string folder)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "msedgewebview2.exe"), "runtime");
        return folder;
    }

    private static Task<string?> NoDownload() => throw new InvalidOperationException("Should reuse the runtime.");

    [Fact]
    public async Task Missing_runtime_is_installed_before_launch_and_reused_on_next_launch()
    {
        var downloads = 0;
        var runtime = Path.Combine(HomesteadPackage.FixedRuntimeRoot(_prefix), "runtime");
        Task<string?> Install()
        {
            downloads++;
            return Task.FromResult<string?>(AddRuntime(runtime));
        }
        for (var i = 0; i < 2; i++)
        {
            var start = new ProcessStartInfo("umu-run");
            Assert.True(await CustomLauncherWebView2.PrepareWineAsync(start, _prefix, Install, p => "wine:" + p));
            Assert.Equal("wine:" + runtime, start.Environment["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"]);
            Assert.Equal("--disable-gpu --no-sandbox", start.Environment["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"]);
        }
        Assert.Equal(1, downloads);
    }

    [Fact]
    public async Task Installed_evergreen_runtime_does_not_download_a_fixed_runtime()
    {
        AddRuntime(Path.Combine(_prefix, "drive_c", "Program Files (x86)", "Microsoft", "EdgeWebView", "Application", "159"));
        var start = new ProcessStartInfo("umu-run");
        start.Environment.Remove("WEBVIEW2_BROWSER_EXECUTABLE_FOLDER");
        Assert.True(await CustomLauncherWebView2.PrepareWineAsync(start, _prefix, NoDownload, p => p));
        Assert.False(start.Environment.ContainsKey("WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"));
    }

    [Fact]
    public async Task Failed_install_stops_launch_and_can_be_retried()
    {
        var start = new ProcessStartInfo("umu-run");
        Assert.False(await CustomLauncherWebView2.PrepareWineAsync(start, _prefix, () => Task.FromResult<string?>(null), p => p));
        var runtime = AddRuntime(Path.Combine(HomesteadPackage.FixedRuntimeRoot(_prefix), "runtime"));
        Assert.True(await CustomLauncherWebView2.PrepareWineAsync(start, _prefix, NoDownload, p => p));
        Assert.Equal(runtime, start.Environment["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"]);
    }

    [Fact]
    public async Task Incomplete_extraction_is_not_reused()
    {
        AddRuntime(Path.Combine(HomesteadPackage.FixedRuntimeRoot(_prefix), "runtime.part", "runtime"));
        Assert.Null(HomesteadPackage.FixedRuntimeFolder(_prefix));
        Assert.False(await CustomLauncherWebView2.PrepareWineAsync(new ProcessStartInfo("umu-run"), _prefix,
            () => Task.FromResult<string?>(null), p => p));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("0.0.0.0", false)]
    [InlineData("invalid", false)]
    [InlineData("159.0.4402.55", true)]
    public void Windows_detection_requires_an_installed_version(string? value, bool expected) =>
        Assert.Equal(expected, CustomLauncherWebView2.IsInstalledVersion(value));
}
