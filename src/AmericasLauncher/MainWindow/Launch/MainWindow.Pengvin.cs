// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// PengVIn on Launchers: its community card installs it and its launcher tile opens it.
/// PengVIn is a native Linux program shared over Radicle. The card sets Radicle up when a player has none (its
/// official installer, then an identity from a name and passphrase), then runs PengVIn's own signed installer,
/// bundled as pengvin-install.sh. PengVIn then updates itself from its own launcher, which Play opens.
/// </summary>
public partial class MainWindow
{
    /// <summary>What PengVIn's card shows while it is being installed, or null when nothing runs.</summary>
    private string? _pengvinStage;

    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    /// <summary>
    /// PengVIn's card on Launchers: there on every Linux PC that can run it. Install (its signed installer) until it is
    /// installed, what the install is doing while it runs, then Open launcher.
    /// </summary>
    internal void UpdatePengvinTile()
    {
        if (PengvinLauncherTile is { } tile && LaunchView is { } page)
        {
            tile.IsVisible = PengvinService.Available;
            var installed = PengvinService.InstalledExe() != null;
            page.PengvinLauncherButtonText.Text = _pengvinStage ?? (installed ? "Open launcher" : "Install");
            page.PengvinLauncherButton.IsEnabled = _pengvinStage == null;
            Avalonia.Automation.AutomationProperties.SetName(page.PengvinLauncherButton, installed ? "Open PengVIn launcher" : "Install PengVIn");
            tile.ContextMenu = installed
                ? CardMenu(("Open launcher", OpenPengvinLauncher), null, ("Uninstall runner", () => _ = UninstallPengvinAsync()))
                : CardMenu(("Install", () => _ = InstallPengvinAsync()));
        }
        UpdateLaunchersEmptyText();   // MainWindow.CustomLaunchers.cs
    }

    /// <summary>The card's button: Open launcher once PengVIn is installed, else Install.</summary>
    internal void PengvinTile_Click()
    {
        if (PengvinService.InstalledExe() != null) OpenPengvinLauncher();
        else _ = InstallPengvinAsync();
    }

    internal void OpenPengvinLauncher()
    {
        if (PengvinService.InstalledExe() is not { } exe)
        {
            UpdatePengvinTile();
            return;
        }
        try
        {
            var psi = new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe)!, UseShellExecute = false };
            psi.ArgumentList.Add("gui");
            using var _ = Process.Start(psi);
            CnfLog("PengVIn started: " + exe + " gui");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            CnfLog("Could not start PengVIn: " + ex.Message);
        }
    }

    /// <summary>
    /// Uninstall runner for PengVIn, which has no uninstall of its own: its builds, sources, menu entries and cache go
    /// (PengvinService.UninstallTargets). Saves, mods and settings stay unless the player asks for them to go too.
    /// </summary>
    internal async Task UninstallPengvinAsync()
    {
        if (_pengvinStage != null || !PengvinService.Available) return;
        if (System.Diagnostics.Process.GetProcessesByName("pengvin").Length > 0)
        {
            await PengvinTell("PengVIn is running. Close it (and its game) first, then uninstall it.");
            return;
        }
        var data = PengvinService.DataDir(Environment.GetEnvironmentVariable, Home);
        if (await PengvinAsk(
                $"Uninstall PengVIn? Its builds, sources and versions are deleted from {data}, with its cache and its entries " +
                "in your application menu.\n\nRadicle stays installed.") != MessageBoxResult.Yes)
            return;
        var keep = await LocBox.Show("Keep PengVIn's saves, mods and settings, in case you install it again?\n\n" +
                                     "Yes keeps them. No deletes them too.",
            "PengVIn", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        SetPengvinStage("Uninstalling…");
        List<string> failed;
        try
        {
            failed = await Task.Run(() =>
                PengvinService.Uninstall(PengvinService.UninstallTargets(Environment.GetEnvironmentVariable, Home, keep), Home));
        }
        finally { SetPengvinStage(null); }
        RenderPortwatchRunnerCards();
        UpdatePengvinTile();
        _ = RefreshStorageAsync();
        if (failed.Count > 0)
        {
            CnfLog("PengVIn could not be uninstalled completely:\n" + string.Join("\n", failed));
            await PengvinTell("Some of PengVIn could not be removed:\n\n" + string.Join("\n", failed.Take(6)), MessageBoxImage.Warning);
            return;
        }
        CnfLog(keep ? $"PengVIn uninstalled. Its saves and mods are still in {data}, its settings in ~/.config/PengVIn."
                    : "PengVIn uninstalled, with its saves, mods and settings.");
        await PengvinTell(keep ? "PengVIn is uninstalled. Its saves, mods and settings are kept." : "PengVIn is uninstalled.");
    }

    private void SetPengvinStage(string? stage)
    {
        void Apply()
        {
            if (_pengvinStage == stage) return;
            _pengvinStage = stage;
            RenderPortwatchRunnerCards();
            UpdatePengvinTile();
        }
        if (Dispatcher.UIThread.CheckAccess()) Apply();
        else Dispatcher.UIThread.Post(Apply);
    }

    private static Task<MessageBoxResult> PengvinAsk(string text) =>
        LocBox.Show(text, "PengVIn", MessageBoxButton.YesNo, MessageBoxImage.Question);

    private static Task<MessageBoxResult> PengvinTell(string text, MessageBoxImage icon = MessageBoxImage.Information) =>
        LocBox.Show(text, "PengVIn", MessageBoxButton.OK, icon);

    internal async Task InstallPengvinAsync()
    {
        if (_pengvinStage != null || !PengvinService.Available) return;
        var dataDir = PengvinService.DataDir(Environment.GetEnvironmentVariable, Home);
        if (await PengvinAsk(
                "PengVIn runs the game natively on Linux, without Proton. It is built from source on this PC, which " +
                "takes a while the first time, and it updates itself from its own launcher afterwards.\n\n" +
                "It is shared over Radicle and signed by its maintainer. If Radicle is not set up yet, the launcher " +
                "sets it up first.\n\nNVIDIA support is experimental.\n\nInstall PengVIn?") != MessageBoxResult.Yes)
            return;

        try
        {
            if (await EnsureRadicleAsync() is not { } rad) return;
            if (!PengvinService.HasIdentity() && !await CreateRadicleIdentityAsync(rad)) return;

            if (PengvinService.FreeBytes(dataDir) is { } free && free < PengvinService.RecommendedFreeBytes
                && await PengvinAsk(
                    $"Only {free / (1L << 30)} GB is free on the drive that holds {dataDir}. The first build of PengVIn " +
                    $"needs about {PengvinService.RecommendedFreeBytes >> 30} GB, and an install that runs out of room fails " +
                    "partway.\n\nInstall anyway?") != MessageBoxResult.Yes)
                return;

            await RunPengvinInstallerAsync();
        }
        finally
        {
            SetPengvinStage(null);
        }
    }

    /// <summary>The rad program, after offering Radicle's official installer when there is none.</summary>
    private async Task<string?> EnsureRadicleAsync()
    {
        if (PengvinService.FindRadicle() is { } found) return found;
        if (await PengvinAsk(
                "PengVIn is shared over Radicle, a peer-to-peer code network, and Radicle is not installed.\n\n" +
                "Install Radicle now? The launcher runs Radicle's official installer:\n" +
                PengvinService.RadicleInstallCommand + "\n\nIt installs into ~/.radicle and needs no administrator password.")
            != MessageBoxResult.Yes)
            return null;
        SetPengvinStage("Getting Radicle…");
        CnfLog("> " + PengvinService.RadicleInstallCommand);
        var code = await ProcessRunner.RunAsync("/bin/sh", $"-c \"{PengvinService.RadicleInstallCommand}\"", Home, CnfLog);
        if (code == 0 && PengvinService.FindRadicle() is { } rad) return rad;
        await PengvinTell("Radicle could not be installed. The launcher log has the installer's output. " +
                          "You can also install it by hand from https://radicle.dev.", MessageBoxImage.Error);
        return null;
    }

    /// <summary>`rad auth` from a name and passphrase the player chooses, then the node it uses to share.</summary>
    private async Task<bool> CreateRadicleIdentityAsync(string rad)
    {
        if (await AskRadicleIdentityAsync() is not var (alias, passphrase)) return false;
        SetPengvinStage("Setting up Radicle…");
        // The passphrase goes in the environment, as Radicle documents, never on a command line other programs can read.
        var env = new Dictionary<string, string?> { ["RAD_PASSPHRASE"] = passphrase };
        var code = await ProcessRunner.RunAsync(rad, $"auth --alias \"{alias}\"", Home, CnfLog, environment: env);
        if (code != 0 || !PengvinService.HasIdentity())
        {
            await PengvinTell("Radicle could not create your identity. The launcher log has its output.", MessageBoxImage.Error);
            return false;
        }
        // The node is optional here: PengVIn's installer downloads its signed release over HTTPS without it.
        await ProcessRunner.RunAsync(rad, "node start", Home, CnfLog, environment: env);
        return true;
    }

    private async Task<(string Alias, string Passphrase)?> AskRadicleIdentityAsync()
    {
        TextBox Field(string watermark, bool secret) => new()
        {
            Watermark = watermark, MaxLength = 128, Height = 38, Margin = new Thickness(0, 8, 0, 0),
            PasswordChar = secret ? '•' : default
        };
        var alias = Field("Name (shown to people you share code with)", false);
        alias.MaxLength = 32;
        var pass = Field("Passphrase", true);
        var again = Field("Passphrase again", true);
        var error = new TextBlock { FontSize = 12, Foreground = Dialogs.Hex("#F87171"), TextWrapping = TextWrapping.Wrap, IsVisible = false, Margin = new Thickness(0, 8, 0, 0) };
        var body = new List<Control>
        {
            new TextBlock { Text = "Set up Radicle", FontSize = 20, FontWeight = FontWeight.Bold },
            new TextBlock
            {
                Text = "Radicle needs an identity to fetch PengVIn. It is not an online account: there is no email or " +
                       "sign-up, and the key stays on this PC in ~/.radicle/keys.\n\nThe passphrase protects that key. " +
                       "Keep it somewhere safe: it cannot be reset.",
                FontSize = 12.5, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 4)
            },
            alias, pass, again, error
        };
        var create = Dialogs.NewButton("Create identity", true);
        var cancel = Dialogs.NewButton("Cancel", false);
        cancel.Margin = new Thickness(0, 0, 8, 0);
        var dialog = Dialogs.NewWindow("Set up Radicle", 520, 0);
        dialog.SizeToContent = SizeToContent.Height;
        dialog.Content = Dialogs.Layout(body, cancel, create);

        (string, string)? result = null;
        void Create()
        {
            var name = (alias.Text ?? "").Trim();
            string? problem = !PengvinService.ValidAlias(name) ? "Choose a name of 1 to 32 characters, without spaces or quote marks."
                : string.IsNullOrEmpty(pass.Text) ? "Choose a passphrase."
                : pass.Text != again.Text ? "The two passphrases are different."
                : null;
            if (problem != null)
            {
                error.Text = problem;
                error.IsVisible = true;
                return;
            }
            result = (name, pass.Text!);
            dialog.Close();
        }
        create.Click += (_, _) => Create();
        cancel.Click += (_, _) => dialog.Close();
        again.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Create(); } };
        dialog.Opened += (_, _) => alias.Focus();
        await Dialogs.ShowAsync(dialog, this);
        return result;
    }

    private async Task RunPengvinInstallerAsync()
    {
        var installer = Path.Combine(AppContext.BaseDirectory, "pengvin-install.sh");
        if (!PengvinService.InstallerMatches(installer))
        {
            await PengvinTell("PengVIn's installer is missing from this launcher, or it was changed. Reinstall the launcher.",
                MessageBoxImage.Error);
            return;
        }

        SetPengvinStage("Fetching…");
        var lines = new List<string>();
        void Line(string line)
        {
            if (PengvinService.ProgressStage(line) is { } stage)
            {
                SetPengvinStage(PengvinService.StageText(stage));
                return;
            }
            lock (lines)
            {
                lines.Add(line);
                if (lines.Count > 200) lines.RemoveAt(0);
            }
            CnfLog(line);
        }
        CnfLog("> bash " + installer + " --update --progress --installer");
        var code = await ProcessRunner.RunAsync("/bin/bash", $"\"{installer}\" --update --progress --installer", Home, Line);

        if (code == 0 && PengvinService.InstalledExe() != null)
        {
            SetPengvinStage(null);
            await PengvinTell("PengVIn is installed. Press Play on its card, or open it from Launchers, to start its launcher.");
            return;
        }
        string? reason;
        lock (lines) reason = PengvinService.FailureReason(lines);
        await PengvinTell("PengVIn was not installed" + (reason == null ? "." : ":\n\n" + reason) +
                          "\n\nThe launcher log has the installer's full output.", MessageBoxImage.Error);
    }
}
