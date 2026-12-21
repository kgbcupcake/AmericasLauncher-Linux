// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;
using System.Diagnostics;
using System.IO;

namespace AmericasLauncher;

// The VODKA page (Launch > CNF > VODKA). VODKA is installed and played from the Larp Based page; this page shows what is
// installed and starts vodka-launcher.exe, VODKA's own launcher that installs its runtimes and has its settings.
public partial class MainWindow
{
    private static string VodkaLauncherExe => Path.Combine(CnfVodkaFolder, "vodka-launcher.exe");
    private static string VodkaExe => Path.Combine(CnfVodkaFolder, "vodka.exe");

    /// <summary>The runtimes VODKA needs beside vodka.exe: (name shown, folder or file in the VODKA folder).</summary>
    private static readonly (string Name, string Path)[] VodkaRuntimes =
    [
        ("Direct3D 12", "D3D12"),
        ("DLSS", "dlss"),
        ("Streamline", "streamline"),
        ("FSR", "fsr"),
        ("SDL3", "SDL3.dll"),
    ];

    private string? _vodkaNote;   // the last result or problem of Open VODKA Launcher

    private void UpdateVodkaPage()
    {
        if (VodkaStatusText == null) return;
        var installed = File.Exists(VodkaExe);
        VodkaStatusText.Text = installed
            ? $"Installed in {Win(CnfVodkaFolder)}" + (VodkaInstalledTag is { Length: > 0 } tag ? $" (release {tag})" : "")
            : "Not installed yet. Install it on the Larp Based page.";
        VodkaFolderButton.IsEnabled = Directory.Exists(CnfVodkaFolder);

        if (OperatingSystem.IsLinux())
        {
            // vodka-launcher.exe needs Microsoft Edge WebView2, which Wine/Proton does not run reliably: on Linux the
            // page uses VODKA's own Linux launcher (Python and Tk) from the same release instead.
            VodkaLauncherButton.Content = VodkaLinuxInstalled ? "Open VODKA Launcher" : "Get and open VODKA Launcher";
            VodkaLauncherButton.IsEnabled = !_vodkaBusy;
            VodkaLauncherNote.Text = _vodkaNote ?? (VodkaLinuxInstalled
                ? $"VODKA's Linux launcher is in {VodkaLinuxRoot}. It keeps its own Proton prefix and saves (~/.local/share/vodka)."
                : "On Linux this downloads VODKA's own Linux launcher (vodka-linux-x86_64.tar.gz, about 13 MB) from the VODKA release, checks its SHA-256 and opens it. It needs Python 3 with Tk.");
        }
        else
        {
            var hasLauncher = File.Exists(VodkaLauncherExe);
            VodkaLauncherButton.IsEnabled = hasLauncher;
            VodkaLauncherNote.Text = _vodkaNote ?? (hasLauncher ? "" : "vodka-launcher.exe is not in the VODKA folder yet: install VODKA first.");
        }

        // One chip per runtime: teal when it is there, red when it is missing.
        VodkaRuntimeList.Items.Clear();
        foreach (var (name, relative) in VodkaRuntimes)
        {
            var full = Path.Combine(CnfVodkaFolder, relative);
            var present = Directory.Exists(full) ? Directory.EnumerateFileSystemEntries(full).Any() : File.Exists(full);
            var chip = new Border
            {
                Background = Hex(present ? "#0F2A1D" : "#3B1D1D"),
                BorderBrush = Hex(present ? "#166534" : "#B91C1C"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 5), Margin = new Thickness(0, 0, 8, 8),
                Child = new StackPanel
                {
                    Orientation = Orientation.Horizontal, Spacing = 7,
                    Children =
                    {
                        new TextBlock { Text = present ? "✓" : "✕", FontWeight = FontWeight.Bold, Foreground = Hex(present ? "#86EFAC" : "#FCA5A5"), VerticalAlignment = VerticalAlignment.Center },
                        new TextBlock { Text = name, FontSize = 12.5, Foreground = Hex("#E2E8F0"), VerticalAlignment = VerticalAlignment.Center },
                    }
                }
            };
            VodkaRuntimeList.Items.Add(chip);
            ToolTip.SetTip(chip, present ? $"Found: {Win(full)}" : $"Missing: {Win(full)}. Open VODKA Launcher to install it.");
        }
    }

    /// <summary>Opens the Larp Based page with VODKA picked (its install, game settings, Play and log are there).</summary>
    internal void VodkaToCnf_Click(object? sender, RoutedEventArgs e)
    {
        CnfNavButton.IsChecked = true;
        if (!(_cnfExpanded && CnfActive == CnfRunner.Vodka)) CnfSelectRunner(CnfRunner.Vodka);
    }

    internal void VodkaFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfVodkaFolder)) OpenFolder(CnfVodkaFolder);
    }

    internal void VodkaGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(VodkaPageUrl);

    internal void VodkaRefresh_Click(object? sender, RoutedEventArgs e)
    {
        _vodkaNote = null;
        UpdateVodkaPage();
    }

    /// <summary>Windows: starts vodka-launcher.exe from the VODKA folder. Linux: VODKA's own Linux launcher (downloaded once).</summary>
    internal async void VodkaLauncher_Click(object? sender, RoutedEventArgs e) => await OpenVodkaLauncherAsync();

    private async Task OpenVodkaLauncherAsync()
    {
        if (OperatingSystem.IsLinux())
        {
            await OpenVodkaLinuxLauncherAsync();
            return;
        }
        if (!File.Exists(VodkaLauncherExe)) return;
        try
        {
            var psi = Platforms.Current.ExeStartInfo(VodkaLauncherExe, "", CnfVodkaFolder);
            using var _ = Process.Start(psi);
            _vodkaNote = "VODKA Launcher started. Install the runtimes there, then press Check again.";
        }
        catch (Exception ex)
        {
            _vodkaNote = "Could not start vodka-launcher.exe: " + ex.Message;
        }
        UpdateVodkaPage();
    }

    // ---- Linux: VODKA's own launcher (github.com/skuza-oss/vodka, linux/README.md) ---------------------------------

    private const string VodkaLinuxAsset = "vodka-linux-x86_64.tar.gz";
    private bool _vodkaBusy;

    /// <summary>Where the Linux launcher is unpacked: the archive's own "vodka" folder under the launcher's data.</summary>
    private static string VodkaLinuxRoot => Path.Combine(Paths.Root, "vodka-linux", "vodka");
    private static string VodkaLinuxLauncher => Path.Combine(VodkaLinuxRoot, "vodka-launcher");
    private static string VodkaLinuxTagFile => Path.Combine(Paths.Root, "vodka-linux", "release.txt");
    private static bool VodkaLinuxInstalled => File.Exists(VodkaLinuxLauncher);

    private void VodkaNote(string text)
    {
        _vodkaNote = text;
        UpdateVodkaPage();
    }

    private async Task OpenVodkaLinuxLauncherAsync()
    {
        if (_vodkaBusy) return;
        _vodkaBusy = true;
        try
        {
            // VODKA's Linux launcher is Python with Tk: without them it would start and vanish with no window.
            if (await VodkaPythonProblemAsync() is { } problem)
            {
                VodkaNote(problem);
                return;
            }

            // The launcher of the installed VODKA release (or the newest one when VODKA is not installed yet).
            var tag = VodkaInstalledTag is { Length: > 0 } installedTag ? installedTag : null;
            var have = File.Exists(VodkaLinuxTagFile) ? File.ReadAllText(VodkaLinuxTagFile).Trim() : "";
            if (!VodkaLinuxInstalled || (tag != null && have != tag))
                await DownloadVodkaLinuxAsync(tag);
            if (!VodkaLinuxInstalled) return;

            var game = VodkaGamePath();
            var psi = new ProcessStartInfo(VodkaLinuxLauncher) { WorkingDirectory = VodkaLinuxRoot, UseShellExecute = false };
            if (game != null)
            {
                FillVodkaLinuxGame(game);
                psi.Environment["LARP_GAME_EXE"] = game;   // its default when it has no settings file yet
            }
            psi.RedirectStandardError = true;
            psi.RedirectStandardOutput = true;
            // Not disposed here: its output pipes stay read for as long as it runs (a closed pipe would end it on its next
            // print). It is disposed when it exits.
            var process = Process.Start(psi);
            if (process == null) throw new InvalidOperationException("the process did not start");
            int? exitCode = null;
            process.EnableRaisingEvents = true;
            process.Exited += (_, _) => { exitCode = process.ExitCode; process.Dispose(); };
            // Its output is read (and dropped) so it never blocks on a full pipe; the end of stderr is kept for a crash.
            var errors = new System.Collections.Concurrent.ConcurrentQueue<string>();
            process.ErrorDataReceived += (_, d) => { if (!string.IsNullOrWhiteSpace(d.Data)) { errors.Enqueue(d.Data); while (errors.Count > 6) errors.TryDequeue(out string? _); } };
            process.OutputDataReceived += (_, _) => { };
            process.BeginErrorReadLine();
            process.BeginOutputReadLine();

            // A launcher that closes within a few seconds with an error never showed a window: say why.
            VodkaNote("Opening VODKA Launcher...");
            await Task.Delay(TimeSpan.FromSeconds(4));
            if (exitCode is { } code && code != 0)
            {
                VodkaNote($"VODKA Launcher closed right away (exit code {code}): " + (errors.IsEmpty ? "no message." : string.Join(" ", errors)));
                return;
            }
            VodkaNote(game != null
                ? "VODKA Launcher is open with your game set. Press Check setup, then Prepare shaders before the first Play."
                : "VODKA Launcher is open. Choose your game folder there (Settings > Game Paths sets it for next time), then Check setup and Prepare shaders.");
        }
        catch (Exception ex)
        {
            VodkaNote("Could not open VODKA's Linux launcher: " + ex.Message);
        }
        finally
        {
            _vodkaBusy = false;
            UpdateVodkaPage();
        }
    }

    /// <summary>
    /// Null when python3 is 3.10 or newer and has Tk (what VODKA's Linux launcher needs); otherwise what is missing and
    /// the command that installs it on this distribution.
    /// </summary>
    private static async Task<string?> VodkaPythonProblemAsync()
    {
        string result;
        try
        {
            var psi = new ProcessStartInfo("python3")
            {
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
                ArgumentList = { "-I", "-c", "import sys\nif sys.version_info < (3, 10): print('old', sys.version.split()[0]); raise SystemExit\nimport tkinter\nprint('ok')" },
            };
            using var process = Process.Start(psi);
            if (process == null) return "python3 could not be started. " + VodkaPythonInstallHint();
            var output = process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15));
            result = (await output).Trim();
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return "VODKA's Linux launcher needs Python 3.10 or newer with Tk, and python3 is not installed. " + VodkaPythonInstallHint();
        }
        catch (TimeoutException)
        {
            return null;   // a slow python3 is no reason to stop: VODKA reports its own problems
        }
        if (result == "ok") return null;
        if (result.StartsWith("old", StringComparison.Ordinal))
            return $"VODKA's Linux launcher needs Python 3.10 or newer; this PC has Python {result[3..].Trim()}. Update Python with your package manager.";
        return "VODKA's Linux launcher needs Tk for Python (its window), which is not installed. " + VodkaPythonInstallHint();
    }

    /// <summary>The command that installs Python with Tk on this distribution (from /etc/os-release), or the common ones.</summary>
    private static string VodkaPythonInstallHint()
    {
        var ids = "";
        try
        {
            foreach (var line in File.ReadLines("/etc/os-release"))
                if (line.StartsWith("ID=", StringComparison.Ordinal) || line.StartsWith("ID_LIKE=", StringComparison.Ordinal))
                    ids += " " + line[(line.IndexOf('=') + 1)..].Trim('"').ToLowerInvariant();
        }
        catch { /* no os-release: the general hint */ }
        bool Is(params string[] names) => names.Any(n => ids.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(n));

        if (Is("arch")) return "Install it with: sudo pacman -S python tk";
        if (Is("fedora", "rhel", "centos")) return "Install it with: sudo dnf install python3 python3-tkinter";
        if (Is("debian", "ubuntu")) return "Install it with: sudo apt install python3 python3-tk";
        if (Is("opensuse", "suse", "opensuse-tumbleweed", "opensuse-leap")) return "Install it with: sudo zypper install python3 python3-tk";
        return "Install Python 3 and its Tk package, e.g. Fedora: sudo dnf install python3 python3-tkinter | Debian/Ubuntu: sudo apt install python3 python3-tk | Arch: sudo pacman -S python tk";
    }

    /// <summary>The game for VODKA: the launcher's game exe when it exists, else its game folder (VODKA takes either).</summary>
    private string? VodkaGamePath()
    {
        if (!string.IsNullOrWhiteSpace(_config.GameExe) && File.Exists(_config.GameExe)) return Path.GetFullPath(_config.GameExe);
        if (!string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder)) return Path.GetFullPath(_config.GameFolder);
        return null;
    }

    /// <summary>
    /// VODKA's Linux launcher keeps its choices in ~/.config/vodka/launcher.json and starts with no game. Its "game" is
    /// set to <paramref name="game"/> when it is empty, no longer exists, or points into VODKA's own folder (what its
    /// folder picker offers first). A game the player chose elsewhere is kept; every other setting is left as it is.
    /// </summary>
    private static void FillVodkaLinuxGame(string game)
    {
        try
        {
            var configHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            if (string.IsNullOrEmpty(configHome) || !Path.IsPathRooted(configHome))
                configHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
            var file = Path.Combine(configHome, "vodka", "launcher.json");
            var json = File.Exists(file) ? System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file)) as System.Text.Json.Nodes.JsonObject : null;
            if (File.Exists(file) && json == null) return;   // not a settings object: leave it to VODKA
            json ??= new System.Text.Json.Nodes.JsonObject();

            var saved = json["game"]?.GetValue<string>() ?? "";
            var ownFolder = Path.GetFullPath(Path.Combine(Paths.Root, "vodka-linux"));
            var keep = saved.Length > 0 && (File.Exists(saved) || Directory.Exists(saved))
                       && !Path.GetFullPath(saved).StartsWith(ownFolder, StringComparison.Ordinal);
            if (keep || saved == game) return;

            json["game"] = game;
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            var temp = file + ".tmp";
            File.WriteAllText(temp, json.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, file, overwrite: true);
        }
        catch { /* only a default: VODKA's own Browse still works */ }
    }

    /// <summary>Downloads the release's Linux archive, checks it against SHA256SUMS.txt and unpacks it.</summary>
    private async Task DownloadVodkaLinuxAsync(string? tag)
    {
        VodkaNote("Looking up the VODKA release...");
        var api = tag == null
            ? "https://api.github.com/repos/skuza-oss/vodka/releases/latest"
            : $"https://api.github.com/repos/skuza-oss/vodka/releases/tags/{Uri.EscapeDataString(tag)}";
        string archiveUrl = "", sumsUrl = "", releaseTag;
        using (var resp = await NvidiaHttp.GetAsync(api))
        {
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            releaseTag = JsonText(doc.RootElement, "tag_name");
            foreach (var asset in doc.RootElement.GetProperty("assets").EnumerateArray())
            {
                var name = JsonText(asset, "name");
                if (name == VodkaLinuxAsset) archiveUrl = JsonText(asset, "browser_download_url");
                else if (name == "SHA256SUMS.txt") sumsUrl = JsonText(asset, "browser_download_url");
            }
        }
        if (archiveUrl.Length == 0 || sumsUrl.Length == 0)
        {
            VodkaNote($"VODKA {releaseTag} has no {VodkaLinuxAsset} (or no SHA256SUMS.txt): its Linux launcher is not available for this release.");
            return;
        }

        // The expected hash: the line "<sha256>  vodka-linux-x86_64.tar.gz" of SHA256SUMS.txt.
        var sums = await NvidiaHttp.GetStringAsync(sumsUrl);
        var expected = sums.Split('\n')
            .Select(line => line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .FirstOrDefault(parts => parts.Length == 2 && parts[1].TrimStart('*') == VodkaLinuxAsset)?[0];
        if (expected == null)
        {
            VodkaNote($"SHA256SUMS.txt of VODKA {releaseTag} does not list {VodkaLinuxAsset}: nothing was installed.");
            return;
        }

        var home = Path.Combine(Paths.Root, "vodka-linux");
        Directory.CreateDirectory(home);
        var archive = Path.Combine(home, VodkaLinuxAsset);
        VodkaNote($"Downloading VODKA's Linux launcher ({releaseTag})...");
        await using (var source = await NvidiaHttp.GetStreamAsync(archiveUrl))
        await using (var file = File.Create(archive))
            await source.CopyToAsync(file);

        string actual;
        await using (var file = File.OpenRead(archive))
            actual = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(file)).ToLowerInvariant();
        if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(archive);
            VodkaNote($"The download does not match SHA256SUMS.txt (expected {expected}, got {actual}). Nothing was installed.");
            return;
        }

        // A fresh copy: the old one is replaced, VODKA's own settings, prefix and saves (~/.config/vodka,
        // ~/.local/share/vodka) are not in this folder and stay.
        VodkaNote("Unpacking...");
        var staging = Path.Combine(home, "staging");
        if (Directory.Exists(staging)) Directory.Delete(staging, true);
        Directory.CreateDirectory(staging);
        await using (var file = File.OpenRead(archive))
        await using (var gzip = new System.IO.Compression.GZipStream(file, System.IO.Compression.CompressionMode.Decompress))
            await System.Formats.Tar.TarFile.ExtractToDirectoryAsync(gzip, staging, overwriteFiles: true);
        var unpacked = Path.Combine(staging, "vodka");
        if (!File.Exists(Path.Combine(unpacked, "vodka-launcher")))
        {
            VodkaNote("The archive has no vodka/vodka-launcher: nothing was installed.");
            return;
        }
        if (Directory.Exists(VodkaLinuxRoot)) Directory.Delete(VodkaLinuxRoot, true);
        Directory.Move(unpacked, VodkaLinuxRoot);
        Directory.Delete(staging, true);
        File.Delete(archive);
        File.WriteAllText(VodkaLinuxTagFile, releaseTag);
    }
}
