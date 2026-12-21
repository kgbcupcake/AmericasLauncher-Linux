// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Media;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The status strip at the top (Marie's HQ style): a dot each for the game paths, the picked runner and the launcher.
public partial class MainWindow
{
    private enum StripState { Unknown, Online, Warning, Offline }

    private void InitStatusStrip()
    {
        PlatformIndicatorText.Text = OperatingSystem.IsWindows() ? "WINDOWS" : OperatingSystem.IsLinux() ? "LINUX" : "MACOS";
        SetStrip(LauncherDot, LauncherIndicator, StripState.Online, "The launcher is up to date (as far as it last checked).");
        SetStrip(RunnerDot, RunnerIndicator, StripState.Unknown, "No runner picked yet.");
        SetStrip(GameDot, GameIndicator, StripState.Unknown, "Game paths not checked yet.");
    }

    private static void SetStrip(Border dot, Control indicator, StripState state, string tip)
    {
        dot.Classes.Set("online", state == StripState.Online);
        dot.Classes.Set("warning", state == StripState.Warning);
        dot.Classes.Set("offline", state == StripState.Offline);
        ToolTip.SetTip(indicator, Localizer.T(tip));
    }

    /// <summary>GAME: green when the game folder and exe are set and the folder exists, red when one is missing.</summary>
    private void UpdateStripGame()
    {
        var folder = _config.GameFolder;
        var exe = _config.GameExe;
        if (string.IsNullOrWhiteSpace(folder) || string.IsNullOrWhiteSpace(exe))
            SetStrip(GameDot, GameIndicator, StripState.Offline, "The game folder or game exe is not set: Settings > Game Paths.");
        else if (!Directory.Exists(folder))
            SetStrip(GameDot, GameIndicator, StripState.Warning, $"The game folder is missing: {Win(folder)}");
        else
            SetStrip(GameDot, GameIndicator, StripState.Online, $"Game folder: {Win(folder)}");
    }

    /// <summary>RUNNER: the picked runner's name, coloured by the status the Launch page shows for it.</summary>
    private void UpdateStripRunner(string status, IBrush color)
    {
        var name = Selected?.Name;
        RunnerIndicatorText.Text = string.IsNullOrWhiteSpace(name) ? "RUNNER" : name.ToUpperInvariant();
        var state = color == Brushes.LimeGreen ? StripState.Online
            : color == Brushes.Orange ? StripState.Warning
            : color == Brushes.IndianRed ? StripState.Offline
            : StripState.Unknown;
        var tip = string.IsNullOrWhiteSpace(name) ? "No runner picked yet."
            : string.IsNullOrWhiteSpace(status) ? name : $"{name}: {Localizer.T(status)}";
        SetStrip(RunnerDot, RunnerIndicator, state, tip);
    }

    /// <summary>LAUNCHER: yellow while a newer launcher release is waiting.</summary>
    private void UpdateStripLauncher(bool updateAvailable)
    {
        LauncherIndicatorText.Text = updateAvailable ? "UPDATE" : "LAUNCHER";
        SetStrip(LauncherDot, LauncherIndicator, updateAvailable ? StripState.Warning : StripState.Online,
            updateAvailable ? "A new launcher update is available: Settings > Update Now." : "The launcher is up to date (as far as it last checked).");
    }

    /// <summary>Opens the sidebar page whose button is named <paramref name="navButton"/> (the Home page's runner chips).</summary>
    internal void OpenPage(string? navButton)
    {
        if (navButton != null && this.FindControl<RadioButton>(navButton) is { } button) button.IsChecked = true;
    }
}
