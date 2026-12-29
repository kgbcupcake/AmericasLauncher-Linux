// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Microsoft.Win32;

namespace AmericasLauncher.Services;

/// <summary>Prepares WebView2 before custom Windows launchers (including their setup apps) start.</summary>
internal static class CustomLauncherWebView2
{
    /// <summary>The WebView2 runtime's id, under which installers look for its version ("pv") in EdgeUpdate\Clients.</summary>
    internal const string WebView2ClientKey = @"Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";

    internal const string BootstrapperUrl = "https://go.microsoft.com/fwlink/p/?LinkId=2124703";

    internal static async Task<bool> PrepareWineAsync(ProcessStartInfo start, string prefix,
        Func<Task<string?>> install, Func<string, string> toWindowsPath)
    {
        if (!HomesteadPackage.HasWebView2(prefix))
        {
            var runtime = HomesteadPackage.FixedRuntimeFolder(prefix) ?? await install();
            if (runtime == null) return false;
            start.Environment["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"] = toWindowsPath(runtime);
        }
        start.Environment["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--disable-gpu --no-sandbox";
        return true;
    }

    internal static bool IsInstalledVersion(string? value) =>
        Version.TryParse(value, out var version) && version > new Version(0, 0, 0, 0);

    private static bool WindowsInstalled()
    {
        if (!OperatingSystem.IsWindows()) return false;
        // Microsoft's documented per-machine (32-bit view) and current-user detection keys:
        // https://learn.microsoft.com/microsoft-edge/webview2/concepts/distribution
        foreach (var hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
        {
            using var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry32);
            using var key = root.OpenSubKey(WebView2ClientKey);
            if (IsInstalledVersion(key?.GetValue("pv") as string)) return true;
        }
        return false;
    }

    internal static async Task EnsureWindowsAsync(HttpClient http, Action<string> note)
    {
        if (!OperatingSystem.IsWindows() || WindowsInstalled()) return;
        var work = Directory.CreateTempSubdirectory("AmericasLauncher-webview2-").FullName;
        try
        {
            note("Downloading Microsoft WebView2...");
            var installer = Path.Combine(work, "MicrosoftEdgeWebview2Setup.exe");
            await ReleaseDownload.DownloadAsync(http, BootstrapperUrl, installer);
            note("Installing Microsoft WebView2...");
            using var process = Process.Start(new ProcessStartInfo(installer, "/silent /install")
            {
                UseShellExecute = false, CreateNoWindow = true,
            }) ?? throw new InvalidOperationException("Could not start the WebView2 installer.");
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(10));
            try { await process.WaitForExitAsync(timeout.Token); }
            catch (OperationCanceledException)
            {
                try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
                await process.WaitForExitAsync();
                throw new IOException("WebView2 installation timed out. Open the launcher again to retry.");
            }
            if (!WindowsInstalled())
                throw new IOException($"WebView2 installation did not complete (exit code {process.ExitCode}). Open the launcher again to retry.");
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }
}
