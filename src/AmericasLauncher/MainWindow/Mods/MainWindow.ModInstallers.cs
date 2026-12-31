// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods Installer: the mods whose author ships an installer script or program (Kerosene, Menyoo DX12, Vice Mod + Custom
/// Radio, Truekeys-Only), ported from upstream. The installers are for Windows, so on Linux they are started like this:
///  - a PowerShell script (.ps1) runs with PowerShell 7 ("pwsh") when it is installed;
///  - a .bat/.cmd script or an .exe runs in Wine's cmd, through the same Proton the games use;
///  - Kerosene falls back to copying its files itself when its installer fails (its layout is documented by the author).
/// Nothing here is tied to one PC: folders come from the runners' settings and the tools are looked up on PATH.
/// </summary>
public partial class MainWindow
{
    // ---- Targets: the runners a mod can go into ---------------------------------------------------------------------

    /// <summary>
    /// A runner a mod can be installed into. ExeDir holds the runner's exe (larp keeps it in bin), RootDir is the folder
    /// the installers are given for it, ModsDir is the runner's mods folder. <paramref name="UsedByFork"/>: one of the
    /// player's runners based on this one (VODKA Linux on VODKA) is installed. It runs from a folder that links to this
    /// runner's, so its mods and the files beside its exe are this folder's, even when this runner's own exe is not there.
    /// </summary>
    private sealed record ModTarget(string Name, string RootDir, string ExeDir, string Exe, string ModsDir, bool Larp, bool ByName,
        bool UsedByFork = false)
    {
        public bool HasExe => UsedByFork || (Directory.Exists(ExeDir) && File.Exists(Path.Combine(ExeDir, Exe)));
    }

    /// <summary>
    /// True when one of the player's runners based on <paramref name="runner"/> is installed. The base runner's folder,
    /// which that runner's mods go into, is made when it is not there yet (its own install was removed, or never made).
    /// </summary>
    private bool UsedByFork(CnfRunner runner, string folder)
    {
        if (!_profiles.Any(p => RunnerBase.RunnerOf(p) == runner && RunnerInstalled(p))) return false;
        try { Directory.CreateDirectory(folder); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
        return true;
    }

    private List<ModTarget> ModTargets()
    {
        static ModTarget Larp(string name, string root) =>
            new(name, root, Path.Combine(root, "bin"), "larp.exe", Path.Combine(root, "mods"), true, false);
        var targets = new List<ModTarget>
        {
            new("VODKA", CnfVodkaFolder, CnfVodkaFolder, CnfService.VodkaExe, Path.Combine(CnfVodkaFolder, "mods"), true, false,
                UsedByFork(CnfRunner.Vodka, CnfVodkaFolder)),
            new("Vodka-RDNA", CnfVodkaRdnaFolder, CnfVodkaRdnaFolder, CnfService.VodkaExe, Path.Combine(CnfVodkaRdnaFolder, "mods"), true, false,
                UsedByFork(CnfRunner.VodkaRdna, CnfVodkaRdnaFolder)),
            Larp("Larpcity (Community)", CnfCommunityFolder),
            Larp("Larp More Better", CnfLmbFolder),
            Larp("Original CNF", CnfOriginalFolder),
            Larp("Gimzzy", CnfGimzzyFolder),
            new("VIctory - Bogdy", BogdyPackage.Root, BogdyPackage.Root, BogdyPackage.Exe, Path.Combine(BogdyPackage.Root, "mods"), false, false),
            new("MiniXS", CnfMiniXsFolder, CnfMiniXsFolder, CnfService.MiniXsExe, Path.Combine(CnfMiniXsFolder, "mods"), true, true),
        };
        return targets;
    }

    private List<ModTarget> ModTargetsWithExe() => ModTargets().Where(t => t.HasExe).ToList();

    /// <summary>Asks which runner (and, with <paramref name="modes"/>, which mode). Null when cancelled or when no runner has its exe.</summary>
    private async Task<(ModTarget Target, string? Mode)?> AskModInstallAsync(string title, List<ModTarget> rows, (string Key, string Label)[]? modes = null, string? ask = null)
    {
        if (rows.Count == 0)
        {
            await LocBox.Show("No runner with its game exe was found. Install the runner first, then try again.", title, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var targetRadios = rows.Select((t, i) => new RadioButton
        {
            Content = $"{t.Name}   ({t.RootDir})", GroupName = "ModTarget", IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0")
        }).ToList();
        var modeRadios = (modes ?? []).Select((m, i) => new RadioButton
        {
            Content = m.Label, GroupName = "ModMode", IsChecked = i == modes!.Length - 1,
            Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0")
        }).ToList();
        var ok = new Button { Content = "Install", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true };
        var win = NewDialog(title, 680, 0);
        (ModTarget, string?)? chosen = null;
        ok.Click += (_, _) =>
        {
            var i = targetRadios.FindIndex(r => r.IsChecked == true);
            var m = modeRadios.FindIndex(r => r.IsChecked == true);
            if (i >= 0) chosen = (rows[i], m >= 0 ? modes![m].Key : null);
            win.Close();
        };
        var body = new List<Control> { Txt(ask ?? "Which runner is it for?", 14, "#F8FAFC") };
        body.AddRange(targetRadios);
        if (modeRadios.Count > 0)
        {
            body.Add(Txt("Mode:", 14, "#F8FAFC"));
            body.AddRange(modeRadios);
        }
        win.Content = DialogLayout(body, ok, cancel);
        await Dialogs.ShowAsync(win, this);
        return chosen;
    }

    // ---- Running an installer ---------------------------------------------------------------------------------------

    /// <summary>A script or program of a mod, and what it is started with. Args are native paths; Wine gets them converted.</summary>
    private sealed record ModScript(string Path, string[] Args, string WorkDir, IReadOnlyDictionary<string, string?>? Env = null);

    /// <summary>The first match of <paramref name="name"/> in the folders of PATH, or null.</summary>
    private static string? ModFindTool(string name)
    {
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(System.IO.Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = System.IO.Path.Combine(dir, name);
                if (File.Exists(candidate)) return candidate;
            }
            catch (ArgumentException) { /* a broken PATH entry */ }
        }
        return null;
    }

    private static string ModQuote(string s) => s.Length > 0 && s.IndexOfAny([' ', '\t', '"']) < 0 ? s : "\"" + s.Replace("\"", "\\\"") + "\"";

    /// <summary>
    /// A path argument as Wine sees it (a drive path); anything else stays as it is, a Windows switch such as /S
    /// included (rooted on Linux, but not a path that is there).
    /// </summary>
    private static string ModWineArg(string a) => !OperatingSystem.IsWindows() && System.IO.Path.IsPathRooted(a) && !IsWindowsSwitch(a) ? Win(a) : a;

    private static bool IsWindowsSwitch(string a) =>
        System.Text.RegularExpressions.Regex.IsMatch(a, @"^/[A-Za-z?][A-Za-z0-9?-]*(?:[=:].*)?$") && !File.Exists(a) && !Directory.Exists(a);

    /// <summary>How the script is started on this system, or null with the reason (a tool that is missing).</summary>
    private ProcessStartInfo? ModStartInfo(ModScript s, out string? problem)
    {
        problem = null;
        var ext = System.IO.Path.GetExtension(s.Path).ToLowerInvariant();
        var windows = OperatingSystem.IsWindows();
        if (ext == ".ps1")
        {
            var shell = windows ? "powershell.exe" : ModFindTool("pwsh");
            if (shell == null)
            {
                problem = "This installer is a PowerShell script, and PowerShell 7 (pwsh) was not found on this PC. Install it from your distribution (for example the \"powershell\" package from Microsoft's repository), then try again.";
                return null;
            }
            var psi = new ProcessStartInfo(shell) { WorkingDirectory = s.WorkDir, UseShellExecute = false };
            psi.ArgumentList.Add("-NoProfile");
            if (windows) { psi.ArgumentList.Add("-ExecutionPolicy"); psi.ArgumentList.Add("Bypass"); }
            psi.ArgumentList.Add("-File");
            psi.ArgumentList.Add(s.Path);
            foreach (var a in s.Args) psi.ArgumentList.Add(a);
            return psi;
        }
        if (windows)
        {
            if (ext == ".exe")
            {
                var psi = new ProcessStartInfo(s.Path) { WorkingDirectory = s.WorkDir, UseShellExecute = false };
                foreach (var a in s.Args) psi.ArgumentList.Add(a);
                return psi;
            }
            return new ProcessStartInfo("cmd.exe") { WorkingDirectory = s.WorkDir, UseShellExecute = false,
                Arguments = "/d /c \"" + ModQuote(s.Path) + " " + string.Join(" ", s.Args.Select(ModQuote)) + "\"" };
        }
        var wineArgs = string.Join(" ", s.Args.Select(a => ModQuote(ModWineArg(a))));
        return ext == ".exe"
            ? Platforms.Current.ExeStartInfo(Win(s.Path), wineArgs, s.WorkDir)
            : Platforms.Current.ExeStartInfo("cmd.exe", "/d /c " + ModQuote("\"" + Win(s.Path) + "\" " + wineArgs), s.WorkDir);
    }

    /// <summary>
    /// Runs the script in a log window (its output, and a line to answer its questions). Returns its exit code, or -1
    /// when it could not be started. The window stays open for the player to read.
    /// </summary>
    private async Task<int> RunModScriptAsync(string title, ModScript script, IReadOnlyList<string>? hints = null)
    {
        var psi = ModStartInfo(script, out var problem);
        if (psi == null)
        {
            await LocBox.Show(problem ?? "The installer could not be started.", title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return -1;
        }
        var box = new TextBox
        {
            IsReadOnly = true, TextWrapping = TextWrapping.NoWrap, FontSize = 12, Background = Brushes.Transparent, BorderThickness = new Thickness(0),
            Foreground = Hex("#E2E8F0"), FontFamily = new FontFamily("Cascadia Mono,Consolas,DejaVu Sans Mono,monospace"),
        };
        var input = new TextBox { Watermark = "Type an answer and press Enter", FontSize = 12.5 };
        var send = new Button { Content = "Send", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(14, 5), Margin = new Thickness(8, 0, 0, 0) };
        Action<string>? sendLine = null;
        // The same text also goes to logs/<title>.log, so a failure can be read after the window is closed.
        var record = new System.Text.StringBuilder();
        void Append(string line)
        {
            lock (record) record.AppendLine(line);
            Dispatcher.UIThread.Post(() => { box.Text += line + "\n"; box.CaretIndex = box.Text.Length; });
        }
        void Submit()
        {
            var text = input.Text ?? "";
            input.Text = "";
            Append("> " + text);
            sendLine?.Invoke(text);
        }
        input.KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.Enter) { e.Handled = true; Submit(); } };
        send.Click += (_, _) => Submit();
        var bottom = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumn(send, 1);
        bottom.Children.Add(input);
        bottom.Children.Add(send);
        var dock = new DockPanel { Margin = new Thickness(16) };
        DockPanel.SetDock(bottom, Dock.Bottom);
        dock.Children.Add(bottom);
        dock.Children.Add(new Border { Background = Hex("#0F131C"), BorderBrush = Hex("#273145"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(4), Child = box });
        var win = NewDialog(title, 860, 520);
        win.Content = dock;
        win.Show(this);

        Append($"{title}\n> {System.IO.Path.GetFileName(script.Path)} {string.Join(" ", script.Args)}\n");
        foreach (var hint in hints ?? []) Append(hint);
        if (hints is { Count: > 0 }) Append("");
        try
        {
            var code = await ProcessRunner.RunInteractiveAsync(psi, Append, send2 => sendLine = send2, default, script.Env, closeInput: false, partial: Append);
            Append($"\nFinished (exit code {code}).");
            return code;
        }
        catch (Exception ex)
        {
            Append("ERROR: " + ex.Message);
            return -1;
        }
        finally
        {
            sendLine = null;
            try
            {
                var logs = System.IO.Path.Combine(Paths.Root, "logs");
                Directory.CreateDirectory(logs);
                var name = new string(title.Select(c => char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : '-').ToArray()).Trim('-');
                lock (record) File.WriteAllText(System.IO.Path.Combine(logs, "mod-" + name + ".log"), record.ToString());
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the window still shows it */ }
        }
    }

    // ---- The cards --------------------------------------------------------------------------------------------------

    private sealed record ModCardHandles(Button Install, Button? Update, Button Delete, TextBlock Status, TextBlock Runners);

    private readonly List<Action> _modRefreshers = new();
    private bool _modCardsBuilt;

    /// <summary>A card of the Mods page: the page's ModCard style (two columns of compact cards).</summary>
    private static Border ModCard(Control child)
    {
        var card = new Border { Child = child };
        card.Classes.Add("ModCard");
        return card;
    }

    /// <summary>A text of a mod card with one of the page's styles (ModTitle, ModDesc, ModWarning, ModStatus, ModRunners).</summary>
    private static TextBlock ModText(string text, string style)
    {
        var block = new TextBlock { Text = text };
        block.Classes.Add(style);
        return block;
    }

    private ModCardHandles BuildModCard(string title, string description, string pageUrl, Func<Task> install, Func<Task>? update, Func<Task> delete,
        string? warning = null)
    {
        var stack = new StackPanel();
        stack.Children.Add(ModText(title, "ModTitle"));
        // Three lines at most; the whole text shows on hover.
        var desc = ModText(description, "ModDesc");
        ToolTip.SetTip(desc, description);
        stack.Children.Add(desc);
        // Upstream v3.4.5's About warnings (Truekeys, Menyoo): always shown in full, in the warning colour.
        if (warning != null) stack.Children.Add(ModText(warning, "ModWarning"));
        var row = new WrapPanel();
        Button Make(string label, bool primary, Func<Task> action)
        {
            var b = new Button { Content = label, Theme = Dialogs.Theme(primary ? "PatriotBlueButton" : "SecondaryButton") };
            b.Click += async (_, _) => await action();
            row.Children.Add(b);
            return b;
        }
        var i = Make("Install", true, install);
        var u = update == null ? null : Make("Update", false, update);
        var g = Make("GitHub", false, () => { ExternalLink.Open(pageUrl); return Task.CompletedTask; });
        var d = Make("Delete", false, delete);
        stack.Children.Add(row);
        var status = ModText("", "ModStatus");
        var runners = ModText("", "ModRunners");
        stack.Children.Add(status);
        stack.Children.Add(runners);
        ModsExtraPanel.Children.Add(ModCard(stack));
        return new ModCardHandles(i, u, d, status, runners);
    }

    /// <summary>Builds every card of the Mods Installer once, in upstream's order; later calls only refresh them.</summary>
    private void EnsureModInstallerCards()
    {
        if (ModsExtraPanel == null) return;
        if (!_modCardsBuilt)
        {
            _modCardsBuilt = true;
            BuildTrueKeysCard();
            BuildMenyooCard();
            BuildRadioCard();
            EnsureAchievementsCard();
            BuildKeroseneCard();
            BuildReleaseModCards();   // upstream v3.4: VarIable Weather Everywhere, FasterMP, Modmee
            BuildLeonidaCard();       // upstream v3.4.8
            BuildHomesteadCard();
        }
        else EnsureAchievementsCard();
        foreach (var refresh in _modRefreshers) refresh();
    }

    private static string ModLatestText(string? installedTag, string? latest) =>
        latest == null ? "" : string.Equals(installedTag, latest, StringComparison.OrdinalIgnoreCase) ? $"Up to date ({latest})." : $"Latest version: {latest}";

    /// <summary>True when the author's PowerShell installers can run here: always on Windows, else with pwsh on PATH.</summary>
    private static bool ModCanRunPowerShell() => OperatingSystem.IsWindows() || ModFindTool("pwsh") != null;

    /// <summary>Copies a file when it is missing or when <paramref name="overwrite"/> is set; keeps the player's own files.</summary>
    private static void ModCopyFile(string from, string to, bool overwrite)
    {
        if (File.Exists(to) && !overwrite) return;
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.Copy(from, to, overwrite: true);
    }

    /// <summary>Copies a whole folder; files already there are kept unless <paramref name="overwrite"/> is set.</summary>
    private static void ModCopyTree(string from, string to, bool overwrite)
    {
        if (!Directory.Exists(from)) return;
        foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
            ModCopyFile(file, Path.Combine(to, Path.GetRelativePath(from, file)), overwrite);
    }

    // ---- Kerosene ---------------------------------------------------------------------------------------------------

    private bool _keroseneBusy;
    private string? _keroseneLatest;
    private ModCardHandles? _kerosene;

    private static string KeroseneVersionOf(ModTarget t)
    {
        try
        {
            var file = Path.Combine(t.ModsDir, "Kerosene", "version.txt");
            return File.Exists(file) ? File.ReadAllText(file).Trim() : "?";
        }
        catch (IOException) { return "?"; }
    }

    private List<ModTarget> KeroseneInstalled() => ModTargets().Where(t => File.Exists(Path.Combine(t.ModsDir, "Kerosene.asi"))).ToList();

    private void BuildKeroseneCard()
    {
        _kerosene = BuildModCard("Kerosene",
            "A mod menu for the game. Install downloads the release that fits the runner, checks its SHA-256 and runs the author's own installer. On Linux the installer runs in Wine, and when that fails the launcher copies Kerosene's files itself. Delete removes Kerosene.asi and ViceHook.dll; your Kerosene folder (settings) is kept.",
            KeroseneService.RepoUrl, () => KeroseneInstallAsync(null), KeroseneUpdateAsync, KeroseneDeleteAsync);
        _modRefreshers.Add(RefreshKerosene);
        RefreshKerosene();
    }

    private void RefreshKerosene()
    {
        if (_kerosene == null) return;
        var installed = KeroseneInstalled();
        _kerosene.Install.IsEnabled = !_keroseneBusy;
        _kerosene.Update!.IsEnabled = !_keroseneBusy && installed.Count > 0;
        _kerosene.Delete.IsEnabled = !_keroseneBusy && installed.Count > 0;
        _kerosene.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(t => $"{t.Name} ({KeroseneVersionOf(t)})")));
        _kerosene.Status.Text = _keroseneBusy ? Localizer.T("Working...") : ModLatestText(installed.Count > 0 ? KeroseneVersionOf(installed[0]).TrimStart('v') : null, _keroseneLatest?.TrimStart('v'));
        _kerosene.Status.IsVisible = _kerosene.Status.Text.Length > 0;
    }

    private async Task KeroseneUpdateAsync()
    {
        foreach (var t in KeroseneInstalled()) await KeroseneInstallAsync(t);
    }

    /// <summary>Installs Kerosene into <paramref name="given"/>, or into the runner the player picks.</summary>
    private async Task KeroseneInstallAsync(ModTarget? given)
    {
        if (_keroseneBusy) return;
        var target = given;
        if (target == null)
        {
            var pick = await AskModInstallAsync("Install Kerosene", ModTargetsWithExe(), ask: "Which runner is Kerosene for?");
            if (pick == null) return;
            target = pick.Value.Target;
        }
        _keroseneBusy = true;
        RefreshKerosene();
        try
        {
            var release = await KeroseneService.FetchLatestAsync();
            _keroseneLatest = release.Tag;
            var package = await KeroseneService.PrepareAsync(release, target.Larp ? KeroseneService.Kind.Larp : KeroseneService.Kind.Victory);
            // The author's installer: it is given the runner's folder ("minixs" for MiniXS, which loads its mods by itself).
            var folder = target.ByName ? "minixs" : target.RootDir;
            // The author's installer may put its own loader over VISE's: VISE's is put back afterwards.
            var viseLoader = Path.Combine(target.ExeDir, "xinput1_4.dll");
            var keptLoader = LeonidaPackage.HasViseLoader(target.ExeDir) ? await File.ReadAllBytesAsync(viseLoader) : null;
            var code = await RunModScriptAsync($"Install Kerosene {release.Tag} for {target.Name}",
                new ModScript(Path.Combine(package, "install.bat"), [folder, "/y", "/nopause"], package));
            if (keptLoader != null && (!File.Exists(viseLoader) || !(await File.ReadAllBytesAsync(viseLoader)).AsSpan().SequenceEqual(keptLoader)))
            {
                await File.WriteAllBytesAsync(viseLoader, keptLoader);
                Log($"[Kerosene] VISE's xinput1_4.dll was put back beside {target.Exe}: {target.Name} loads ViceHook from its mods folder itself.");
            }
            if (code != 0 || !File.Exists(Path.Combine(target.ModsDir, "Kerosene.asi")))
            {
                Log($"[Kerosene] The installer did not finish (exit {code}). Copying the files without it.");
                KeroseneCopyFiles(package, target, release.Tag);
            }
        }
        catch (Exception ex)
        {
            await LocBox.Show("Could not install Kerosene: " + ex.Message, "Kerosene", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _keroseneBusy = false;
            RefreshKerosene();
        }
    }

    /// <summary>
    /// What the installer does, by hand: Kerosene.asi, ViceHook.dll and the Kerosene folder go into the mods folder; the
    /// small loader xinput1_4.dll (which starts ViceHook) goes beside the runner's exe, except for MiniXS, which loads
    /// its mods itself. Files are looked up by name in the unpacked package, so a changed layout still works.
    /// </summary>
    private static void KeroseneCopyFiles(string package, ModTarget target, string tag)
    {
        string? Find(string name) => Directory.EnumerateFiles(package, name, SearchOption.AllDirectories).FirstOrDefault();
        var asi = Find("Kerosene.asi") ?? throw new FileNotFoundException("Kerosene.asi is not in the package.");
        var hook = Find("ViceHook.dll") ?? throw new FileNotFoundException("ViceHook.dll is not in the package.");
        Directory.CreateDirectory(target.ModsDir);
        File.Copy(asi, Path.Combine(target.ModsDir, "Kerosene.asi"), true);
        File.Copy(hook, Path.Combine(target.ModsDir, "ViceHook.dll"), true);
        var folder = Directory.EnumerateDirectories(package, "Kerosene", SearchOption.AllDirectories).FirstOrDefault();
        var dest = Path.Combine(target.ModsDir, "Kerosene");
        if (folder != null)
            foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
            {
                var to = Path.Combine(dest, Path.GetRelativePath(folder, file));
                Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                File.Copy(file, to, true);
            }
        Directory.CreateDirectory(dest);
        File.WriteAllText(Path.Combine(dest, "version.txt"), tag);
        // VISE's loader (Leonida Exchange, Vice Mod) is kept: VODKA and Vodka-RDNA load ViceHook from mods themselves.
        if (!target.ByName && Find("xinput1_4.dll") is { } loader && target.HasExe && !LeonidaPackage.HasViseLoader(target.ExeDir))
            File.Copy(loader, Path.Combine(target.ExeDir, "xinput1_4.dll"), true);
    }

    private async Task KeroseneDeleteAsync()
    {
        var installed = KeroseneInstalled();
        if (_keroseneBusy || installed.Count == 0) return;
        if (await LocBox.Show("Remove Kerosene.asi and ViceHook.dll from: " + string.Join(", ", installed.Select(t => t.Name)) + "? The Kerosene folder with your settings is kept.",
                "Kerosene", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var errors = new List<string>();
        foreach (var t in installed)
            try
            {
                foreach (var name in new[] { "Kerosene.asi", "ViceHook.dll" })
                    File.Delete(Path.Combine(t.ModsDir, name));
            }
            catch (Exception ex) { errors.Add(t.Name + ": " + ex.Message); }
        RefreshKerosene();
        if (errors.Count > 0)
            await LocBox.Show("Could not remove everything: " + string.Join("; ", errors), "Kerosene", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    // ---- Menyoo DX12 ------------------------------------------------------------------------------------------------

    private bool _menyooBusy;
    private string? _menyooLatest;
    private ModCardHandles? _menyoo;

    private static readonly (string Key, string Label)[] MenyooModes =
    [
        ("trainer", "Trainer (solo mod menu)"),
        ("online", "Online Co-Op (shared world)"),
        ("both", "Both (Trainer + Online Co-Op)"),
    ];

    /// <summary>The runners it is installed for: its uninstaller is in the folder of the runner's exe.</summary>
    private List<ModTarget> MenyooInstalled() => ModTargetsWithExe()
        .Where(t => File.Exists(Path.Combine(t.ExeDir, "Uninstall-Menyoo.cmd")) || File.Exists(Path.Combine(t.ModsDir, MenyooDll))).ToList();

    /// <summary>Menyoo's "mods folder" install: the proxy under another name than dxgi.dll, so no other dxgi.dll mod is touched.</summary>
    private const string MenyooDll = "MenyooDX12.dll";

    /// <summary>
    /// What the installer does in "mods folder" mode (documented in Menyoo's INSTALL.md), without PowerShell: the mode's DLL
    /// (MenyooService.ModsDll) goes into the runner's mods folder as MenyooDX12.dll, and menyooStuff (the release's own folder plus its config files)
    /// beside it. The player's own files in menyooStuff are never replaced. The mode and version are written for Update.
    /// </summary>
    private static void MenyooCopyFiles(string package, ModTarget t, string mode, string tag)
    {
        var dll = MenyooService.ModsDll(package, mode)
                  ?? throw new FileNotFoundException($"The release has no Menyoo DLL for the {mode} mode (bins/{mode}/MenyooDX12.dll or dxgi.dll).");
        var stuff = Path.Combine(t.ModsDir, "menyooStuff");
        Directory.CreateDirectory(stuff);
        ModCopyFile(dll, Path.Combine(t.ModsDir, MenyooDll), overwrite: true);
        ModCopyTree(Path.Combine(package, "menyooStuff"), stuff, overwrite: false);
        var config = Path.Combine(package, "config");
        ModCopyTree(Path.Combine(config, "languages"), Path.Combine(stuff, "languages"), overwrite: true);
        ModCopyTree(Path.Combine(config, "scripts"), Path.Combine(stuff, "scripts"), overwrite: false);
        foreach (var name in new[] { "names.json", "rvas.json", "names.example.json", "rvas.example.json", "keybinds.example.ini" })
            if (File.Exists(Path.Combine(config, name))) ModCopyFile(Path.Combine(config, name), Path.Combine(stuff, name), overwrite: true);
        // The settings file starts from the release's example and is then the player's.
        if (File.Exists(Path.Combine(config, "menyooConfig.example.ini")))
            ModCopyFile(Path.Combine(config, "menyooConfig.example.ini"), Path.Combine(stuff, "menyooConfig.ini"), overwrite: false);
        File.WriteAllText(Path.Combine(stuff, "version.txt"), tag);
        File.WriteAllText(Path.Combine(stuff, "install_mode.txt"), mode);
    }

    private static string MenyooModeOf(ModTarget t)
    {
        try
        {
            var file = Path.Combine(t.ModsDir, "menyooStuff", "install_mode.txt");
            var mode = File.Exists(file) ? File.ReadAllText(file).Trim() : "";
            return MenyooModes.Any(m => m.Key == mode) ? mode : "both";
        }
        catch (IOException) { return "both"; }
    }

    private void BuildMenyooCard()
    {
        _menyoo = BuildModCard("Menyoo DX12",
            "A trainer and Online Co-Op mod menu. Install asks which runner and which mode, downloads the release, checks it and runs the author's PowerShell installer. Without PowerShell (pwsh on Linux), the launcher copies the files into the runner's mods folder instead, as the author's guide describes. Update installs the newest release again; Delete removes it (your menyooStuff folder is kept).",
            MenyooService.RepoUrl, MenyooInstallAsync, () => MenyooRunAsync("update"), () => MenyooRunAsync("uninstall"),
            "Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue.");
        _modRefreshers.Add(RefreshMenyoo);
        RefreshMenyoo();
    }

    private void RefreshMenyoo()
    {
        if (_menyoo == null) return;
        var installed = MenyooInstalled();
        _menyoo.Install.IsEnabled = !_menyooBusy;
        _menyoo.Update!.IsEnabled = !_menyooBusy && installed.Count > 0;
        _menyoo.Delete.IsEnabled = !_menyooBusy && installed.Count > 0;
        _menyoo.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(t => t.Name)));
        _menyoo.Status.Text = _menyooBusy ? Localizer.T("Working...") : _menyooLatest == null ? "" : $"Latest version: {_menyooLatest}";
        _menyoo.Status.IsVisible = _menyoo.Status.Text.Length > 0;
    }

    /// <summary>The installer of the release: Windows starts its .cmd, other systems its scripts/install.ps1 (the .cmd only starts that).</summary>
    private static ModScript MenyooScript(string packageDir, string[] psArgs) =>
        OperatingSystem.IsWindows()
            ? new ModScript(Path.Combine(packageDir, "Install-Menyoo.cmd"), psArgs, packageDir)
            : new ModScript(Path.Combine(packageDir, "scripts", "install.ps1"), psArgs, packageDir);

    private async Task MenyooInstallAsync()
    {
        if (_menyooBusy) return;
        var pick = await AskModInstallAsync("Install Menyoo DX12", ModTargetsWithExe(), MenyooModes, "Which runner is Menyoo for?");
        if (pick == null) return;
        await MenyooRunAsync("install", pick.Value.Target, pick.Value.Mode ?? "both");
    }

    /// <summary>install, update or uninstall for one runner (the picked one, else each runner it is installed for).</summary>
    private async Task MenyooRunAsync(string action, ModTarget? one = null, string mode = "both")
    {
        if (_menyooBusy) return;
        var targets = one != null ? [one] : MenyooInstalled();
        if (targets.Count == 0) return;
        if (action == "uninstall" && await LocBox.Show("Remove Menyoo DX12 from: " + string.Join(", ", targets.Select(t => t.Name)) + "?",
                "Menyoo DX12", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _menyooBusy = true;
        RefreshMenyoo();
        try
        {
            var release = await MenyooService.FetchLatestAsync();
            _menyooLatest = release.Tag;
            var pkg = await MenyooService.PrepareAsync(release);
            var canScript = ModCanRunPowerShell();
            if (!canScript) Log("[Menyoo] PowerShell (pwsh) was not found: copying the files into the runner's mods folder instead.");
            foreach (var t in targets)
            {
                var code = -1;
                if (canScript)
                {
                    var args = new List<string> { "-GameDir", t.ExeDir };
                    if (action == "install") { args.Add("-Mode"); args.Add(mode); }
                    else if (action == "update") args.Add("-Update");
                    else args.Add("-Uninstall");
                    code = await RunModScriptAsync($"Menyoo DX12 {release.Tag}: {action} for {t.Name}", MenyooScript(pkg, args.ToArray()));
                    if (code == 0) continue;
                    Log($"[Menyoo] The installer did not finish (exit {code}). Doing it without the installer.");
                }
                if (action == "uninstall")
                    ModPackage.Delete(t.ModsDir, MenyooDll);   // menyooStuff (your vehicles, outfits, settings) is kept
                else
                    MenyooCopyFiles(pkg, t, action == "update" ? MenyooModeOf(t) : mode, release.Tag);
            }
        }
        catch (Exception ex)
        {
            await LocBox.Show("Menyoo DX12: " + ex.Message, "Menyoo DX12", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _menyooBusy = false;
            RefreshMenyoo();
        }
    }

    // ---- Vice Mod + Custom Radio ------------------------------------------------------------------------------------

    private const string RadioApi = "https://api.github.com/repos/kunaiss/GTA-6-Custom-Radio-Station/releases/latest";
    private const string RadioPage = "https://github.com/kunaiss/GTA-6-Custom-Radio-Station";
    private const string RadioInstallerName = "Install-GTA6-Custom-Radio.cmd";
    private const string RadioAsi = "gta6-custom-radio.asi";
    private const string RadioStartMarker = "#__GTA6CR_PS_START__";

    private bool _radioBusy;
    private string? _radioLatest;
    private ModCardHandles? _radio;

    /// <summary>The larp runners and VODKA (the author's installer does not know MiniXS).</summary>
    private List<ModTarget> RadioTargets() => ModTargetsWithExe().Where(t => t.Larp && !t.ByName).ToList();

    private List<ModTarget> RadioInstalled() => RadioTargets().Where(t => File.Exists(Path.Combine(t.ExeDir, "plugins", RadioAsi))).ToList();

    private void BuildRadioCard()
    {
        _radio = BuildModCard("Vice Mod + Custom Radio",
            "Adds a Custom radio station with your own music. Install downloads the author's installer, checks it and runs it for the runner you pick (it also offers VISE, which the mod needs). Without PowerShell (pwsh on Linux) it copies the files itself, which needs VISE installed first. Delete keeps your music and settings.",
            RadioPage, () => RadioRunAsync("/install"), () => RadioRunAsync("/install", update: true), () => RadioRunAsync("/uninstall"));
        _modRefreshers.Add(RefreshRadio);
        RefreshRadio();
    }

    private void RefreshRadio()
    {
        if (_radio == null) return;
        var installed = RadioInstalled();
        _radio.Install.IsEnabled = !_radioBusy;
        _radio.Update!.IsEnabled = !_radioBusy && installed.Count > 0;
        _radio.Delete.IsEnabled = !_radioBusy && installed.Count > 0;
        _radio.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(t => t.Name)));
        _radio.Status.Text = _radioBusy ? Localizer.T("Working...") : _radioLatest == null ? "" : $"Latest version: {_radioLatest}";
        _radio.Status.IsVisible = _radio.Status.Text.Length > 0;
    }

    /// <summary>
    /// The author's installer is a .cmd with its PowerShell code after a marker line. Windows runs it as it is; elsewhere
    /// the code after the marker is run by pwsh with the same variables the .cmd sets for it.
    /// </summary>
    private static ModScript RadioScript(string cmdPath, string[] args)
    {
        if (OperatingSystem.IsWindows()) return new ModScript(cmdPath, args, Path.GetDirectoryName(cmdPath)!);
        var text = File.ReadAllText(cmdPath);
        var at = text.IndexOf(RadioStartMarker, StringComparison.Ordinal);
        if (at < 0) throw new InvalidDataException("The installer has no PowerShell code in it.");
        var ps1 = Path.ChangeExtension(cmdPath, ".ps1");
        File.WriteAllText(ps1, text[(at + RadioStartMarker.Length)..]);
        var dir = Path.GetDirectoryName(cmdPath)! + Path.DirectorySeparatorChar;
        var env = new Dictionary<string, string?>
        {
            ["GTA6CR_SCRIPT_PATH"] = cmdPath, ["GTA6CR_SCRIPT_DIR"] = dir, ["GTA6CR_NONINTERACTIVE"] = "1",
            ["GTA6CR_ARG1"] = args.ElementAtOrDefault(0) ?? "", ["GTA6CR_ARG2"] = args.ElementAtOrDefault(1) ?? "",
            ["GTA6CR_ARG3"] = args.ElementAtOrDefault(2) ?? "", ["GTA6CR_ARG4"] = args.ElementAtOrDefault(3) ?? "",
        };
        return new ModScript(ps1, [], Path.GetDirectoryName(cmdPath)!, env);
    }

    /// <summary>
    /// The author's manual install, without PowerShell: the release zip's plugins folder goes next to the runner's exe
    /// (VISE must be there already). The mod's own files are replaced; your music, radio.ini, youtube.txt and other
    /// personal files are not. Remove deletes only plugins/gta6-custom-radio.asi.
    /// </summary>
    private async Task RadioCopyAsync(System.Text.Json.JsonElement release, string work, ModTarget t, bool uninstall)
    {
        var plugins = Path.Combine(t.ExeDir, "plugins");
        if (uninstall)
        {
            File.Delete(Path.Combine(plugins, RadioAsi));
            _config.RadioInstalled.Remove(t.Name);
            _configService.Save(_config);
            return;
        }
        if (!File.Exists(Path.Combine(t.ExeDir, "vise_core.dll")))
            throw new InvalidOperationException($"VISE is not installed for {t.Name} (vise_core.dll is missing next to {t.Exe}). Install VISE first (it is in the Portwatch mod browser), then install the radio.");
        var zipUrl = CnfService.NamedAssetUrl(release, "GTA6-Custom-Radio.zip");
        if (zipUrl.Length == 0) throw new InvalidOperationException("the newest release has no GTA6-Custom-Radio.zip.");
        var zip = Path.Combine(work, "GTA6-Custom-Radio.zip");
        await DownloadCheck.EnsureFileAsync(SharedHttp, zipUrl, zip);
        var extracted = Path.Combine(work, "package");
        await Task.Run(() =>
        {
            if (Directory.Exists(extracted)) Directory.Delete(extracted, true);
            System.IO.Compression.ZipFile.ExtractToDirectory(zip, extracted);
            var source = Directory.EnumerateDirectories(extracted, "plugins", SearchOption.AllDirectories).FirstOrDefault()
                ?? throw new InvalidDataException("the zip has no plugins folder.");
            // The old radio (gta6-fm.asi) does not load beside the new one.
            var old = Path.Combine(plugins, "gta6-fm.asi");
            if (File.Exists(old)) File.Delete(old);
            var replaced = new[] { RadioAsi, "custom-index.lsix", "dj-index.lsix" };
            foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
                ModCopyFile(file, Path.Combine(plugins, Path.GetRelativePath(source, file)), overwrite: replaced.Contains(Path.GetFileName(file), StringComparer.OrdinalIgnoreCase));
        });
        _config.RadioInstalled[t.Name] = _radioLatest ?? "";
        _configService.Save(_config);
    }

    /// <summary>Install (asks the runner), Update (<paramref name="update"/>: every runner it is installed for) or remove.</summary>
    private async Task RadioRunAsync(string flag, bool update = false)
    {
        if (_radioBusy) return;
        var targets = flag == "/uninstall" || update ? RadioInstalled() : [];
        if (update && targets.Count == 0) return;
        if (flag == "/uninstall")
        {
            if (targets.Count == 0) return;
            if (await LocBox.Show("Remove Vice Mod + Custom Radio from: " + string.Join(", ", targets.Select(t => t.Name)) + "? Your music and settings are kept.",
                    "Vice Mod + Custom Radio", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        }
        else if (!update)
        {
            var pick = await AskModInstallAsync("Install Vice Mod + Custom Radio", RadioTargets(), ask: "Which runner is it for?");
            if (pick == null) return;
            targets = [pick.Value.Target];
        }
        _radioBusy = true;
        RefreshRadio();
        try
        {
            var release = await GetJsonAsync(RadioApi);
            _radioLatest = JsonText(release, "tag_name");
            var dir = Path.Combine(Paths.Root, "radio", string.Concat(_radioLatest.Where(c => char.IsLetterOrDigit(c) || c is '.' or '-' or '_')));
            Directory.CreateDirectory(dir);
            var canScript = ModCanRunPowerShell();
            string? cmd = null;
            if (canScript)
            {
                var url = CnfService.NamedAssetUrl(release, RadioInstallerName);
                if (url.Length == 0) throw new InvalidOperationException("the newest release has no " + RadioInstallerName + ".");
                cmd = Path.Combine(dir, RadioInstallerName);
                await DownloadCheck.EnsureFileAsync(SharedHttp, url, cmd);
            }
            else Log("[Radio] PowerShell (pwsh) was not found: copying the files next to the runner's exe instead, as the author's guide describes.");
            foreach (var t in targets)
            {
                if (cmd != null)
                {
                    var code = await RunModScriptAsync($"Vice Mod + Custom Radio {_radioLatest}: {(flag == "/install" ? "install" : "remove")} for {t.Name}",
                        RadioScript(cmd, [flag, t.RootDir]));
                    if (code == 0)
                    {
                        // The installer does not tell the launcher its version: noted here, as the copy does (RadioCopyAsync).
                        if (flag == "/install") _config.RadioInstalled[t.Name] = _radioLatest ?? "";
                        else _config.RadioInstalled.Remove(t.Name);
                        _configService.Save(_config);
                        continue;
                    }
                    Log($"[Radio] The installer did not finish (exit {code}). Doing it without the installer.");
                }
                await RadioCopyAsync(release, dir, t, uninstall: flag == "/uninstall");
            }
        }
        catch (Exception ex)
        {
            await LocBox.Show("Vice Mod + Custom Radio: " + ex.Message, "Vice Mod + Custom Radio", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _radioBusy = false;
            RefreshRadio();
        }
    }

    // ---- Truekeys-Only for VODKA ------------------------------------------------------------------------------------

    private bool _trueKeysBusy;
    private string? _trueKeysLatest;
    private ModCardHandles? _trueKeys;

    /// <summary>The game's folder (the Game Folder of Settings): truekeys' installer looks for the game's exe there. Null when it is not set.</summary>
    private string? TrueKeysGameFolder() =>
        !string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder) ? _config.GameFolder : null;

    private static bool TrueKeysInstalledIn(string dir) =>
        File.Exists(Path.Combine(dir, "truekeys.ini")) && File.Exists(Path.Combine(dir, "input_icons_truekeys.gfx"));

    private void BuildTrueKeysCard()
    {
        _trueKeys = BuildModCard("Truekeys-Only for Vodka Runner",
            "Keyboard and mouse controls for VODKA. Install downloads the newest release, checks its SHA-256 and runs truekeys.exe from the zip with --install or --uninstall (in Wine on Linux). It is told the game runs under VODKA (--vodka); switch VODKA's own keyboard mode off in its bindings.ini if both fight over the keys.",
            TrueKeysService.RepoUrl, () => TrueKeysRunAsync(true), () => TrueKeysRunAsync(true), () => TrueKeysRunAsync(false),
            "Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues.");
        _modRefreshers.Add(RefreshTrueKeys);
        RefreshTrueKeys();
    }

    private void RefreshTrueKeys()
    {
        if (_trueKeys == null) return;
        var dir = TrueKeysGameFolder();
        var installed = dir != null && TrueKeysInstalledIn(dir);
        _trueKeys.Install.IsEnabled = !_trueKeysBusy && dir != null;
        _trueKeys.Update!.IsEnabled = !_trueKeysBusy && installed;
        _trueKeys.Delete.IsEnabled = !_trueKeysBusy && installed;
        _trueKeys.Runners.Text = dir == null ? Localizer.T("Set the game first: its folder and game.exe.")
            : installed ? $"Installed: {(string.IsNullOrEmpty(_config.TrueKeysInstalledTag) ? "version unknown" : _config.TrueKeysInstalledTag)}." : Localizer.T("Not installed.");
        _trueKeys.Status.Text = _trueKeysBusy ? Localizer.T("Working...") : _trueKeysLatest == null ? "" : ModLatestText(_config.TrueKeysInstalledTag, _trueKeysLatest);
        _trueKeys.Status.IsVisible = _trueKeys.Status.Text.Length > 0;
    }

    private async Task TrueKeysRunAsync(bool install)
    {
        var dir = TrueKeysGameFolder();
        if (_trueKeysBusy || dir == null) return;
        if (SaveBackupGameRunning)
        {
            await LocBox.Show("Close the game first, then install or remove truekeys.", "truekeys", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!install && await LocBox.Show("Remove truekeys from the game folder?", "truekeys", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _trueKeysBusy = true;
        RefreshTrueKeys();
        try
        {
            string installer;
            string? tag = null;
            if (install || TrueKeysService.FindAnyInstaller() == null)
            {
                var release = await TrueKeysService.FetchLatestAsync();
                tag = release.Tag;
                _trueKeysLatest = tag;
                try { installer = await TrueKeysService.PrepareAsync(release); }
                catch (TrueKeysService.UnverifiedReleaseException)
                {
                    if (await LocBox.Show("This truekeys release has no SHA-256 list, so the download cannot be checked. Install it anyway?", "truekeys",
                            MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
                    installer = await TrueKeysService.PrepareAsync(release, allowUnverified: true);
                }
            }
            else installer = TrueKeysService.FindAnyInstaller()!;
            var args = new List<string> { install ? "--install" : "--uninstall", dir };
            if (install) args.Add("--vodka");
            var code = await RunModScriptAsync($"truekeys {(install ? "install" : "uninstall")}", new ModScript(installer, args.ToArray(), Path.GetDirectoryName(installer) ?? dir));
            if (code == 0)
            {
                _config.TrueKeysInstalledTag = install ? tag ?? "" : "";
                _configService.Save(_config);
            }
        }
        catch (Exception ex)
        {
            await LocBox.Show("truekeys: " + ex.Message, "truekeys", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _trueKeysBusy = false;
            RefreshTrueKeys();
        }
    }
}
