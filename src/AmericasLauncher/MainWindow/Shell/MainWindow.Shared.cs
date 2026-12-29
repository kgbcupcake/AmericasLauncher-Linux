// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Small helpers of the window's parts: the shared HTTP client, JSON text, a desktop notification.</summary>
public partial class MainWindow
{
    /// <summary>
    /// The one HTTP client of the window's installers (Leonida, Homestead, 6M, FoxHound...). Its rate-limit handler answers
    /// api.github.com release requests from github.com's pages once the 60/hour limit is used up.
    /// </summary>
    private static readonly System.Net.Http.HttpClient SharedHttp = CreateSharedHttp();

    private static System.Net.Http.HttpClient CreateSharedHttp()
    {
        var client = new System.Net.Http.HttpClient(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    /// <summary>A string property of a JSON object, or "".</summary>
    private static string JsonText(System.Text.Json.JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.String ? v.GetString() ?? "" : "";

    private bool RunnerInstalled(RunnerProfile p) => _runners.IsInstalled(p);

    /// <summary>A desktop notification (Linux, when notify-send is there): for work that ends while the user looks elsewhere.</summary>
    private static void Notify(string title, string text)
    {
        if (!OperatingSystem.IsLinux() || LinuxPlatform.FindTool("notify-send") is not { } tool) return;
        try
        {
            var psi = new ProcessStartInfo(tool) { UseShellExecute = false, CreateNoWindow = true };
            foreach (var arg in new[] { "-a", "Americas Launcher", title, text }) psi.ArgumentList.Add(arg);
            using var _ = Process.Start(psi);
        }
        catch (Exception) { /* only a convenience */ }
    }
}
