// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The AmericasM page (Multiplayer): AmericasM (git.gtahub.st/Vonsek/AmericasM) is an open-source multiplayer mod with its
/// own setup and launcher. Install downloads the project's AmericasM-Setup.exe from its newest stable GitHub release
/// (never a copy of the launcher's own), checks its signature or the release's SHA256SUMS.txt and opens it: the player picks the
/// game and runner there, and it puts its plugin into the runner. Open AmericasM starts the installed AmericasM.exe
/// (its Quick Play server browser), which updates itself. On Linux both run in the runners' Wine prefix. The page also
/// lists the folders the setup asks for, as it sees them, ready to copy.
/// </summary>
public partial class MainWindow
{
    private const string AmericasMTitle = "AmericasM";
    private bool _americasmBusy;
    private string? _americasmLatest;
    private string? _americasmNote;

    /// <summary>The runners' Wine prefix on Linux; null on Windows (AmericasM is installed for the Windows user).</summary>
    private static string? AmericasMPrefix => Platforms.Current is LinuxPlatform linux ? linux.Prefix : null;

    private static string? AmericasMExe => AmericasMPackage.InstalledExe(AmericasMPrefix);

    internal void UpdateAmericasMPage()
    {
        if (AmericasMView == null) return;
        ShowRepoLink(AmericasMRepoLinkText, AmericasMPackage.Repo, AmericasMPackage.DefaultRepo);
        var exe = AmericasMExe;
        AmericasMStateText.Text = Localizer.T(_americasmBusy ? "Working..." : exe != null ? "Installed" : "Not installed");
        AmericasMStateDot.Fill = ThemeBrush(_americasmBusy || exe != null ? "OnlineBrush" : "MutedBrush");
        AmericasMOpenButton.IsEnabled = !_americasmBusy && exe != null;
        AmericasMInstallButton.IsEnabled = AmericasMCheckButton.IsEnabled = !_americasmBusy;
        AmericasMInstallButton.Content = Localizer.T(exe != null ? "Open setup" : "Install AmericasM");
        AmericasMFolderButton.IsEnabled = exe != null;
        var status = exe == null ? Localizer.T("AmericasM is not installed yet. Install downloads its setup (about 6 MB) and opens it.") : Localizer.T("Installed.");
        if (_americasmLatest != null) status += "  ·  " + string.Format(Localizer.T("Latest release: {0}"), _americasmLatest);
        if (AmericasMPrefix != null)
            status += "\n" + Localizer.T("On Linux it runs in the runners' Wine prefix. AmericasM is made for Windows and has not been tried under Wine or Proton.");
        if (!string.IsNullOrEmpty(_americasmNote)) status += "\n" + _americasmNote;
        AmericasMStatusText.Text = status;
        RefreshAmericasMFolders();
    }

    /// <summary>The installed runners and the game's folder, written as AmericasM's setup sees them.</summary>
    private void RefreshAmericasMFolders()
    {
        AmericasMFolderList.Children.Clear();
        var rows = ModTargets().Where(t => t.HasExe).Select(t => (Localizer.T("Runner") + ": " + t.Name, t.RootDir)).ToList();
        if (!string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder))
            rows.Add((Localizer.T("Game folder"), _config.GameFolder));
        if (rows.Count == 0)
        {
            AmericasMFolderList.Children.Add(new TextBlock
            {
                Text = Localizer.T("No runner is installed yet. Install LarpCity or VODKA on the Larp Based page first."),
                FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = ThemeBrush("TextDimBrush"),
            });
            return;
        }
        foreach (var (label, folder) in rows)
        {
            var path = Win(folder);
            var copy = new Button { Content = Localizer.T("Copy"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Avalonia.Thickness(10, 3), VerticalAlignment = VerticalAlignment.Center };
            copy.Click += async (_, _) =>
            {
                try { if (Clipboard != null) await Clipboard.SetTextAsync(path); }
                catch (Exception) { /* no clipboard: the path is shown */ }
            };
            var text = new StackPanel { Margin = new Avalonia.Thickness(0, 0, 10, 0) };
            text.Children.Add(new TextBlock { Text = label, FontSize = 11.5, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("TextDimBrush") });
            text.Children.Add(new SelectableTextBlock { Text = path, FontSize = 12, Foreground = ThemeBrush("TextBrush"), TextWrapping = TextWrapping.Wrap });
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            Grid.SetColumn(copy, 1);
            row.Children.Add(text);
            row.Children.Add(copy);
            AmericasMFolderList.Children.Add(row);
        }
    }

    private void AmericasMNote(string? text)
    {
        _americasmNote = text;
        UpdateAmericasMPage();
    }

    internal void AmericasMWebsite_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(AmericasMPackage.Website);

    internal void AmericasMServers_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(AmericasMPackage.ServersUrl);

    internal void AmericasMGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(AmericasMPackage.PageUrl);

    internal void AmericasMFolder_Click(object? sender, RoutedEventArgs e)
    {
        // AmericasM's own folder (settings, caches, install_path.txt), else the folder of AmericasM.exe.
        if (AmericasMPackage.DataFolder(AmericasMPrefix) is { } data) OpenFolder(data);
        else if (AmericasMExe is { } exe) OpenFolder(Path.GetDirectoryName(exe)!);
    }

    internal async void AmericasMCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_americasmBusy) return;
        try
        {
            var release = AmericasMPackage.FromLatest(await GetJsonAsync(AmericasMPackage.ReleasesApi));
            _americasmLatest = release?.Tag;
            AmericasMNote(release == null ? Localizer.T("AmericasM's latest release has no setup with a signature or SHA256SUMS.txt.")
                : AmericasMExe != null ? Localizer.T("AmericasM updates itself when you open it.") : null);
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            AmericasMNote(Localizer.T("Could not check for updates:") + " " + ex.Message);
        }
    }

    internal async void AmericasMInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (_americasmBusy) return;
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", AmericasMTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _americasmBusy = true;
        AmericasMNote(Localizer.T("Finding AmericasM's latest release..."));
        string? setup = null;
        try
        {
            var release = AmericasMPackage.FromLatest(await GetJsonAsync(AmericasMPackage.ReleasesApi))
                          ?? throw new InvalidDataException(Localizer.T("AmericasM's latest release has no setup with a signature or SHA256SUMS.txt."));
            _americasmLatest = release.Tag;
            var ask = string.Format(Localizer.T("Download AmericasM {0}'s setup ({1} MB) from {2} and open it?"), release.Tag, Math.Max(1, release.Size / (1024 * 1024)), AmericasMPackage.ReleasesUrl)
                + "\n\n" + Localizer.T("AmericasM is made by its own team. This launcher checks its setup against AmericasM's release signature (or the release's SHA-256) before opening it. In the setup, choose your game and runner.")
                + (AmericasMPrefix != null ? "\n\n" + Localizer.T("It is installed in the runners' Wine prefix, so it finds them there.") : "");
            if (await LocBox.Show(ask, AmericasMTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                AmericasMNote(null);
                return;
            }
            setup = await AmericasMPackage.DownloadAsync(NvidiaHttp, release, CnfLog, note => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                AmericasMNote(Localizer.T("Downloading AmericasM...") + "  " + note)));
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            _americasmBusy = false;
            AmericasMNote(null);
            await LocBox.Show(Localizer.T("AmericasM was not downloaded:") + " " + ex.Message, AmericasMTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            AmericasMNote(Localizer.T("AmericasM's setup is open in its own window. Finish it there."));
            CnfLog("Opening AmericasM's setup: " + setup);
            // Its setup is a wizard (no silent mode): it waits for the player, then installs AmericasM.exe and the plugin.
            var code = await RunModScriptAsync("AmericasM setup", new ModScript(setup, [], Path.GetDirectoryName(setup)!));
            AmericasMNote(null);
            if (AmericasMExe != null)
            {
                AmericasMPackage.DeleteDownloads();
                CnfLog("AmericasM installed: " + AmericasMExe);
            }
            else if (code != 0)
                await LocBox.Show(string.Format(Localizer.T("AmericasM's setup closed with exit code {0}, and AmericasM is not installed."), code),
                    AmericasMTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _americasmBusy = false;
            UpdateAmericasMPage();
        }
    }

    internal void AmericasMOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_americasmBusy || AmericasMExe is not { } exe) return;
        try
        {
            var psi = Platforms.Current.ExeStartInfo(exe, "", Path.GetDirectoryName(exe)!);
            // Its output is not read: AmericasM runs on its own, as long as the player keeps it open.
            using var _ = Process.Start(psi);
            CnfLog("AmericasM started: " + exe);
            AmericasMNote(Localizer.T("AmericasM is starting in its own window. Join a server there."));
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            AmericasMNote(Localizer.T("Could not start AmericasM:") + " " + ex.Message);
        }
    }
}
