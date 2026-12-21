// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Launch cards open the original launchers; their setup stays in a separate options window.</summary>
public partial class MainWindow
{
    private Window? _externalLauncherSetup;

    internal void ShowVodkaLauncherOptions() => VodkaNavButton.IsChecked = true;

    internal async Task OpenVodkaLauncherCardAsync()
    {
        if (_vodkaBusy) return;
        if (!OperatingSystem.IsLinux() && !System.IO.File.Exists(VodkaLauncherExe))
        {
            ShowVodkaLauncherOptions();
            return;
        }
        await OpenVodkaLauncherAsync();
    }

    internal async Task OpenExternalLauncherAsync(bool sixM, bool setup = false)
    {
        if (sixM) UpdateSixMPage();
        else UpdateAmericasMPage();

        if (!setup && (sixM ? SixMOpenButton.IsEnabled : AmericasMOpenButton.IsEnabled))
        {
            if (sixM) await SixMOpenAsync();
            else AmericasMOpen_Click(null, new Avalonia.Interactivity.RoutedEventArgs());
            return;
        }

        if (_externalLauncherSetup is { } existing)
        {
            existing.Activate();
            return;
        }

        var window = Dialogs.NewWindow(Localizer.T(sixM ? "SixM" : "AmericasM"), 760, 680);
        window.Content = new Border
        {
            Padding = new Thickness(16),
            Child = sixM ? SixMView : AmericasMView
        };
        _externalLauncherSetup = window;
        try { await window.ShowDialog(this); }
        finally
        {
            // The setup controls are reused the next time the player opens options.
            if (window.Content is Border border) border.Child = null;
            window.Content = null;
            _externalLauncherSetup = null;
        }
    }
}
