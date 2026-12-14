// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>The last start of a runner from this launcher: what a problem report says about it.</summary>
public sealed record RunInfo(string Runner, string Exe, string? Build, int? ExitCode, DateTime StartedUtc, TimeSpan Length, bool StoppedByUser, bool StillRunning = false)
{
    /// <summary>It ended by itself with an error code (not stopped from the launcher, not a normal quit).</summary>
    public bool EndedBadly => !StoppedByUser && !StillRunning && ExitCode is { } code && code != 0;
}

/// <summary>
/// A text file with what is needed to find out why a start went wrong: the launcher's version, the system, the last
/// run, the checks and the end of the log. The home folder's path is written as "~", so the file can be passed on.
/// </summary>
public static class ProblemReport
{
    public const int LogLines = 400;

    public static string Compose(DateTime now, RunInfo? run, IReadOnlyList<(string Name, string Value)> system,
        IReadOnlyList<PreflightCheck> checks, IReadOnlyList<string> log, string home,
        IReadOnlyList<(string Title, IReadOnlyList<string> Lines)>? sections = null)
    {
        var sb = new StringBuilder();
        sb.Append("Americas Launcher problem report\n");
        sb.Append(CultureInfo.InvariantCulture, $"Written:  {now:yyyy-MM-dd HH:mm:ss}\n");
        sb.Append(CultureInfo.InvariantCulture, $"Launcher: v{LauncherUpdateService.CurrentVersionString} ({LauncherUpdateService.Repository})\n");

        sb.Append("\n== Last run ==\n");
        if (run == null)
        {
            sb.Append("No runner was started since the launcher was opened.\n");
        }
        else
        {
            sb.Append(CultureInfo.InvariantCulture, $"Runner:   {run.Runner}\n");
            sb.Append(CultureInfo.InvariantCulture, $"Exe:      {Tidy(run.Exe, home)}\n");
            if (!string.IsNullOrEmpty(run.Build)) sb.Append(CultureInfo.InvariantCulture, $"Build:    {run.Build}\n");
            sb.Append(CultureInfo.InvariantCulture, $"Started:  {run.StartedUtc.ToLocalTime():yyyy-MM-dd HH:mm:ss}\n");
            sb.Append(CultureInfo.InvariantCulture, $"Ran for:  {Length(run.Length)}\n");
            sb.Append("Ended:    ").Append(run.StillRunning ? "still running when this was written"
                : run.StoppedByUser ? "stopped from the launcher"
                : run.ExitCode is { } code ? (code == 0 ? "by itself, without an error (code 0)" : $"by itself, with error code {code.ToString(CultureInfo.InvariantCulture)}")
                : "it did not start").Append('\n');
        }

        sb.Append("\n== System ==\n");
        foreach (var (name, value) in system)
            sb.Append(CultureInfo.InvariantCulture, $"{(name + ":").PadRight(10)}{Tidy(value, home)}\n");

        if (checks.Count > 0)
        {
            sb.Append("\n== Checks ==\n");
            foreach (var check in checks)
                sb.Append(CultureInfo.InvariantCulture, $"[{Mark(check.State)}] {check.Title}: {Tidy(check.Detail, home)}\n");
        }

        foreach (var (title, lines) in sections ?? [])
        {
            sb.Append("\n== ").Append(title).Append(" ==\n");
            foreach (var line in lines) sb.Append(Tidy(line, home)).Append('\n');
        }

        sb.Append(CultureInfo.InvariantCulture, $"\n== Log (last {log.Count} lines) ==\n");
        foreach (var line in log) sb.Append(Tidy(line, home)).Append('\n');
        return sb.ToString();
    }

    private static string Mark(CheckState state) => state switch
    {
        CheckState.Ok => "ok",
        CheckState.Warning => "to know",
        _ => "PROBLEM",
    };

    internal static string Length(TimeSpan length) =>
        length.TotalMinutes >= 1
            ? $"{((int)length.TotalMinutes).ToString(CultureInfo.InvariantCulture)} min {length.Seconds.ToString(CultureInfo.InvariantCulture)} s"
            : $"{Math.Max(0, (int)length.TotalSeconds).ToString(CultureInfo.InvariantCulture)} s";

    /// <summary>One line without terminal colours and without the home folder's path (which has the user's name in it).</summary>
    internal static string Tidy(string line, string home)
    {
        var text = TerminalText.StripControlSequences(line);
        home = home.TrimEnd('/', '\\');
        if (home.Length < 2) return text;
        text = text.Replace(home, "~", StringComparison.Ordinal);
        // The same folder as Wine writes it: Z:\home\name
        var wine = home.Replace('/', '\\');
        return wine == home ? text : text.Replace(wine, "~", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Writes the report into <paramref name="dir"/> and returns the file.</summary>
    public static string Save(string dir, string text, DateTime now)
    {
        Directory.CreateDirectory(dir);
        var name = $"report-{now.ToString("yyyy-MM-dd-HHmmss", CultureInfo.InvariantCulture)}";
        var file = Path.Combine(dir, name + ".txt");
        for (var n = 2; File.Exists(file); n++) file = Path.Combine(dir, $"{name}-{n.ToString(CultureInfo.InvariantCulture)}.txt");
        File.WriteAllText(file, text.Replace("\n", Environment.NewLine), new UTF8Encoding(false));
        return file;
    }

    /// <summary>The system this launcher runs on: name and version, kernel, desktop, and on Linux Proton and the tools the game starts with.</summary>
    public static List<(string Name, string Value)> SystemFacts(LinuxPlatform? linux)
    {
        var facts = new List<(string, string)>();
        facts.Add(("OS", OsName()));
        facts.Add(("Kernel", Kernel()));
        if (linux == null) return facts;
        facts.AddRange(HardwareFacts());
        var desktop = Environment.GetEnvironmentVariable("XDG_CURRENT_DESKTOP");
        var session = Environment.GetEnvironmentVariable("XDG_SESSION_TYPE");
        if (!string.IsNullOrEmpty(desktop) || !string.IsNullOrEmpty(session))
            facts.Add(("Desktop", $"{desktop} {(string.IsNullOrEmpty(session) ? "" : $"({session})")}".Trim()));
        facts.Add(("Proton", linux.ProtonDir() is { } dir ? Path.GetFileName(dir.TrimEnd('/')) : $"{linux.ProtonPath} (not downloaded yet)"));
        facts.Add(("Prefix", linux.Prefix));
        if (linux.GameToolsText() is { Length: > 0 } tools) facts.Add(("With", tools));
        return facts;
    }

    /// <summary>
    /// The machine's CPU, memory and graphics card with its driver: what decides whether a Windows runner works here.
    /// Read from /proc, /sys and, when they are installed, lspci and vulkaninfo (looked up on PATH; a missing tool is skipped).
    /// </summary>
    public static List<(string Name, string Value)> HardwareFacts()
    {
        var facts = new List<(string, string)>();
        if (!OperatingSystem.IsLinux()) return facts;
        try
        {
            var cpu = File.ReadLines("/proc/cpuinfo").FirstOrDefault(l => l.StartsWith("model name", StringComparison.Ordinal));
            if (cpu != null) facts.Add(("CPU", cpu[(cpu.IndexOf(':') + 1)..].Trim()));
            var mem = File.ReadLines("/proc/meminfo").FirstOrDefault(l => l.StartsWith("MemTotal:", StringComparison.Ordinal));
            if (mem != null && long.TryParse(mem.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1], out var kb))
                facts.Add(("Memory", $"{kb / 1048576.0:0.#} GB"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or IndexOutOfRangeException) { /* facts are optional */ }
        foreach (var gpu in GpuNames(RunTool("lspci", "-mm"))) facts.Add(("GPU", gpu));
        try
        {
            const string nvidia = "/proc/driver/nvidia/version";
            if (File.Exists(nvidia) && NvidiaDriver(File.ReadAllText(nvidia)) is { } version) facts.Add(("NVIDIA", "driver " + version));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* not the NVIDIA driver */ }
        foreach (var line in VulkanSummary(RunTool("vulkaninfo", "--summary"))) facts.Add(("Vulkan", line));
        return facts;
    }

    /// <summary>Runs a tool that is on PATH and returns what it printed, or "" when it is missing, fails or takes over 6 s.</summary>
    private static string RunTool(string tool, string arguments)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo(tool, arguments)
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true
            };
            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return "";
            var output = process.StandardOutput.ReadToEndAsync();
            if (!process.WaitForExit(6000)) { try { process.Kill(true); } catch (InvalidOperationException) { } return ""; }
            return process.ExitCode == 0 ? output.GetAwaiter().GetResult() : "";
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or IOException) { return ""; }
    }

    /// <summary>The names of the display adapters in "lspci -mm" output (VGA, 3D and Display controllers).</summary>
    internal static List<string> GpuNames(string lspci)
    {
        var names = new List<string>();
        foreach (var line in lspci.Split('\n'))
        {
            // slot "class" "vendor" "device" ...
            var parts = System.Text.RegularExpressions.Regex.Matches(line, "\"([^\"]*)\"").Select(m => m.Groups[1].Value).ToList();
            if (parts.Count < 3) continue;
            if (parts[0].Contains("VGA", StringComparison.OrdinalIgnoreCase) || parts[0].Contains("3D controller", StringComparison.OrdinalIgnoreCase)
                || parts[0].Contains("Display controller", StringComparison.OrdinalIgnoreCase))
                names.Add(parts[1] + " " + parts[2]);
        }
        return names;
    }

    /// <summary>The driver version in /proc/driver/nvidia/version ("NVRM version: NVIDIA UNIX x86_64 Kernel Module  595.45.04 ..." or "... Open Kernel Module for x86_64  595.45.04 ..."), or null.</summary>
    internal static string? NvidiaDriver(string text)
    {
        var m = System.Text.RegularExpressions.Regex.Match(text, @"Module(?:\s+for\s+\S+)?\s+(\d+(?:\.\d+)+)");
        return m.Success ? m.Groups[1].Value : null;
    }

    /// <summary>The device, driver and API lines of "vulkaninfo --summary", one text per GPU.</summary>
    internal static List<string> VulkanSummary(string text)
    {
        var result = new List<string>();
        string? name = null, driver = null, info = null, api = null;
        void Flush()
        {
            if (name != null) result.Add($"{name}: {driver ?? "?"} {info}".Trim() + (api == null ? "" : $", Vulkan {api}"));
            name = driver = info = api = null;
        }
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            var eq = line.IndexOf('=');
            if (eq < 0) { if (line.StartsWith("GPU", StringComparison.Ordinal) && line.EndsWith(':')) Flush(); continue; }
            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim();
            switch (key)
            {
                case "deviceName": name = value; break;
                case "driverName": driver = value; break;
                case "driverInfo": info = value; break;
                case "apiVersion": api = value.Split(' ')[0]; break;
            }
        }
        Flush();
        return result;
    }

    private static string Kernel()
    {
        try
        {
            if (OperatingSystem.IsLinux() && File.Exists("/proc/sys/kernel/osrelease"))
                return "Linux " + File.ReadAllText("/proc/sys/kernel/osrelease").Trim();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the general text below */ }
        return Environment.OSVersion.VersionString;
    }

    private static string OsName()
    {
        try
        {
            if (OperatingSystem.IsLinux() && File.Exists("/etc/os-release"))
                foreach (var line in File.ReadLines("/etc/os-release"))
                    if (line.StartsWith("PRETTY_NAME=", StringComparison.Ordinal))
                        return line["PRETTY_NAME=".Length..].Trim().Trim('"');
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the kernel line still says it */ }
        return RuntimeInformation.OSDescription;
    }
}
