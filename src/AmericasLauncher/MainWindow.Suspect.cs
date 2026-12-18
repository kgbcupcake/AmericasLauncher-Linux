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
/// VIctory Suspect, on the Larp Based page (a row under the runners, its panel beside the list): Suspect (victorybogdy.com/en/suspect) is VIctory - Bogdy for NVIDIA cards with its own
/// Windows launcher, which takes the game folder, downloads and installs the engine, takes NVIDIA's Streamline files and
/// starts the game. Install fetches that launcher (never a copy of it) from the project's release with its SHA256SUMS.txt
/// (SuspectPackage); Open launcher starts it. Its launcher does not look for new versions of itself, so Check for
/// updates does. On Linux it runs in the runners' Wine prefix, with Microsoft's WebView2 there (its window is one).
/// </summary>
public partial class MainWindow
{
    private const string SuspectTitle = "VIctory Suspect";
    private bool _suspectBusy;
    private string? _suspectLatest;
    private string? _suspectNote;
    /// <summary>Whether Larp Based shows Suspect's panel in place of the chosen runner; picking a runner clears it.</summary>
    private bool _suspectShown;

    internal void CnfCardSuspect_Click(object? sender, RoutedEventArgs e)
    {
        _suspectShown = true;
        ShowCnfRunner();
        UpdateSuspectPage();
    }

    /// <summary>Shows Suspect's panel or the chosen runner beside Larp Based's list, and marks the open row.</summary>
    private void ShowSuspectOrRunner()
    {
        if (SuspectView == null) return;
        SuspectView.IsVisible = _suspectShown;
        CnfDetailScroll.IsVisible = !_suspectShown;
        CnfCardSuspect.Classes.Set("Open", _suspectShown);
        if (_suspectShown)
            foreach (var card in new[] { CnfCardOriginal, CnfCardCommunity, CnfCardVodka, CnfCardVodkaRdna, CnfCardGimzzy, CnfCardBogdy, CnfCardMiniXs, CnfCardLmb })
                card.Classes.Set("Open", false);
    }

    /// <summary>The runners' Wine prefix on Linux; null on Windows.</summary>
    private static string? SuspectPrefix => Platforms.Current is LinuxPlatform linux ? linux.Prefix : null;

    internal void UpdateSuspectPage()
    {
        if (SuspectView == null) return;
        var installed = File.Exists(SuspectPackage.ExePath);
        var tag = SuspectPackage.InstalledTag;
        var outdated = installed && _suspectLatest != null && !string.Equals(tag, _suspectLatest, StringComparison.OrdinalIgnoreCase);
        SuspectStateText.Text = Localizer.T(_suspectBusy ? "Working..." : outdated ? "Update available" : installed ? "Installed" : "Not installed");
        SuspectStateDot.Fill = ThemeBrush(_suspectBusy || outdated ? "WarningBrush" : installed ? "OnlineBrush" : "MutedBrush");
        SuspectOpenButton.IsEnabled = !_suspectBusy && installed;
        SuspectInstallButton.IsEnabled = SuspectCheckButton.IsEnabled = !_suspectBusy;
        SuspectInstallButton.Content = Localizer.T(outdated ? "Update" : installed ? "Reinstall" : "Install");
        SuspectFolderButton.IsEnabled = SuspectPackage.DataFolder(SuspectPrefix) != null || installed;
        var status = !installed ? Localizer.T("Its launcher is not installed yet. Install downloads it (about 22 MB).")
            : tag != null ? string.Format(Localizer.T("Installed: {0}"), tag) : Localizer.T("Installed.");
        if (_suspectLatest != null) status += "  ·  " + string.Format(Localizer.T("Latest release: {0}"), _suspectLatest);
        if (SuspectPrefix != null)
            status += "\n" + Localizer.T("On Linux it runs in the runners' Wine prefix. VIctory Suspect is made for Windows and NVIDIA cards and has not been tried under Wine or Proton.");
        if (!string.IsNullOrEmpty(_suspectNote)) status += "\n" + _suspectNote;
        SuspectStatusText.Text = status;
        CnfCardSuspectDot.Fill = ThemeBrush(installed ? "OnlineBrush" : "MutedBrush");
        RefreshSuspectFolders();
    }

    /// <summary>The game's folder, as Suspect's launcher sees it, ready to copy into its Settings > Game folder.</summary>
    private void RefreshSuspectFolders()
    {
        SuspectFolderList.Children.Clear();
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            SuspectFolderList.Children.Add(new TextBlock
            {
                Text = Localizer.T("The game folder is not set yet. Set it in Settings first."),
                FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = ThemeBrush("TextDimBrush"),
            });
            return;
        }
        var path = Win(_config.GameFolder);
        var copy = new Button { Content = Localizer.T("Copy"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Avalonia.Thickness(10, 3), VerticalAlignment = VerticalAlignment.Center };
        copy.Click += async (_, _) =>
        {
            try { if (Clipboard != null) await Clipboard.SetTextAsync(path); }
            catch (Exception) { /* no clipboard: the path is shown */ }
        };
        var text = new StackPanel { Margin = new Avalonia.Thickness(0, 0, 10, 0) };
        text.Children.Add(new TextBlock { Text = Localizer.T("Game folder"), FontSize = 11.5, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("TextDimBrush") });
        text.Children.Add(new SelectableTextBlock { Text = path, FontSize = 12, Foreground = ThemeBrush("TextBrush"), TextWrapping = TextWrapping.Wrap });
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        Grid.SetColumn(copy, 1);
        row.Children.Add(text);
        row.Children.Add(copy);
        SuspectFolderList.Children.Add(row);
    }

    private void SuspectNote(string? text)
    {
        _suspectNote = text;
        UpdateSuspectPage();
    }

    internal void SuspectWebsite_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(SuspectPackage.Website);

    internal void SuspectGit_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(SuspectPackage.ReleasesUrl);

    internal void SuspectFolder_Click(object? sender, RoutedEventArgs e) =>
        OpenFolder(SuspectPackage.DataFolder(SuspectPrefix) ?? SuspectPackage.Dir);

    internal async void SuspectCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_suspectBusy) return;
        try
        {
            var release = SuspectPackage.Latest(await GetJsonAsync(SuspectPackage.ReleasesApi));
            _suspectLatest = release?.Tag;
            SuspectNote(release == null ? Localizer.T("VIctory Suspect has no release with its launcher and SHA256SUMS.txt.")
                : string.Equals(release.Tag, SuspectPackage.InstalledTag, StringComparison.OrdinalIgnoreCase) ? Localizer.T("You have the latest version.") : null);
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            SuspectNote(Localizer.T("Could not check for updates:") + " " + ex.Message);
        }
    }

    internal async void SuspectInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (_suspectBusy) return;
        _suspectBusy = true;
        SuspectNote(Localizer.T("Finding VIctory Suspect's latest release..."));
        try
        {
            var release = SuspectPackage.Latest(await GetJsonAsync(SuspectPackage.ReleasesApi))
                          ?? throw new InvalidDataException(Localizer.T("VIctory Suspect has no release with its launcher and SHA256SUMS.txt."));
            _suspectLatest = release.Tag;
            var ask = string.Format(Localizer.T("Download VIctory Suspect's launcher {0} ({1} MB) from {2}?"), release.Tag, release.Size / (1024 * 1024), SuspectPackage.ReleasesUrl)
                + "\n\n" + Localizer.T("VIctory Suspect is made by its own team. Its launcher is not signed; this launcher checks it against the release's SHA-256 before keeping it. It needs your own copy of the game (version 1.0.2.1) and an NVIDIA GTX 16, RTX 20 or newer card.");
            if (await LocBox.Show(ask, SuspectTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                SuspectNote(null);
                return;
            }
            await SuspectPackage.InstallAsync(NvidiaHttp, release, CnfLog, note => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                SuspectNote(Localizer.T("Downloading VIctory Suspect...") + "  " + note)));
            SuspectNote(null);
            if (await LocBox.Show(Localizer.T("VIctory Suspect's launcher is installed. Open it now?"), SuspectTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _suspectBusy = false;
                await SuspectOpenAsync();
            }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            SuspectNote(null);
            var why = ex is IOException && File.Exists(SuspectPackage.ExePath)
                ? Localizer.T("Close VIctory Suspect's launcher first, then try again.") + " (" + ex.Message + ")"
                : ex.Message;
            await LocBox.Show(Localizer.T("VIctory Suspect was not installed:") + " " + why, SuspectTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _suspectBusy = false;
            UpdateSuspectPage();
        }
    }

    internal async void SuspectOpen_Click(object? sender, RoutedEventArgs e) => await SuspectOpenAsync();

    private async Task SuspectOpenAsync()
    {
        if (_suspectBusy || !File.Exists(SuspectPackage.ExePath)) return;
        _suspectBusy = true;
        UpdateSuspectPage();
        try
        {
            var env = await SuspectEnvironmentAsync();
            if (env == null) return;
            var psi = Platforms.Current.ExeStartInfo(SuspectPackage.ExePath, "", SuspectPackage.Dir);
            foreach (var (name, value) in env) psi.Environment[name] = value;
            // Its output is not read: the launcher runs on its own, as long as the player keeps it open.
            using var _ = Process.Start(psi);
            CnfLog("VIctory Suspect's launcher started: " + SuspectPackage.ExePath);
            _suspectNote = Localizer.T("VIctory Suspect's launcher is starting in its own window.");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            _suspectNote = Localizer.T("Could not start VIctory Suspect's launcher:") + " " + ex.Message;
        }
        finally
        {
            _suspectBusy = false;
            UpdateSuspectPage();
        }
    }

    /// <summary>
    /// What Suspect's launcher is started with. On Windows nothing (it asks for WebView2 itself). On Linux: WebView2 in
    /// the prefix (the prefix's own, else Microsoft's Fixed Version runtime, offered once and pointed at through
    /// WEBVIEW2_BROWSER_EXECUTABLE_FOLDER, which WebView2's loader reads), in Windows 7 mode (Wine bug 58921). Null when
    /// the player declined WebView2.
    /// </summary>
    private async Task<Dictionary<string, string?>?> SuspectEnvironmentAsync()
    {
        var env = new Dictionary<string, string?>();
        if (SuspectPrefix is not { } prefix) return env;
        // Chromium-based WebView2 is steadier under Wine without its GPU process and sandbox.
        env["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--disable-gpu --no-sandbox";
        if (!HomesteadPackage.HasWebView2(prefix))
        {
            var runtime = HomesteadPackage.FixedRuntimeFolder(prefix) ?? await WebView2IntoPrefixAsync(prefix, SuspectTitle,
                Localizer.T("VIctory Suspect's launcher needs Microsoft WebView2, which the runners' Wine prefix does not have yet. Add it now? The launcher downloads Microsoft's WebView2 runtime (about 450 MB, once) from microsoft.com and unpacks it into the prefix.")
                + "\n\n" + Localizer.T("WebView2 does not always work under Wine. If its window stays empty, VIctory Suspect's launcher cannot run on this PC yet."),
                text => Avalonia.Threading.Dispatcher.UIThread.Post(() => SuspectNote(text)));
            if (runtime == null) return null;
            env["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"] = Win(runtime);
        }
        await HomesteadWine7Async(SuspectPackage.Dir);
        return env;
    }
}
