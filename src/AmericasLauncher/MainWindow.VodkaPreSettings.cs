// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based > VODKA / Vodka-RDNA > Pre-Settings (upstream v3.4.4's Use Pre-Settings): one pop-up sets the runner up for an
/// AMD or an NVIDIA card. It downloads the runtime files that are missing (and VODKA's replacement shaders), turns VODKA's
/// options on with Skip intro, and writes the game's graphics settings. The game creates settings.ini on its first run, so when
/// it is not there yet the values are written as soon as it appears. Upstream's NVIDIA driver profile step (vodka.exe nvprofile)
/// is a Windows tool and is left out here.
/// </summary>
public partial class MainWindow
{
    private CancellationTokenSource? _preSettingsWait;

    /// <summary>The game's title id: its data folder (data\7952987A) holds settings.ini and the saves.</summary>
    private const string VodkaTitleId = "7952987A";

    private static readonly string[] PreSettingsAmdRuntimes = ["D3D12", "FSR", "XeSS"];
    private static readonly string[] PreSettingsNvidiaRuntimes =
        ["D3D12", "DLSS", "DLSSRR", "DLSSINT8", "Streamline", "MFG", "FSR", "XeSS", "DLSSLATEWARP"];

    // Ultrawide and VSync are the player's own (as upstream); the rest of VODKA's options are turned on, Fix road
    // loading included for AMD and NVIDIA alike (upstream v3.4.8).
    private static readonly string[] PreSettingsLeftAlone = ["LARP_ULTRAWIDE", "LARP_VSYNC"];

    internal async void CnfPreSettings_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!CnfIsVodka || !CnfInstalled || _cnfBusy || _cnfRunning) return;
        var runner = CnfActive;
        var name = CnfRunnerName;
        var win = NewDialog("Pre-Settings - " + name, 520, 0);
        var status = Txt("Choose your graphics card. The runtime files, VODKA's options and the game settings are set for it.", 13, "#E2E8F0");
        var amd = new Button { Content = Localizer.T("Pre-Settings for AMD"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(14, 6), Margin = new Thickness(0, 0, 10, 0) };
        var nvidia = new Button { Content = Localizer.T("Pre-Settings for NVIDIA"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(14, 6) };
        var close = new Button { Content = "Close", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), IsCancel = true };
        // Vodka-RDNA is VODKA for AMD cards: NVIDIA's files have nothing to do there.
        nvidia.IsVisible = runner != CnfRunner.VodkaRdna;

        var busy = false;
        void SetBusy(bool on)
        {
            busy = on;
            amd.IsEnabled = nvidia.IsEnabled = close.IsEnabled = !on;
        }
        close.Click += (_, _) => win.Close();
        win.Closing += (_, args) => { if (busy) args.Cancel = true; };
        amd.Click += async (_, _) => await ApplyPreSettingsAsync(runner, nvidiaCard: false, status, SetBusy);
        nvidia.Click += async (_, _) => await ApplyPreSettingsAsync(runner, nvidiaCard: true, status, SetBusy);

        win.Content = DialogLayout(new List<Control>
        {
            status,
            new WrapPanel { Margin = new Thickness(0, 16, 0, 0), Children = { amd, nvidia } },
        }, close);
        await Dialogs.ShowAsync(win, this);
    }

    private async Task ApplyPreSettingsAsync(CnfRunner runner, bool nvidiaCard, TextBlock status, Action<bool> setBusy)
    {
        if (CnfActive != runner) return;
        var folder = CnfFolderPath;
        var name = CnfRunnerName;
        setBusy(true);
        _cnfBusy = true;
        UpdateCnfState();
        void Status(string text) => Dispatcher.UIThread.Post(() => status.Text = Localizer.T(text));
        try
        {
            // 1. Runtime files: only the ones that are not there yet. The list and the hashes are the runner's own script's.
            var script = Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "get-runtimes.ps1", SearchOption.AllDirectories).FirstOrDefault() : null;
            if (script == null)
            {
                Status("The runtime list (scripts/get-runtimes.ps1) is not in the runner's folder. Install it again from the Install menu, then try again. Nothing was changed.");
                return;
            }
            var wanted = nvidiaCard ? PreSettingsNvidiaRuntimes : PreSettingsAmdRuntimes;
            var components = RuntimeManifest.Parse(await File.ReadAllTextAsync(script))
                .Where(c => wanted.Contains(c.Key, StringComparer.OrdinalIgnoreCase)).ToList();
            var missing = await Task.Run(() => components.Where(c => RuntimeInstaller.Missing(c, folder).Count > 0).ToList());
            var shaders = await Task.Run(() => VodkaShaders.Present(folder));
            if (!shaders)
            {
                Status("Setting up Pre-Settings. Downloading VODKA's replacement shaders...");
                await VodkaShaders.SyncAsync(NvidiaHttp, folder, CnfLog);
            }
            foreach (var c in missing)
            {
                Status($"Setting up Pre-Settings. Downloading {c.Label}...");
                await RuntimeInstaller.InstallAsync(c, folder, RuntimeInstaller.HttpDownload(NvidiaHttp), CnfLog);
            }

            // 2. VODKA's options on, and Skip intro.
            Status("Setting up Pre-Settings. Setting VODKA's options...");
            ApplyPreSettingsOptions(runner);

            // 3. The game's graphics settings: now if settings.ini is there, else as soon as the game makes it.
            var values = PreSettingsGameValues(nvidiaCard);
            var existing = Directory.Exists(Path.Combine(folder, "data"))
                ? Directory.EnumerateFiles(Path.Combine(folder, "data"), "settings.ini", SearchOption.AllDirectories).FirstOrDefault()
                : null;
            if (existing != null)
            {
                WritePreSettingsValues(existing, values);
                CnfLog($"{name}: Pre-Settings for {(nvidiaCard ? "NVIDIA" : "AMD")} are set. The game settings are written to {Win(existing)}.");
                Status("Setup complete. You can start the game now.");
            }
            else
            {
                StartPreSettingsWait(Path.Combine(folder, "data", VodkaTitleId, "settings.ini"), values, name);
                CnfLog($"{name}: Pre-Settings for {(nvidiaCard ? "NVIDIA" : "AMD")} are set. The game settings are written when the game makes its settings.ini.");
                Status("Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file.");
            }
            LoadCnfSettings();
            ShowVodkaOptions();
        }
        catch (Exception ex)
        {
            CnfLog("Pre-Settings: " + ex.Message);
            Status("Pre-Settings did not finish: " + ex.Message);
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
            setBusy(false);
        }
    }

    /// <summary>VODKA's options on (rain fix on VODKA only; the weather fix stays off while VarIable Weather Everywhere is there), plus Skip intro.</summary>
    private void ApplyPreSettingsOptions(CnfRunner runner)
    {
        var key = runner == CnfRunner.VodkaRdna ? "vodka-rdna" : "vodka";
        if (!_config.VodkaOptions.TryGetValue(key, out var choices)) _config.VodkaOptions[key] = choices = new Dictionary<string, bool>();
        foreach (var option in CnfService.VodkaOptions)
        {
            if (PreSettingsLeftAlone.Contains(option.Key)) continue;
            if (option.Key == CnfService.VodkaRainFixKey && runner == CnfRunner.VodkaRdna) continue;
            if (option.Key == WeatherFixKey && VarIableLocksWeatherFix()) continue;
            choices[option.Key] = true;
        }
        choices[CnfService.VodkaSkipIntroKey] = true;
        _configService.Save(_config);
    }

    internal static Dictionary<string, string> PreSettingsGameValues(bool nvidiaCard)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["display_mode"] = "borderless",
            ["upscaler"] = nvidiaCard ? "dlss" : "fsr",
            ["upscaler_mode"] = "quality",
            ["frame_generation"] = "2x",
            ["frame_generator"] = nvidiaCard ? "dlss" : "fsr",
            ["frame_rate"] = "60",
            ["crowd_density"] = "75%",
            ["traffic_density"] = "75%",
            ["motion_blur"] = "off",
            ["depth_of_field"] = "off",
            ["vignette"] = "off",
        };
        if (nvidiaCard) values["reflex"] = "on";
        return values;
    }

    private static void WritePreSettingsValues(string path, Dictionary<string, string> values)
    {
        var text = File.ReadAllText(path);
        foreach (var (key, value) in values) text = CnfService.SetIniValue(text, CnfPictureSection, key, value);
        var temp = path + ".new";
        File.WriteAllText(temp, text);
        File.Move(temp, path, overwrite: true);
    }

    private void StartPreSettingsWait(string path, Dictionary<string, string> values, string name)
    {
        _preSettingsWait?.Cancel();
        var cts = new CancellationTokenSource();
        _preSettingsWait = cts;
        _ = WaitForPreSettingsFileAsync(path, values, name, cts.Token);
    }

    private async Task WaitForPreSettingsFileAsync(string path, Dictionary<string, string> values, string name, CancellationToken token)
    {
        try
        {
            while (!File.Exists(path)) await Task.Delay(2000, token);
            // Give the game a moment to finish writing its first file, then change the values.
            await Task.Delay(3000, token);
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    WritePreSettingsValues(path, values);
                    CnfLog($"{name}: Pre-Settings: the graphics settings are written to the game's settings.ini. Most apply at once; the window mode at the next start.");
                    return;
                }
                catch (IOException) when (attempt < 15)
                {
                    await Task.Delay(2000, token);   // the game may have the file open for a moment
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException ex) { CnfLog("Pre-Settings: could not write settings.ini: " + ex.Message); }
    }
}
