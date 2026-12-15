// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>
/// DLSS 5 Neural Rendering (experimental, off by default in VODKA). The same pins as VODKA's own launcher
/// (launcher/src-tauri/src/runtimes.rs) and upstream's launcher: one 745 MB archive, one DLL taken out of it.
///  - RTX 50 (Blackwell): the NVIDIA-signed nvngx_dlssnr.dll, in dlss\.
///  - RTX 20/30/40: the unsigned openNR build, in dlss-nr-compat\. It must never be on NGX's search path (dlss\).
/// VODKA's get-runtimes.ps1 does not list it, so it is downloaded here on its own.
/// </summary>
public static class DlssNeuralRendering
{
    public const string ArchiveUrl =
        "https://github.com/ShyVortex/dlss-unlocked/releases/download/NR-v0.10.11/dlss-unlocked-standalone-NR-v0.10.11.zip";
    private const string ArchiveSha256 = "CCDAEED76F8A1CF4247909B11635B79AA23A727012A7BAF867C8B4796F7488E4";
    private const long MaxMemberBytes = 276_162_560;

    private const string Dll = "nvngx_dlssnr.dll";
    private const string SignedFolder = "dlss";
    private const string SignedMember = "OptiScaler/streamline/nvngx_dlssnr.dll";
    private const string SignedSha256 = "2BC19BC09A7B89DD44F73E2AC0108FCC586E2154BDD0830F242F4F040E28789F";
    private const string CompatFolder = "dlss-nr-compat";
    private const string CompatMember = "nvngx_dlssnr.dll";
    private const string CompatSha256 = "CDFA6C1EC784867182164C7836F324F087B5C9F374D0C9FE46F54999FEABF3ED";

    // RTX 50 series, including RTX PRO Blackwell. "RTX 5000 Ada" is an older card with the same model number.
    private static readonly Regex BlackwellName = new(@"\bRTX (PRO )?50\d{2}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Whether the card is an RTX 50 (Blackwell), which gets the signed build.</summary>
    public static bool IsBlackwell(string? gpuName) =>
        !string.IsNullOrWhiteSpace(gpuName) && BlackwellName.IsMatch(gpuName) &&
        !gpuName.Contains("Ada", StringComparison.OrdinalIgnoreCase);

    /// <summary>The file a card needs, relative to vodka.exe's folder.</summary>
    public static string RelativePath(bool blackwell) => Path.Combine(blackwell ? SignedFolder : CompatFolder, Dll);

    /// <summary>The first NVIDIA card's name from nvidia-smi, or null (no NVIDIA card, no driver tool, or Windows).</summary>
    public static async Task<string?> NvidiaCardNameAsync(CancellationToken ct = default)
    {
        if (OperatingSystem.IsWindows() || LinuxPlatform.FindTool("nvidia-smi") is not { } smi) return null;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(5));
            var output = await ProcessRunner.RunAndCaptureAsync(smi, "--query-gpu=name --format=csv,noheader", null, cts.Token);
            var name = output.Split('\n').Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0);
            return name;
        }
        catch (Exception e) when (e is IOException or OperationCanceledException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Downloads the pinned archive, takes the one DLL the card needs out of it and puts it into
    /// <paramref name="outputDir"/>. Nothing is replaced unless the DLL matches its pinned SHA-256.
    /// </summary>
    public static async Task InstallAsync(HttpClient http, string outputDir, bool blackwell, Action<string> log, CancellationToken ct = default)
    {
        var (folder, member, sha) = blackwell ? (SignedFolder, SignedMember, SignedSha256) : (CompatFolder, CompatMember, CompatSha256);
        log(blackwell
            ? $"DLSS 5 Neural Rendering: RTX 50 card, using the NVIDIA-signed build in {folder}."
            : $"DLSS 5 Neural Rendering: using the unsigned openNR build in {folder} (RTX 20/30/40).");
        log("Downloading the archive (about 745 MB) from github.com/ShyVortex/dlss-unlocked...");

        var temp = Directory.CreateTempSubdirectory("al-dlss-nr-").FullName;
        try
        {
            var archive = Path.Combine(temp, "nr.zip");
            using (var response = await http.GetAsync(ArchiveUrl, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                response.EnsureSuccessStatusCode();
                await using var source = await response.Content.ReadAsStreamAsync(ct);
                await using var target = File.Create(archive);
                await source.CopyToAsync(target, ct);
            }
            if (!string.Equals(await Sha256Async(archive, ct), ArchiveSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The DLSS 5 archive does not match its pinned SHA-256. Nothing was installed.");

            var installed = Path.Combine(outputDir, folder, Dll);
            await ExtractMemberAsync(archive, member, sha, installed, ct);
            log($"{Path.Combine(folder, Dll)} is installed.");
        }
        finally
        {
            try { Directory.Delete(temp, true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }

    /// <summary>Takes one member out of the archive to <paramref name="target"/>, only when it matches <paramref name="sha"/>.</summary>
    public static async Task ExtractMemberAsync(string archive, string member, string sha, string target, CancellationToken ct = default)
    {
        using var zip = ZipFile.OpenRead(archive);
        var entry = zip.GetEntry(member) ?? throw new InvalidDataException($"{member} is not in the archive. Nothing was installed.");
        if (entry.Length > MaxMemberBytes) throw new InvalidDataException($"{member} is larger than expected. Nothing was installed.");
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        var staged = target + "." + Guid.NewGuid().ToString("N") + ".part";
        try
        {
            await using (var source = entry.Open())
            await using (var file = File.Create(staged))
                await source.CopyToAsync(file, ct);
            if (!string.Equals(await Sha256Async(staged, ct), sha, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"{Path.GetFileName(target)} does not match its pinned SHA-256. The installed file was not changed.");
            File.Move(staged, target, overwrite: true);
        }
        finally
        {
            if (File.Exists(staged)) File.Delete(staged);
        }
    }

    private static async Task<string> Sha256Async(string path, CancellationToken ct)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, ct));
    }
}
