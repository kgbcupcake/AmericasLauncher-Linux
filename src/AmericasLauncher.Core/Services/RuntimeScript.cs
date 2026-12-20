// SPDX-License-Identifier: GPL-2.0-only
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>Run a checkout's own runtime component installer on Windows or with PowerShell 7 on Linux.</summary>
internal static class RuntimeScript
{
    public static string[] Unknown(string script, IEnumerable<string> components) => components.Where(c => !Regex.IsMatch(
        script, @"(?m)^\s*" + Regex.Escape(c) + @"\s*=\s*@\{")).ToArray();

    internal static async Task<bool> RunAsync(string script, string workingDirectory, string destination,
        string[] components, Action<string> log, CancellationToken ct)
    {
        static string Quote(string value) => "'" + value.Replace("'", "''") + "'";
        var command = $"& {Quote(script)} -Destination {Quote(destination)} -Components {string.Join(",", components.Select(Quote))}";
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(command));
        var tool = OperatingSystem.IsWindows() ? "powershell.exe" : "pwsh";
        try
        {
            var code = await ProcessRunner.RunAsync(tool, "-NoProfile -NonInteractive -EncodedCommand " + encoded,
                workingDirectory, log, ct, new Dictionary<string, string?> { ["PSModulePath"] = null });
            if (code != 0) { log($"[!!] Runtime installer exited with code {code}. The previous shader pack stays in place."); return false; }
            var pack = Path.Combine(destination, "shader-replace");
            return Directory.Exists(pack) && Directory.EnumerateFiles(pack, "*.dxil").Any(f => new FileInfo(f).Length > 0);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            log($"[!!] {tool} is needed to run this Vodka-RDNA release's shader installer. Install PowerShell and retry Shader Replace.");
            return false;
        }
    }
}
