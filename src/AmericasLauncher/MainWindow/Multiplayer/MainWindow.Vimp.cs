// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// VI:MP (upstream v3.5.2, PR #1130 by bcortezf), as a launcher card beside SixM and AmericasM on the Launch page. The
/// card opens VI:MP's own launcher (vimp.exe: the server list, Join, Host); its gear opens this setup, where Install puts
/// the client into a runner with <c>vimp install --larp RUNNER.exe</c>, Update runs <c>vimp update</c> and Remove runs
/// <c>vimp remove</c>. Upstream's own "Servers for VI:MP" tab is not needed here: vimp.exe lists the servers itself.
/// On Linux vimp.exe runs in the runners' Wine prefix, and is given the runner's exe as Wine sees it.
/// </summary>
public partial class MainWindow
{
    private const string VimpTitle = "VI:MP";
    private bool _vimpBusy;
    private string? _vimpNote;
    private string? _vimpLatest;

    private static string VimpFolder => VimpPackage.Folder(Platforms.Current.RunnerLocalAppData);
    private static string? VimpExe => VimpPackage.InstalledExe(Platforms.Current.RunnerLocalAppData);

    /// <summary>The runners VI:MP can go into: those with their game exe (Project-Kovak's kovak.exe is not one VI:MP knows).</summary>
    private List<ModTarget> VimpRunners() => ModTargets().Where(t => t.HasExe && t.Name != "Project-Kovak").ToList();

    private List<ModTarget> VimpInstalledRunners() => VimpRunners().Where(t => VimpPackage.InstalledFor(t.ModsDir, t.ExeDir)).ToList();

    internal void UpdateVimpPage()
    {
        if (VimpView == null) return;
        ShowRepoLink(VimpRepoLinkText, VimpPackage.Repo, VimpPackage.DefaultRepo);
        var exe = VimpExe;
        var installed = VimpInstalledRunners();
        VimpStateText.Text = Localizer.T(_vimpBusy ? "Working..." : installed.Count > 0 ? "Installed" : exe != null ? "Downloaded" : "Not installed");
        VimpStateDot.Fill = ThemeBrush(_vimpBusy || installed.Count > 0 ? "OnlineBrush" : "MutedBrush");
        VimpRunnersText.Text = installed.Count == 0
            ? Localizer.T("Not installed for any runner.")
            : Localizer.T("Installed for:") + " " + string.Join(", ", installed.Select(t => t.Name));
        VimpOpenButton.IsEnabled = !_vimpBusy && exe != null;
        VimpInstallButton.IsEnabled = VimpCheckButton.IsEnabled = !_vimpBusy;
        VimpUpdateButton.IsEnabled = !_vimpBusy && exe != null;
        VimpDeleteButton.IsEnabled = !_vimpBusy && installed.Count > 0 && exe != null;
        VimpFolderButton.IsEnabled = exe != null;
        var status = _vimpLatest != null ? string.Format(Localizer.T("Latest release: {0}"), _vimpLatest) : "";
        if (!string.IsNullOrEmpty(_vimpNote)) status += (status.Length > 0 ? "\n" : "") + _vimpNote;
        VimpStatusText.Text = status;
        VimpStatusText.IsVisible = status.Length > 0;
    }

    private void VimpSay(string? text)
    {
        _vimpNote = text;
        UpdateVimpPage();
    }

    internal void VimpWebsite_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(VimpPackage.Website);
    internal void VimpHost_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(VimpPackage.HostingGuide);
    internal void VimpGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(VimpPackage.PageUrl);

    internal void VimpFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (Directory.Exists(VimpFolder)) OpenFolder(VimpFolder);
    }

    /// <summary>The Launch card: VI:MP's launcher when it is installed for a runner, else its setup.</summary>
    internal async Task OpenVimpCardAsync(bool setup = false)
    {
        UpdateVimpPage();
        if (!setup && VimpExe != null && VimpInstalledRunners().Count > 0)
        {
            VimpOpen_Click(null, new RoutedEventArgs());
            return;
        }
        if (_externalLauncherSetup is { } existing)
        {
            existing.Activate();
            return;
        }
        var window = Dialogs.NewWindow(VimpTitle, 760, 600);
        window.Content = new Border { Padding = new Thickness(16), Child = VimpView };
        _externalLauncherSetup = window;
        try { await window.ShowDialog(this); }
        finally
        {
            if (window.Content is Border border) border.Child = null;
            window.Content = null;
            _externalLauncherSetup = null;
        }
    }

    /// <summary>Starts vimp.exe's own launcher (server list, Join, Host) in the runners' prefix, as AmericasM's is started.</summary>
    internal void VimpOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_vimpBusy || VimpExe is not { } exe) return;
        try
        {
            var psi = Platforms.Current.ExeStartInfo(exe, "", Path.GetDirectoryName(exe)!);
            using var _ = Process.Start(psi);
            CnfLog("VI:MP started: " + exe);
            VimpSay(Localizer.T("VI:MP is starting in its own window. Pick a server there and press Join."));
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            VimpSay(Localizer.T("Could not start VI:MP:") + " " + ex.Message);
        }
    }

    internal async void VimpCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_vimpBusy) return;
        _vimpBusy = true;
        VimpSay(Localizer.T("Checking for updates..."));
        try
        {
            if (VimpExe is { } exe)
            {
                // vimp.exe's own check knows the version it is and the channel (Stable or Beta) the player follows.
                var (_, output) = await RunVimpAsync(exe, TimeSpan.FromSeconds(90), "update", "--check");
                _vimpNote = VimpPackage.LastLines(output, 2) is { Length: > 0 } said ? said : Localizer.T("Could not read the latest version.");
            }
            else
            {
                _vimpLatest = VimpPackage.FromRelease(await GetJsonAsync(VimpPackage.LatestApi))?.Tag;
                _vimpNote = _vimpLatest == null ? Localizer.T("Could not read the latest version.") : null;
            }
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException
                                      or System.Text.Json.JsonException or IOException or System.ComponentModel.Win32Exception)
        {
            _vimpNote = Localizer.T("Could not check for updates:") + " " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            UpdateVimpPage();
        }
    }

    internal async void VimpUpdate_Click(object? sender, RoutedEventArgs e)
    {
        if (_vimpBusy || VimpExe is not { } exe) return;
        _vimpBusy = true;
        VimpSay(Localizer.T("Updating VI:MP..."));
        try
        {
            var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(10), "update");
            CnfLog("vimp update: " + output);
            _vimpNote = code == 0 ? VimpPackage.LastLines(output, 2) : Localizer.T("Update failed:") + " " + VimpPackage.LastLines(output, 2);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            _vimpNote = Localizer.T("Update failed:") + " " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            UpdateVimpPage();
        }
    }

    internal async void VimpInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (_vimpBusy) return;
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", VimpTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (await VimpAskRunnerAsync("Install VI:MP for:", "Install", VimpRunners(), "No runner with its game exe was found. Install a runner first.") is not { } target)
            return;
        _vimpBusy = true;
        try
        {
            if (VimpExe is { } exe)
            {
                // Already here: brought up to date by its own updater, then the client goes into this runner.
                VimpSay(Localizer.T("Updating VI:MP..."));
                var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(10), "update");
                if (code != 0) CnfLog("VI:MP update skipped: " + VimpPackage.LastLines(output, 2));
            }
            else if (!await DownloadVimpAsync()) return;
            await InstallVimpClientAsync(target);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException
                                      or System.ComponentModel.Win32Exception)
        {
            _vimpNote = Localizer.T("Install failed:") + " " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            UpdateVimpPage();
        }
    }

    /// <summary>The latest release's windows-x64 zip, checked against the SHA-256 list of its release, unpacked into VimpFolder.</summary>
    private async Task<bool> DownloadVimpAsync()
    {
        VimpSay(Localizer.T("Finding VI:MP's latest release..."));
        var release = VimpPackage.FromRelease(await GetJsonAsync(VimpPackage.LatestApi))
                      ?? throw new InvalidDataException(Localizer.T("VI:MP's latest release has no windows-x64 zip."));
        _vimpLatest = release.Tag;
        var ask = string.Format(Localizer.T("Download VI:MP {0} ({1} MB) from {2}?"), release.Tag, Math.Max(1, release.Size / (1024 * 1024)), VimpPackage.PageUrl)
                  + "\n\n" + Localizer.T("VI:MP is made by its own team. This launcher checks the download against the SHA-256 its release lists before it is unpacked.");
        if (await LocBox.Show(ask, VimpTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            VimpSay(null);
            return false;
        }
        var temp = Path.Combine(Path.GetTempPath(), "vimp-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            await ReleaseDownload.DownloadAsync(NvidiaHttp, release.Url, temp, (read, total) => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                VimpSay(total is > 0 ? $"{Localizer.T("Downloading VI:MP...")} {read * 100 / total.Value}%" : $"{Localizer.T("Downloading VI:MP...")} {read / (1024 * 1024)} MB")));
            VimpSay(Localizer.T("Checking the download..."));
            await DownloadCheck.EnsureFileAsync(NvidiaHttp, release.Url, temp);
            VimpSay(Localizer.T("Unpacking..."));
            var folder = VimpFolder;
            Directory.CreateDirectory(Path.GetDirectoryName(folder)!);
            await Task.Run(() => ReleaseDownload.UnpackInto(temp, folder, f => File.Exists(Path.Combine(f, VimpPackage.Exe)),
                $"{release.Tag} has no vimp.exe.", keepFromOld: _ => true));
            CnfLog($"VI:MP {release.Tag} unpacked into {folder}");
            return true;
        }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); } catch (IOException) { }
        }
    }

    /// <summary><c>vimp install --larp RUNNER.exe</c>: the client goes into the runner's mods folder and stays there.</summary>
    private async Task InstallVimpClientAsync(ModTarget target)
    {
        if (VimpExe is not { } exe) { VimpSay(Localizer.T("vimp.exe is missing.")); return; }
        VimpSay(string.Format(Localizer.T("Installing the client for {0}..."), target.Name));
        var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(3), "install", "--larp", Win(Path.Combine(target.ExeDir, target.Exe)));
        CnfLog("vimp install: " + output);
        _vimpNote = code == 0
            ? string.Format(Localizer.T("Installed for {0}. Open VI:MP from its Launch card to join a server, or start the game and press F2."), target.Name)
            : Localizer.T("Install failed:") + " " + VimpPackage.LastLines(output, 2);
    }

    internal async void VimpDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (_vimpBusy || VimpExe is not { } exe) return;
        if (await VimpAskRunnerAsync("Remove VI:MP from:", "Remove", VimpInstalledRunners(), "VI:MP is not installed for any runner.") is not { } target)
            return;
        _vimpBusy = true;
        try
        {
            // vimp remove also puts back the files of other mods that vimp play set aside.
            VimpSay(string.Format(Localizer.T("Removing VI:MP from {0}..."), target.Name));
            var (code, output) = await RunVimpAsync(exe, TimeSpan.FromMinutes(2), "remove", "--larp", Win(Path.Combine(target.ExeDir, target.Exe)));
            CnfLog("vimp remove: " + output);
            if (code != 0)
            {
                _vimpNote = Localizer.T("Remove failed:") + " " + VimpPackage.LastLines(output, 2);
                return;
            }
            _vimpNote = string.Format(Localizer.T("Removed from {0}."), target.Name);
            // The last runner gone: the launcher's own copy can go too.
            if (VimpInstalledRunners().Count == 0
                && await LocBox.Show(string.Format(Localizer.T("Also delete VI:MP's program files ({0})?"), Win(VimpFolder)), VimpTitle,
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Directory.Delete(VimpFolder, recursive: true);
                _vimpNote = Localizer.T("VI:MP was deleted.");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            _vimpNote = Localizer.T("Remove failed:") + " " + ex.Message;
        }
        finally
        {
            _vimpBusy = false;
            UpdateVimpPage();
        }
    }

    /// <summary>One runner, picked with radio buttons; null when cancelled or when there is none.</summary>
    private async Task<ModTarget?> VimpAskRunnerAsync(string question, string action, List<ModTarget> runners, string none)
    {
        if (runners.Count == 0)
        {
            await LocBox.Show(none, VimpTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var buttons = runners.Select((t, i) => (Target: t, Box: new RadioButton
        {
            Content = t.Name, GroupName = "vimp-runner", IsChecked = i == 0, Margin = new Thickness(0, 0, 0, 8), FontSize = 13
        })).ToList();
        var ok = Dialogs.NewButton(action, primary: true);
        ok.IsDefault = true;
        ok.Margin = new Thickness(0, 0, 8, 0);
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow(VimpTitle, 460, Math.Min(560, 190 + 34 * runners.Count));
        var picked = false;
        ok.Click += (_, _) => { picked = true; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        var body = new List<Control> { new TextBlock { Text = Localizer.T(question), FontSize = 14, Margin = new Thickness(0, 0, 0, 12) } };
        body.AddRange(buttons.Select(b => (Control)b.Box));
        win.Content = Dialogs.Layout(body, ok, cancel);
        await Dialogs.ShowAsync(win, this);
        return picked ? buttons.FirstOrDefault(b => b.Box.IsChecked == true).Target : null;
    }

    /// <summary>
    /// Runs vimp.exe (through Wine on Linux) with its window hidden and returns its exit code and what it printed. It
    /// stops waiting after <paramref name="limit"/>; the code is then 0 and the output what it printed so far.
    /// </summary>
    private static async Task<(int Code, string Output)> RunVimpAsync(string exe, TimeSpan limit, params string[] args)
    {
        var psi = Platforms.Current.ExeStartInfo(exe, "", Path.GetDirectoryName(exe)!);
        foreach (var a in args) psi.ArgumentList.Add(a);
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        psi.RedirectStandardOutput = true;
        psi.RedirectStandardError = true;
        psi.StandardOutputEncoding = Encoding.UTF8;
        psi.StandardErrorEncoding = Encoding.UTF8;
        var output = new StringBuilder();
        void Add(object _, DataReceivedEventArgs line)
        {
            if (line.Data == null) return;
            lock (output) output.AppendLine(line.Data);
        }
        using var p = new Process { StartInfo = psi };
        p.OutputDataReceived += Add;
        p.ErrorDataReceived += Add;
        p.Start();
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        var exited = p.WaitForExitAsync();
        var finished = await Task.WhenAny(exited, Task.Delay(limit)) == exited;
        if (finished) await Task.Delay(150);   // the last lines arrive just after the exit
        lock (output) return (finished ? p.ExitCode : 0, output.ToString().Trim());
    }
}
