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
// installed and which of its runtimes are there. VODKA's own launcher is no longer opened: its dev stopped working on it.
public partial class MainWindow
{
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

    private void UpdateVodkaPage()
    {
        if (VodkaStatusText == null) return;
        var installed = File.Exists(VodkaExe);
        VodkaStatusText.Text = installed
            ? $"Installed in {Win(CnfVodkaFolder)}" + (VodkaInstalledTag is { Length: > 0 } tag ? $" (release {tag})" : "")
            : "Not installed yet. Install it on the Larp Based page.";
        VodkaFolderButton.IsEnabled = Directory.Exists(CnfVodkaFolder);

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
            ToolTip.SetTip(chip, present ? $"Found: {Win(full)}" : $"Missing: {Win(full)}. Run scripts\\get-runtimes.ps1 from the VODKA folder, or copy it there by hand.");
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

    internal void VodkaRefresh_Click(object? sender, RoutedEventArgs e) => UpdateVodkaPage();
}
