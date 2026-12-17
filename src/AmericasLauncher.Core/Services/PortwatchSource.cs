// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>What is needed to build a mod from source that is not on this PC, with what to run to get it.</summary>
internal sealed record PortwatchToolchain(string? Cargo, string? Rustc, string? Linker, string Target, IReadOnlyList<string> Missing)
{
    public bool Ready => Missing.Count == 0;
}

/// <summary>
/// Builds a mod that its creator publishes only as source code. Only a plain Rust library is built: a Cargo project
/// whose library is a cdylib, with no dependencies, no build script, no proc macro, no workspace and no Cargo or rustup
/// configuration of its own. Building such a project runs no code from the project on this PC (only rustc and the
/// linker run); the DLL it makes then goes through the same review and install as a downloaded release.
/// </summary>
internal static class PortwatchSource
{
    internal const long ArchiveLimit = 64L * 1024 * 1024;
    private const long ExpandedLimit = 128L * 1024 * 1024;
    private const int EntryLimit = 4000;

    internal static string Target => OperatingSystem.IsWindows() ? "x86_64-pc-windows-msvc" : "x86_64-pc-windows-gnu";

    // ---- Unpacking ----------------------------------------------------------------------------------------------

    /// <summary>Unpacks a source archive into <paramref name="dir"/> (empty), refusing links, odd names and huge archives.</summary>
    internal static void Extract(Stream archive, string dir, CancellationToken token)
    {
        using var zip = new ZipArchive(archive, ZipArchiveMode.Read, leaveOpen: true);
        if (zip.Entries.Count > EntryLimit) throw new InvalidDataException("The source archive has too many files.");
        var root = Path.GetFullPath(dir) + Path.DirectorySeparatorChar;
        long total = 0;
        foreach (var entry in zip.Entries)
        {
            token.ThrowIfCancellationRequested();
            var name = entry.FullName.Replace('\\', '/');
            int type = (entry.ExternalAttributes >> 16) & 0xf000;
            if ((entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0 || type is not (0 or 0x8000 or 0x4000))
                throw new InvalidDataException("The source archive contains a link or a special file.");
            if (name.Split('/', StringSplitOptions.RemoveEmptyEntries).Any(s => s is "." or ".." || s.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
                throw new InvalidDataException("The source archive contains an unsafe file name.");
            var target = Path.GetFullPath(Path.Combine(root, name));
            if (!target.StartsWith(root, StringComparison.Ordinal)) throw new InvalidDataException("The source archive contains an unsafe file name.");
            if (name.EndsWith('/')) { Directory.CreateDirectory(target); continue; }
            if (entry.Length > ExpandedLimit - total) throw new InvalidDataException("The source archive is too large.");
            total += entry.Length;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var input = entry.Open();
            using var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write);
            var buffer = new byte[81920];
            long written = 0;
            int n;
            while ((n = input.Read(buffer)) > 0)
            {
                written += n;
                if (written > entry.Length) throw new InvalidDataException("The source archive is damaged.");
                output.Write(buffer, 0, n);
            }
        }
    }

    /// <summary>
    /// Copies a source folder the player has into <paramref name="dir"/> to build it there, so the build never writes into
    /// the player's folder. Build output (target) and Git data are left out; links and huge folders are refused.
    /// </summary>
    internal static void CopyFolder(string source, string dir, CancellationToken token)
    {
        var from = new DirectoryInfo(Path.GetFullPath(source));
        if (!from.Exists) throw new DirectoryNotFoundException("The source folder does not exist.");
        long total = 0;
        int count = 0;
        void Copy(DirectoryInfo src, string dst)
        {
            Directory.CreateDirectory(dst);
            foreach (var item in src.EnumerateFileSystemInfos())
            {
                token.ThrowIfCancellationRequested();
                if (item.LinkTarget != null || (item.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("The source folder contains a link: " + item.FullName);
                if (item is DirectoryInfo sub)
                {
                    if (sub.Name is "target" or ".git" or "node_modules") continue;
                    Copy(sub, Path.Combine(dst, sub.Name));
                    continue;
                }
                var file = (FileInfo)item;
                if (++count > EntryLimit) throw new InvalidDataException("The source folder has too many files.");
                total += file.Length;
                if (total > ExpandedLimit) throw new InvalidDataException("The source folder is too large.");
                file.CopyTo(Path.Combine(dst, file.Name));
            }
        }
        Copy(from, dir);
    }

    /// <summary>
    /// Why a zip the player picked to build is not source code the launcher can build, or null when it may be: a built
    /// release (programs or DLLs and no Cargo.toml) is named as such, with its setup program when it has one.
    /// </summary>
    internal static string? NotSourceReason(ZipArchive zip)
    {
        var names = zip.Entries.Select(e => e.FullName.Replace('\\', '/')).Where(n => !n.EndsWith('/')).ToList();
        if (names.Any(n => Path.GetFileName(n).Equals("Cargo.toml", StringComparison.OrdinalIgnoreCase))) return null;
        var setup = names.Where(n => n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).OrderBy(n => n.Count(c => c == '/')).FirstOrDefault();
        if (setup != null)
            return string.Format(Localizer.T("This zip is a built mod with its own setup program ({0}), not source code. Run that program as the creator describes; the launcher does not build or install it."), Path.GetFileName(setup));
        if (names.Any(n => Path.GetExtension(n).ToLowerInvariant() is ".dll" or ".asi" or ".luau"))
            return Localizer.T("This zip is a built mod, not source code. Use Install local mod instead.");
        return null;
    }

    /// <summary>The folder with Cargo.toml: the archive's top, or the one folder an archive of a repository wraps it in.</summary>
    internal static string FindProject(string dir)
    {
        if (File.Exists(Path.Combine(dir, "Cargo.toml"))) return dir;
        var subs = Directory.GetDirectories(dir);
        if (subs.Length == 1 && Directory.GetFiles(dir).Length == 0 && File.Exists(Path.Combine(subs[0], "Cargo.toml"))) return subs[0];
        bool other = Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories).Any(f =>
            Path.GetFileName(f).ToLowerInvariant() is "cmakelists.txt" or "meson.build" or "makefile" || f.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)
            || f.EndsWith(".vcxproj", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase));
        throw new InvalidDataException(other || !Directory.EnumerateFiles(dir, "Cargo.toml", SearchOption.AllDirectories).Any()
            ? "The launcher can build only Rust projects. Build this mod with the creator’s instructions, then use Install from file."
            : "This Rust project keeps Cargo.toml in a subfolder. Build it with the creator’s instructions, then use Install from file.");
    }

    // ---- What the launcher agrees to build ----------------------------------------------------------------------

    private static readonly Regex Header = new(@"^\[\[?\s*([^\]]+?)\s*\]\]?\s*(#.*)?$", RegexOptions.CultureInvariant);
    private static readonly Regex KeyLine = new(@"^([A-Za-z0-9_.""'-]+)\s*=", RegexOptions.CultureInvariant);

    /// <summary>
    /// Throws, with the reason, unless the project is a plain Rust cdylib the launcher can build without running any
    /// of its code. Returns the library's name (the DLL is named after it).
    /// </summary>
    internal static string Check(string project)
    {
        static InvalidDataException No(string why) =>
            new(why + " The launcher builds only plain Rust libraries, so build this one with the creator’s instructions, then use Install from file.");

        foreach (var path in Directory.EnumerateFileSystemEntries(project, "*", SearchOption.AllDirectories))
        {
            var name = Path.GetFileName(path).ToLowerInvariant();
            if (name == ".cargo" && Directory.Exists(path)) throw No("The project has its own Cargo configuration (.cargo).");
            if (name is "rust-toolchain" or "rust-toolchain.toml" && File.ReadAllText(path).Contains("path", StringComparison.OrdinalIgnoreCase))
                throw No("The project names its own Rust toolchain on disk.");
        }
        if (File.Exists(Path.Combine(project, "build.rs"))) throw No("The project has a build script (build.rs), which would run on this PC.");

        var text = File.ReadAllText(Path.Combine(project, "Cargo.toml"));
        if (text.Contains("'''", StringComparison.Ordinal) || text.Contains("\"\"\"", StringComparison.Ordinal))
            throw No("Cargo.toml uses multi-line text the launcher does not read.");

        string section = "";
        string? libName = null, packageName = null;
        bool cdylib = false, lib = false;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var header = Header.Match(line);
            if (header.Success)
            {
                section = header.Groups[1].Value.Replace(" ", "").Replace("\"", "").Replace("'", "").ToLowerInvariant();
                if (section == "lib") lib = true;
                if (section is "workspace" or "replace" || section.StartsWith("patch")) throw No("The project is a workspace or patches other crates.");
                if (section.EndsWith("dependencies") || section.Contains("dependencies.")) throw No("The project has dependencies, which Cargo would download and may build with their own scripts.");
                if (section is "bin" or "example" or "test" or "bench") continue;
                continue;
            }
            var key = KeyLine.Match(line);
            if (!key.Success) continue;
            var k = key.Groups[1].Value.Replace("\"", "").Replace("'", "").ToLowerInvariant();
            var value = line[(line.IndexOf('=') + 1)..].Trim();
            if (k.Contains("dependencies")) throw No("The project has dependencies, which Cargo would download and may build with their own scripts.");
            switch (section)
            {
                case "package":
                    if (k == "build" && value != "false") throw No("The project has a build script, which would run on this PC.");
                    if (k == "links") throw No("The project links native libraries through a build script.");
                    if (k == "name") packageName = Unquote(value);
                    break;
                case "lib":
                    if (k is "proc-macro" or "proc_macro" && value.StartsWith("true")) throw No("The project is a proc macro, which would run on this PC.");
                    if (k == "crate-type" && value.Contains("cdylib")) cdylib = true;
                    if (k == "name") libName = Unquote(value);
                    break;
                case "":
                    if (k.StartsWith("package.build") || k.StartsWith("lib.proc-macro")) throw No("The project has a build script or a proc macro.");
                    break;
            }
        }
        if (!lib || !cdylib) throw No("The project does not build a DLL (its library is not a cdylib).");
        var crate = (libName ?? packageName)?.Replace('-', '_');
        if (crate == null || !Regex.IsMatch(crate, @"\A[A-Za-z_][A-Za-z0-9_]{0,63}\z")) throw No("The project’s library name cannot be read.");
        return crate;
    }

    private static string Unquote(string value)
    {
        var v = value.Split('#')[0].Trim();
        return v.Length >= 2 && (v[0] == '"' || v[0] == '\'') ? v[1..^1] : v;
    }

    // ---- Toolchain ----------------------------------------------------------------------------------------------

    private static string? OnPath(string name, params string[] extra)
    {
        var exe = OperatingSystem.IsWindows() ? name + ".exe" : name;
        var dirs = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Concat(extra);
        foreach (var dir in dirs)
        {
            try
            {
                var path = Path.Combine(dir, exe);
                if (File.Exists(path)) return path;
            }
            catch (ArgumentException) { }
        }
        return null;
    }

    private static string CargoBin => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cargo", "bin");

    /// <summary>Finds cargo, rustc, the Windows target and its linker; says what is missing and how to get it.</summary>
    internal static PortwatchToolchain FindToolchain()
    {
        var missing = new List<string>();
        var cargo = OnPath("cargo", CargoBin);
        var rustc = OnPath("rustc", CargoBin);
        if (cargo == null || rustc == null)
            missing.Add("Rust (cargo and rustc): install it from https://rustup.rs");
        else if (!TargetInstalled(rustc))
            missing.Add($"The Rust target {Target}: run  rustup target add {Target}");
        string? linker = null;
        if (!OperatingSystem.IsWindows())
        {
            linker = OnPath("x86_64-w64-mingw32-gcc", "/usr/bin");
            if (linker == null)
                missing.Add("The MinGW-w64 linker (x86_64-w64-mingw32-gcc): Fedora  sudo dnf install mingw64-gcc  ·  Debian/Ubuntu  sudo apt install gcc-mingw-w64-x86-64  ·  Arch  sudo pacman -S mingw-w64-gcc");
        }
        return new(cargo, rustc, linker, Target, missing);
    }

    private static bool TargetInstalled(string rustc)
    {
        try
        {
            var info = new ProcessStartInfo(rustc) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (var a in new[] { "--print", "target-libdir", "--target", Target }) info.ArgumentList.Add(a);
            info.Environment["PATH"] = CargoBin + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH");
            using var p = Process.Start(info)!;
            var dir = p.StandardOutput.ReadToEnd().Trim();
            p.StandardError.ReadToEnd();
            if (!p.WaitForExit(30_000)) { p.Kill(true); return false; }
            return p.ExitCode == 0 && dir.Length > 0 && Directory.Exists(dir);
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException) { return false; }
    }

    // ---- Building -----------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds the checked project for Windows x64 and returns the DLL. Cargo runs offline (there is nothing to fetch)
    /// with its output in <paramref name="targetDir"/>. Fails with the end of the compiler's output when the build fails.
    /// </summary>
    internal static async Task<string> BuildAsync(string project, string crate, PortwatchToolchain tools, string targetDir, CancellationToken token)
    {
        if (!tools.Ready || tools.Cargo == null) throw new InvalidOperationException("The Rust toolchain is not ready.");
        var info = new ProcessStartInfo(tools.Cargo)
        {
            WorkingDirectory = project, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true
        };
        foreach (var a in new[] { "build", "--release", "--lib", "--offline", "--target", tools.Target }) info.ArgumentList.Add(a);
        info.Environment["PATH"] = CargoBin + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH");
        info.Environment["CARGO_TARGET_DIR"] = targetDir;
        info.Environment["CARGO_NET_OFFLINE"] = "true";
        info.Environment["CARGO_TERM_COLOR"] = "never";
        if (tools.Linker != null) info.Environment["CARGO_TARGET_X86_64_PC_WINDOWS_GNU_LINKER"] = tools.Linker;

        var log = new StringBuilder();
        using var process = new Process { StartInfo = info };
        process.OutputDataReceived += (_, e) => { if (e.Data != null) lock (log) log.AppendLine(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) lock (log) log.AppendLine(e.Data); };
        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(token);
        limit.CancelAfter(TimeSpan.FromMinutes(10));
        try { await process.WaitForExitAsync(limit.Token).ConfigureAwait(false); }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
            if (token.IsCancellationRequested) throw;
            throw new TimeoutException("The build took longer than 10 minutes and was stopped.");
        }
        if (process.ExitCode != 0)
        {
            string tail;
            lock (log) tail = string.Join("\n", log.ToString().Split('\n').Where(l => l.Trim().Length > 0).TakeLast(12));
            throw new InvalidDataException("The build failed:\n" + tail);
        }
        var dll = Path.Combine(targetDir, tools.Target, "release", crate + ".dll");
        if (!File.Exists(dll)) throw new InvalidDataException("The build finished but made no " + crate + ".dll.");
        return dll;
    }
}
