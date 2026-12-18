// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;

namespace AmericasLauncher.Services;

/// <summary>
/// Windows PowerShell for the runners' Wine prefix. Wine and Proton have none, and programs that run their steps as
/// PowerShell scripts (SixM's Prepare and Join: "powershell.exe -NoLogo -NoProfile -NonInteractive -ExecutionPolicy
/// Bypass -File script") then wait for nothing. Three parts, as found under Proton:
/// <list type="bullet">
/// <item>Microsoft's PowerShell 7.2.21 (the MSI winetricks pins for Wine, checked against the same SHA-256), installed
/// into the prefix with msiexec.</item>
/// <item>powershell.exe at Windows PowerShell's place (system32\WindowsPowerShell\v1.0), built from powershell-shim.c:
/// it passes its command line to pwsh.exe unchanged, gives it a hidden console of its own (pwsh's console host stops
/// without a real one), starts it as a child of its own caller (scripts may check their parent: SixM's compares it with
/// the launcher's process id) and returns its exit code.</item>
/// <item>Get-CimInstance through Wine's WMI (WineWmi.psm1, loaded by PowerShell's own CimCmdlets manifest): PowerShell
/// 7's cmdlet needs Microsoft's MI client, which Wine does not have, and fails with "FAILED".</item>
/// </list>
/// </summary>
internal static class WinePowerShell
{
    public const string Version = "7.2.21";
    public const string MsiName = "PowerShell-7.2.21-win-x64.msi";
    public const string MsiUrl = "https://github.com/PowerShell/PowerShell/releases/download/v7.2.21/" + MsiName;
    public const string MsiSha256 = "407640b11c89d66ec7892229e68b1d74b26f0e820b52da268c67fd166c2b46ad";
    /// <summary>About how big the MSI is, for the question before it is downloaded.</summary>
    public const int MsiMegabytes = 101;

    public static string PwshExe(string prefix) => Path.Combine(prefix, "drive_c", "Program Files", "PowerShell", "7", "pwsh.exe");
    public static string ShimPath(string prefix) => Path.Combine(prefix, "drive_c", "windows", "system32", "WindowsPowerShell", "v1.0", "powershell.exe");
    public static string CimModuleDir(string prefix) => Path.Combine(prefix, "drive_c", "Program Files", "PowerShell", "7", "Modules", "CimCmdlets");

    /// <summary>The files the launcher puts into the prefix: (path in the prefix, embedded resource).</summary>
    private static IEnumerable<(string Path, string Resource)> Files(string prefix) =>
    [
        (ShimPath(prefix), "WinePowerShell/powershell.exe"),
        (Path.Combine(CimModuleDir(prefix), "WineWmi.psm1"), "WinePowerShell/WineWmi.psm1"),
        (Path.Combine(CimModuleDir(prefix), "CimCmdlets.psd1"), "WinePowerShell/CimCmdlets.psd1"),
    ];

    /// <summary>Whether PowerShell 7 itself is installed in the prefix.</summary>
    public static bool PwshInstalled(string prefix) => File.Exists(PwshExe(prefix));

    /// <summary>Whether PowerShell 7 and the launcher's files are all in place, the files as this launcher has them.</summary>
    public static bool Ready(string prefix) =>
        PwshInstalled(prefix) && Files(prefix).All(f => File.Exists(f.Path) && File.ReadAllBytes(f.Path).AsSpan().SequenceEqual(Resource(f.Resource)));

    private static byte[] Resource(string name)
    {
        using var stream = typeof(WinePowerShell).Assembly.GetManifestResourceStream(name)
                           ?? throw new InvalidOperationException($"The launcher is missing its {name}.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    /// <summary>
    /// Puts powershell.exe and Get-CimInstance through Wine's WMI into the prefix (PowerShell 7 must be installed:
    /// the module goes into its CimCmdlets folder). PowerShell's own CimCmdlets manifest is kept as
    /// CimCmdlets.psd1.orig the first time.
    /// </summary>
    public static void InstallFiles(string prefix)
    {
        var manifest = Path.Combine(CimModuleDir(prefix), "CimCmdlets.psd1");
        var original = manifest + ".orig";
        if (File.Exists(manifest) && !File.Exists(original) && !File.ReadAllText(manifest).Contains("WineWmi.psm1", StringComparison.Ordinal))
            File.Copy(manifest, original);
        foreach (var (path, resource) in Files(prefix))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var part = path + ".part";
            File.WriteAllBytes(part, Resource(resource));
            File.Move(part, path, overwrite: true);
        }
    }

    /// <summary>
    /// Downloads the MSI into <paramref name="dir"/> (kept there for a reinstall) and checks it against its SHA-256; a
    /// file that does not match is deleted and refused. Returns its path.
    /// </summary>
    public static async Task<string> DownloadMsiAsync(HttpClient http, string dir, Action<long, long?>? progress, CancellationToken ct = default)
    {
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, MsiName);
        if (File.Exists(file) && await HashAsync(file, ct) == MsiSha256) return file;
        var part = file + ".part";
        await ReleaseDownload.DownloadAsync(http, MsiUrl, part, progress, ct);
        if (await HashAsync(part, ct) != MsiSha256)
        {
            try { File.Delete(part); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            throw new InvalidDataException($"The SHA-256 of {MsiName} is not the one winetricks pins for it, so it was not used.");
        }
        File.Move(part, file, overwrite: true);
        return file;
    }

    private static Task<string> HashAsync(string file, CancellationToken ct) => Task.Run(() =>
    {
        using var fs = File.OpenRead(file);
        return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
    }, ct);
}
