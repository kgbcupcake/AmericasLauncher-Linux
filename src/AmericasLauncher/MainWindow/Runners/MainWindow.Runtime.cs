// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Runner settings page > VODKA and MiniXS: the picture size they start with, and Runtime, the files they need beside the exe (the
/// Direct3D 12 Agility SDK, DLSS, Streamline, FSR, XeSS, SDL3 ...). VODKA's own scripts/get-runtimes.ps1 lists the files
/// with their addresses and SHA-256: the launcher reads that table and downloads and checks the files itself, so no
/// PowerShell is needed. MiniXS has its own get-d3d12 / get-dlss / get-fsr / get-mfg commands, which are run for it.
/// </summary>
public partial class MainWindow
{
    private static readonly (string Tag, string Label)[] RunnerResolutions =
    [
        ("default", "Default"), ("ultrawide", "Ultrawide (native)"), ("3840x1600", "3840x1600"), ("3440x1440", "3440x1440"), ("2560x1080", "2560x1080"),
        ("3840x2160", "3840x2160"), ("2560x1440", "2560x1440"),
        ("1920x1080", "1920x1080"), ("1664x936", "1664x936"), ("1280x720", "1280x720"), ("3840x2400", "3840x2400"),
        ("2560x1600", "2560x1600"), ("1920x1200", "1920x1200"), ("1680x1050", "1680x1050"), ("1280x800", "1280x800"),
    ];

    private bool _resolutionLoading;
    private bool _quickPlayLoading;

    /// <summary>The key the active runner's picture size is kept under in the config.</summary>
    private string CnfResolutionKey => CnfRunnerKey;

    private string CnfResolution => _config.Resolution.GetValueOrDefault(CnfResolutionKey, "default");

    /// <summary>The key the active runner's watchdog choice is kept under in the config.</summary>
    private string CnfRunnerKey => _cnfCustom is { } customPage ? customPage.Id : CnfActive switch
    {
        CnfRunner.Community => "community", CnfRunner.Vodka => "vodka", CnfRunner.VodkaRdna => "vodka-rdna", CnfRunner.Gimzzy => "gimzzy", CnfRunner.Bogdy => "victory-bogdy", CnfRunner.MiniXs => "minixs", CnfRunner.Lmb => "lmb", _ => "original",
    };

    /// <summary>Whether the player turned the title's 30-second watchdog off for the active runner (default: left on).</summary>
    private bool CnfWatchdogOff => _config.TitleWatchdogOff.GetValueOrDefault(CnfRunnerKey);

    private bool _watchdogLoading;

    internal void CnfWatchdogOff_Changed(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_watchdogLoading || CnfWatchdogOffBox == null) return;
        var off = CnfWatchdogOffBox.IsChecked == true;
        if (off == CnfWatchdogOff) return;
        if (off) _config.TitleWatchdogOff[CnfRunnerKey] = true;
        else _config.TitleWatchdogOff.Remove(CnfRunnerKey);
        _configService.Save(_config);
        CnfLog(off
            ? $"{CnfRunnerName}: the 30-second watchdog is off from the next start. A long stall can pass now, but if the graphics card has really hung the game stays frozen: press Stop."
            : $"{CnfRunnerName}: the 30-second watchdog is on again from the next start.");
    }

    /// <summary>Shows the picture size and runner setup cards for VODKA and MiniXS, with the saved size selected.</summary>
    private void RefreshCnfExtras()
    {
        if (CnfQuickPlayBox != null)
        {
            _quickPlayLoading = true;
            try
            {
                var mode = _config.CnfQuickPlayConsoleMode.GetValueOrDefault(CnfRunnerKey, "");
                CnfQuickPlayBox.SelectedItem = CnfQuickPlayBox.Items.OfType<ComboBoxItem>()
                    .FirstOrDefault(i => string.Equals(i.Tag as string, mode, StringComparison.OrdinalIgnoreCase))
                    ?? CnfQuickPlayBox.Items.OfType<ComboBoxItem>().First();
            }
            finally { _quickPlayLoading = false; }
        }
        RefreshCnfSaveProfileBox();
        if (CnfWatchdogOffBox != null)
        {
            _watchdogLoading = true;
            try { CnfWatchdogOffBox.IsChecked = CnfWatchdogOff; }
            finally { _watchdogLoading = false; }
            CnfWatchdogOffBox.IsVisible = !CnfIsBogdy;   // VIctory - Bogdy is started by its own linux/play.sh
        }
        if (CnfExtrasPanel == null) return;
        // Every runner's page has the same sections as VODKA's: Resolution and the options grid, and Runner setup with
        // Runtime files (installers for VODKA and MiniXS, a check of the files in the runner's folder for the others),
        // Pre-settings and Performance.
        CnfExtrasPanel.IsVisible = true;
        CnfRunnerToolsPanel.IsVisible = true;
        CnfRuntimeButton.IsVisible = true;
        CnfPerformanceButton.IsVisible = true;
        CnfPreSettingsButton.IsVisible = true;
        ToolTip.SetTip(CnfPerformanceButton, $"Tune {CnfPerformance.Name}'s pipeline, memory and processor options.");
        ShowVodkaOptions();
        ShowCnfPresets();
        if (!CnfExtrasPanel.IsVisible) return;
        // Ultrawide (native) is VODKA's VI-Ultrawide (LARP_ULTRAWIDE); the other runners take the sizes only.
        var wantUltrawide = CnfIsVodka;
        if (CnfResolutionBox.Items.Count == 0 || CnfResolutionBox.Items.OfType<ComboBoxItem>().Any(i => (string?)i.Tag == "ultrawide") != wantUltrawide)
        {
            _resolutionLoading = true;
            try
            {
                CnfResolutionBox.Items.Clear();
                foreach (var (tag, label) in RunnerResolutions.Where(r => wantUltrawide || r.Tag != "ultrawide"))
                    CnfResolutionBox.Items.Add(new ComboBoxItem { Tag = tag, Content = label });
            }
            finally { _resolutionLoading = false; }
        }
        _resolutionLoading = true;
        try
        {
            CnfResolutionBox.SelectedItem = CnfResolutionBox.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Tag as string, CnfResolution, StringComparison.OrdinalIgnoreCase)) ?? CnfResolutionBox.Items[0];
        }
        finally { _resolutionLoading = false; }
        CnfRuntimeButton.IsEnabled = CnfInstalled && !_cnfBusy && !_cnfRunning;
        CnfPreSettingsButton.IsEnabled = CnfRuntimeButton.IsEnabled;
        CnfPerformanceButton.IsEnabled = CnfRuntimeButton.IsEnabled;
    }

    internal void CnfResolution_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (_resolutionLoading || CnfResolutionBox.SelectedItem is not ComboBoxItem { Tag: string value }) return;
        if (CnfResolution == value) return;
        _config.Resolution[CnfResolutionKey] = value;
        _configService.Save(_config);
        CnfLog($"{CnfRunnerName} picture size: {(value == "default" ? "the game's saved setting" : value)}. It applies from the next start.");
        ShowCnfPresets();
    }

    internal void CnfQuickPlay_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (_quickPlayLoading || CnfQuickPlayBox.SelectedItem is not ComboBoxItem { Tag: string mode }) return;
        if (mode is "s" or "x") _config.CnfQuickPlayConsoleMode[CnfRunnerKey] = mode;
        else _config.CnfQuickPlayConsoleMode.Remove(CnfRunnerKey);
        _configService.Save(_config);
        CnfLog(mode is "s" or "x"
            ? $"Quick Play for {CnfRunnerName} is set to Series {mode.ToUpperInvariant()}."
            : $"Quick Play for {CnfRunnerName} needs a console choice.");
        ShowCnfPresets();
    }

    internal async void CnfRuntime_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!CnfInstalled || _cnfBusy || _cnfRunning) return;
        if (CnfIsMiniXs) await MiniXsRuntimeAsync();
        else if (CnfIsVodka) await VodkaRuntimeAsync();
        else ShowRuntimeFilesCheck();
    }

    /// <summary>The black-screen check of <see cref="CnfService.UpscalerProblem"/> for the folder's own settings.ini; null when fine or not there yet.</summary>
    private string? CnfUpscalerProblem(string folder) =>
        CnfVodkaIni(folder) is { } ini
            ? CnfService.UpscalerProblem(ini, relative => File.Exists(Path.Combine(folder, relative.Replace('\\', Path.DirectorySeparatorChar))))
            : null;

    /// <summary>The values of VODKA's settings.ini (data\TITLE_ID\settings.ini), or null before the game has made it.</summary>
    private Dictionary<string, string>? CnfVodkaIni(string folder)
    {
        try
        {
            var data = SaveProfilePaths.SelectedDataRoot(_config, CnfSaveProfileKey) ?? Path.Combine(folder, "data");
            var ini = Directory.Exists(data) ? Directory.EnumerateFiles(data, "settings.ini", SearchOption.AllDirectories).FirstOrDefault() : null;
            return ini == null ? null : CnfService.ParseIniValues(File.ReadAllText(ini));
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException) { return null; }
    }

    // ---- VODKA: the table of its own script -------------------------------------------------------------------------

    private static readonly string[] VodkaOptionalRuntimes = ["DLSSRR", "DLSSLATEWARP", "DLSSINT8"];

    private async Task VodkaRuntimeAsync()
    {
        var folder = CnfFolderPath;
        var rdna = CnfIsVodkaRdna; // capture the runner before any asynchronous work or page changes
        var script = Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "get-runtimes.ps1", SearchOption.AllDirectories).FirstOrDefault() : null;
        if (script == null)
        {
            await LocBox.Show("The runtime list (scripts/get-runtimes.ps1) is not in the VODKA folder. Install VODKA again from the Install menu, then try again.",
                "VODKA Runtime", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var components = RuntimeManifest.Parse(await File.ReadAllTextAsync(script));
        if (components.Count == 0)
        {
            await LocBox.Show("The runtime list could not be read from " + Path.GetFileName(script) + ".", "VODKA Runtime", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _cnfBusy = true;
        _cnfNote = "Checking the runtime files...";
        UpdateCnfState();
        var present = new Dictionary<string, bool>();
        var shadersThere = false;
        List<string>? nvidiaCards = null;
        try
        {
            nvidiaCards = CnfIsVodkaRdna ? null : await DlssNeuralRendering.NvidiaCardNamesAsync();
            await Task.Run(() =>
            {
                foreach (var c in components) present[c.Key] = RuntimeInstaller.Missing(c, folder).Count == 0;
                shadersThere = VodkaShaders.Present(folder);
            });
        }
        finally { _cnfBusy = false; _cnfNote = null; UpdateCnfState(); }

        var boxes = components.Select(c => (C: c, Box: new CheckBox
        {
            Content = c.Label + (present[c.Key] ? "  (installed)" : "") + (VodkaOptionalRuntimes.Contains(c.Key) ? "  (optional)" : ""),
            IsChecked = !present[c.Key] && !VodkaOptionalRuntimes.Contains(c.Key),
            Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0")
        })).ToList();
        // The replacement shaders vodka.exe needs: VODKA's zip has them, Vodka-RDNA's has none and takes VODKA's newest
        // (its get-runtimes.ps1 "Shaders", which the list above cannot carry: its files come from VODKA's release).
        var shaderBox = new CheckBox
        {
            Content = Localizer.T(rdna ? "Vodka-RDNA replacement shaders (matched to this release)" : "VODKA replacement shaders (latest, from gtahub skuza/vodka)") + (shadersThere ? "  (installed)" : ""),
            IsChecked = !shadersThere, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0"),
        };
        // DLSS 5 Neural Rendering (NVIDIA only, not in VODKA's list): its own pinned archive, one build per card generation.
        var nrBuilds = DlssNeuralRendering.BuildsFor(nvidiaCards ?? []);
        var nrThere = DlssNeuralRendering.Installed(folder, nrBuilds);
        var nrBox = nvidiaCards is not { Count: > 0 } ? null : new CheckBox
        {
            Content = Localizer.T("NVIDIA DLSS 5 Neural Rendering 310.9.16 (experimental, about 745 MB)") + (nrThere ? "  (installed)" : "") + "  (optional)",
            IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0"),
        };
        var install = CnfToolActionButton("Install selected files", primary: true);
        var close = CnfToolActionButton("Back to runner settings");
        var items = new List<Control> { CnfToolOptionCard(shaderBox) };
        items.AddRange(boxes.Select(b => CnfToolOptionCard(b.Box)));
        if (nrBox != null) items.Add(CnfToolOptionCard(nrBox));
        items.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { install, close } });
        close.Click += (_, _) => CnfToolDetailPanel.IsVisible = false;
        install.Click += async (_, _) =>
        {
            if (shaderBox.IsChecked != true && nrBox?.IsChecked != true && boxes.All(b => b.Box.IsChecked != true)) return;
            install.IsEnabled = false;
            _cnfBusy = true;
            UpdateCnfState();
            try
            {
                if (nrBox?.IsChecked == true)
                {
                    _cnfNote = "Downloading DLSS 5 Neural Rendering (about 745 MB)...";
                    UpdateCnfState();
                    await DlssNeuralRendering.InstallAsync(NvidiaHttp, folder, nrBuilds, CnfLog);
                }
                if (shaderBox.IsChecked == true)
                {
                    _cnfNote = "Downloading VODKA's replacement shaders...";
                    UpdateCnfState();
                    if (rdna)
                    {
                        var source = Path.GetDirectoryName(Path.GetDirectoryName(script))!;
                        if (!await VodkaShaderPack.InstallRdnaAsync(source, folder, CnfLog, CancellationToken.None))
                            throw new IOException("Vodka-RDNA's shader pack was not installed. The previous pack and manifest were kept.");
                    }
                    else await VodkaShaders.SyncAsync(NvidiaHttp, folder, CnfLog);
                }
                foreach (var (component, box) in boxes.Where(b => b.Box.IsChecked == true))
                {
                    _cnfNote = $"Downloading {component.Label}...";
                    UpdateCnfState();
                    await RuntimeInstaller.InstallAsync(component, folder, RuntimeInstaller.HttpDownload(NvidiaHttp), CnfLog);
                }
                _cnfNote = "The runtime files are installed.";
            }
            catch (Exception ex)
            {
                CnfLog("Runtime: " + ex.Message);
                _cnfNote = "Runtime failed: " + ex.Message;
            }
            finally
            {
                _cnfBusy = false;
                UpdateCnfState();
                install.IsEnabled = true;
            }
        };
        ShowCnfToolPage($"{CnfRunnerName} runtime files",
            "Select runtime components to install. Every file is checked against VODKA's own SHA-256 list.", items);
    }

    // ---- MiniXS: its own commands -----------------------------------------------------------------------------------

    private Task MiniXsRuntimeAsync()
    {
        var commands = new (string Command, string Label)[]
        {
            ("get-d3d12", "Direct3D 12 Agility SDK (required)"),
            ("get-dlss", "NVIDIA DLSS and Streamline (NVIDIA cards)"),
            ("get-fsr", "AMD FidelityFX (AMD cards)"),
            ("get-mfg", "MFG Unlocker (Frame Generation on RTX 20/30/40)"),
        };
        var boxes = commands.Select((c, i) => (C: c, Box: new CheckBox
        {
            Content = c.Label, IsChecked = i == 0, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0")
        })).ToList();
        var install = CnfToolActionButton("Install selected files", primary: true);
        var close = CnfToolActionButton("Back to runner settings");
        var items = boxes.Select(b => CnfToolOptionCard(b.Box)).Cast<Control>().ToList();
        items.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { install, close } });
        close.Click += (_, _) => CnfToolDetailPanel.IsVisible = false;
        install.Click += async (_, _) =>
        {
            if (boxes.All(b => b.Box.IsChecked != true)) return;
            install.IsEnabled = false;
            _cnfBusy = true;
            UpdateCnfState();
            try
            {
                foreach (var (component, _) in boxes.Where(b => b.Box.IsChecked == true))
                    await RunModScriptAsync($"MiniXS: {component.Command}", new ModScript(CnfExePath, [component.Command], CnfFolderPath));
            }
            finally
            {
                _cnfBusy = false;
                UpdateCnfState();
                install.IsEnabled = true;
            }
        };
        ShowCnfToolPage("MiniXS runtime files", "Select the runtime commands MiniXS should run. Each command checks its files.", items);
        return Task.CompletedTask;
    }
}
