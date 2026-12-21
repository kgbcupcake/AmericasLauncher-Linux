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
/// (launcher/src-tauri/src/runtimes.rs) and upstream's launcher: one 745 MB archive, one DLL taken out of it (two on a PC with an RTX 50 and an older RTX).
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

    /// <summary>One build of the DLL: the folder beside vodka.exe it goes in, its member in the archive and its SHA-256.</summary>
    public sealed record Build(string Folder, string Member, string Sha256)
    {
        public string RelativePath => Path.Combine(Folder, Dll);
        public bool Signed => Folder == SignedFolder;
    }

    private static readonly Build SignedBuild = new(SignedFolder, SignedMember, SignedSha256);
    private static readonly Build CompatBuild = new(CompatFolder, CompatMember, CompatSha256);

    // A workstation's model number alone is ambiguous (RTX 5000 Ada against RTX PRO 5000 Blackwell). Upstream PR #1091.
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private static readonly Regex BlackwellName = new(@"\bRTX\s+(?:50[1-9]\d(?:\s?Ti|D)?|PRO\s+(?:5000|\d{3,4}\s+Blackwell))\b", Options);
    private static readonly Regex OlderRtxName = new(@"\bRTX\s+(?:[234]0[1-9]\d(?:\s?Ti|D)?|A\d{3,4}|\d{4}(?:\s+SFF)?\s+Ada)\b", Options);

    /// <summary>
    /// The builds a PC needs for all its NVIDIA cards (upstream v3.5.0, mixed RTX systems): the runner picks the card at
    /// the start, so a PC with an RTX 50 and an older RTX gets both. With no RTX 50 found, the openNR build, as before.
    /// </summary>
    public static Build[] BuildsFor(IEnumerable<string> names)
    {
        bool signed = false, compat = false;
        foreach (var name in names)
        {
            if (BlackwellName.IsMatch(name)) signed = true;
            else if (OlderRtxName.IsMatch(name)) compat = true;
        }
        if (!signed) return [CompatBuild];
        return compat ? [SignedBuild, CompatBuild] : [SignedBuild];
    }

    public static bool Installed(string dir, IEnumerable<Build> builds) => builds.All(b => File.Exists(Path.Combine(dir, b.RelativePath)));

    /// <summary>The names of all NVIDIA cards from nvidia-smi; empty when there is none, no driver tool, or on Windows.</summary>
    public static async Task<List<string>> NvidiaCardNamesAsync(CancellationToken ct = default)
    {
        if (OperatingSystem.IsWindows() || LinuxPlatform.FindTool("nvidia-smi") is not { } smi) return [];
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(5));
            var output = await ProcessRunner.RunAndCaptureAsync(smi, "--query-gpu=name --format=csv,noheader", null, cts.Token);
            return output.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
        }
        catch (Exception e) when (e is IOException or OperationCanceledException or System.ComponentModel.Win32Exception)
        {
            return [];
        }
    }

    /// <summary>
    /// Downloads the pinned archive once and takes each build the PC needs out of it into <paramref name="outputDir"/>.
    /// Every DLL is checked against its pinned SHA-256 before it replaces anything.
    /// </summary>
    public static async Task InstallAsync(HttpClient http, string outputDir, IReadOnlyList<Build> builds, Action<string> log, CancellationToken ct = default)
    {
        foreach (var build in builds)
            log(build.Signed
                ? $"DLSS 5 Neural Rendering: RTX 50 card, using the NVIDIA-signed build in {build.Folder}."
                : $"DLSS 5 Neural Rendering: using the unsigned openNR build in {build.Folder} (RTX 20/30/40).");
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
            foreach (var build in builds)
            {
                await ExtractMemberAsync(archive, build.Member, build.Sha256, Path.Combine(outputDir, build.RelativePath), ct);
                log($"{build.RelativePath} is installed.");
            }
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
