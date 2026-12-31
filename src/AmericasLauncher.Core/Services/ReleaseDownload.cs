// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;

namespace AmericasLauncher.Services;

/// <summary>
/// Downloads a release file and unpacks a release zip into its folder. Used by the runners that install from a
/// release: FoxHound, ReVIctory and Custom Runners whose GitHub repository publishes releases.
/// </summary>
public static class ReleaseDownload
{
    /// <summary>How many times a download is tried before its error is passed on.</summary>
    public const int Attempts = 3;

    /// <summary>The wait before the next try (times the try's number). Tests set it to zero.</summary>
    internal static TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Downloads <paramref name="url"/> to <paramref name="file"/>. The bytes go to file.part first, which is moved to
    /// <paramref name="file"/> only once the download is complete. <paramref name="progress"/> gets the bytes read so
    /// far and the total (null when the server does not say it). A download that is cut off, times out or meets a
    /// server error is started again, up to <see cref="Attempts"/> times; a refusal (404, 403, 451 ...) is not.
    /// </summary>
    public static async Task DownloadAsync(HttpClient http, string url, string file,
        Action<long, long?>? progress = null, CancellationToken ct = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await DownloadOnceAsync(http, url, file, progress, ct);
                return;
            }
            catch (Exception ex) when (attempt < Attempts && IsWorthRetrying(ex, ct))
            {
                await Task.Delay(RetryDelay * attempt, ct);
            }
        }
    }

    /// <summary>A cut-off or timed-out transfer, or a server that failed for now (5xx, 408, 429); not a cancel or a refusal.</summary>
    internal static bool IsWorthRetrying(Exception ex, CancellationToken ct)
    {
        if (ct.IsCancellationRequested) return false;
        return ex switch
        {
            HttpRequestException { StatusCode: { } status } => (int)status >= 500 || (int)status is 408 or 429,
            HttpRequestException => true,      // no answer: connection reset, name lookup, the body ended early
            TaskCanceledException => true,     // HttpClient's timeout
            IOException => true,               // the stream broke, or the file came out shorter than the server said
            _ => false,
        };
    }

    private static async Task DownloadOnceAsync(HttpClient http, string url, string file,
        Action<long, long?>? progress, CancellationToken ct)
    {
        var part = file + ".part";
        try
        {
            using (var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                resp.EnsureSuccessStatusCode();
                var total = resp.Content.Headers.ContentLength;
                await using var input = await resp.Content.ReadAsStreamAsync(ct);
                await using var output = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None);
                var buffer = new byte[1 << 16];
                long read = 0;
                int n;
                progress?.Invoke(0, total);
                while ((n = await input.ReadAsync(buffer, ct)) > 0)
                {
                    await output.WriteAsync(buffer.AsMemory(0, n), ct);
                    read += n;
                    progress?.Invoke(read, total);
                }
                if (total is { } expected && read != expected)
                    throw new IOException($"The download was cut off: {read} of {expected} bytes arrived.");
            }
            if (File.Exists(file)) File.Delete(file);
            File.Move(part, file);
        }
        finally
        {
            try { if (File.Exists(part)) File.Delete(part); } catch (IOException) { }
        }
    }

    /// <summary>
    /// Unpacks <paramref name="zip"/> beside <paramref name="root"/> and then puts it in place of <paramref name="root"/>,
    /// so the old copy is only replaced by a complete new one. A zip that wraps everything in one folder is unpacked
    /// one level down: <paramref name="isRoot"/> says whether a folder is the one that holds the program, and the
    /// first sub-folder for which it is true is used when the zip's top is not. <paramref name="keepFromOld"/> names
    /// the entries at the top of the old folder that move into the new one when the zip has none of that name
    /// (settings, caches, saves the program wrote there); in a folder the zip has too, the player's files it lacks are
    /// kept one by one. If anything fails they are moved back first.
    /// </summary>
    public static void UnpackInto(string zip, string root, Func<string, bool> isRoot, string notFound,
        Func<string, bool>? keepFromOld = null)
    {
        // A new name every time: a folder left by a failed restore is never cleared by the next install.
        var staging = root + ".new." + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(staging);
        var carried = new List<string>();
        try
        {
            ZipFile.ExtractToDirectory(zip, staging, overwriteFiles: true);

            if (!isRoot(staging))
            {
                var inner = Directory.GetDirectories(staging).FirstOrDefault(isRoot)
                            ?? throw new InvalidOperationException(notFound);
                // Renamed first, so an entry with the folder's own name (Larp/Larp/...) has somewhere to go.
                var payload = Path.Combine(staging, ".payload." + Guid.NewGuid().ToString("N"));
                Directory.Move(inner, payload);
                foreach (var entry in Directory.GetFileSystemEntries(payload))
                {
                    var target = Path.Combine(staging, Path.GetFileName(entry));
                    // An entry beside the program folder (README.txt next to vimp-1.2/) gives way to the program's own.
                    if (Directory.Exists(target)) RunnerService.DeleteDirectorySafe(target);
                    else if (File.Exists(target)) File.Delete(target);
                    MoveEntry(entry, target);
                }
                Directory.Delete(payload);
            }

            if (keepFromOld != null) KeepFromOld(root, staging, keepFromOld, carried);
            FolderSwap.Replace(staging, root, ".old", keepAside: false);
        }
        catch (Exception error)
        {
            try
            {
                foreach (var name in carried)
                    MoveEntry(Path.Combine(staging, name), Path.Combine(root, name));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new IOException("The release was not installed and some of your files could not be put back. " +
                                      "They are in " + staging, new AggregateException(error, ex));
            }
            try { if (Directory.Exists(staging)) RunnerService.DeleteDirectorySafe(staging); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* only the new download is left */ }
            throw;
        }
    }

    /// <summary>
    /// Moves the entries of <paramref name="oldRoot"/> that the new copy lacks into it, adding each path (relative to
    /// the roots) to <paramref name="moved"/> as it goes. <paramref name="keep"/> decides at the top only. A folder both
    /// copies have is merged file by file: the player's files in it that the release does not ship are kept (Tequila's
    /// native\render.pack and native\tequila.exe, made from the player's game, beside the release's own native\ files),
    /// and the release's own files win. A link is never followed: it is kept or left as a whole.
    /// </summary>
    private static void KeepFromOld(string oldRoot, string newRoot, Func<string, bool> keep, List<string> moved, string relative = "")
    {
        var from = relative.Length == 0 ? oldRoot : Path.Combine(oldRoot, relative);
        if (!Directory.Exists(from)) return;
        foreach (var entry in Directory.GetFileSystemEntries(from))
        {
            var name = Path.GetFileName(entry);
            if (relative.Length == 0 && !keep(name)) continue;
            var path = relative.Length == 0 ? name : Path.Combine(relative, name);
            var target = Path.Combine(newRoot, path);
            if (File.Exists(target)) continue;   // the release's own file
            if (Directory.Exists(target))
            {
                if (Directory.Exists(entry) && new DirectoryInfo(entry).LinkTarget == null)
                    KeepFromOld(oldRoot, newRoot, keep, moved, path);
                continue;
            }
            MoveEntry(entry, target);
            moved.Add(path);
        }
    }

    /// <summary>
    /// Renames a file or a folder on the same drive. Directory.Move would take a file too, but saying which one is
    /// moved keeps that from depending on a detail of one API.
    /// </summary>
    private static void MoveEntry(string source, string target)
    {
        if (Directory.Exists(source)) Directory.Move(source, target);
        else File.Move(source, target);
    }
}
