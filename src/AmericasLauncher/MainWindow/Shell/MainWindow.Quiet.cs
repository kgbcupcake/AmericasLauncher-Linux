// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Controls;

namespace AmericasLauncher;

/// <summary>
/// Quiet while playing: when a game runs and the launcher is not the window in front (the game is) or is minimized,
/// the launcher stops drawing what moves on its own, so it does not take GPU time from the game. The sunset glow
/// stays on its last frame, the pulsing status dots hold still (the "quiet" class on RootGrid, MainWindow.axaml) and
/// log lines are drawn once a second instead of every 50 ms. All of it comes back when the launcher is in front again
/// or the game ends.
/// </summary>
public partial class MainWindow
{
    private bool _quiet;
    private bool _quietHooked;

    private static readonly TimeSpan LogEveryNormal = TimeSpan.FromMilliseconds(50);
    private static readonly TimeSpan LogEveryQuiet = TimeSpan.FromSeconds(1);

    /// <summary>Follows the window's focus and size; Now Playing calls UpdateQuiet when a game starts or ends.</summary>
    private void HookQuietMode()
    {
        if (_quietHooked) return;
        _quietHooked = true;
        Activated += (_, _) => UpdateQuiet();
        Deactivated += (_, _) => UpdateQuiet();
        PropertyChanged += (_, e) =>
        {
            if (e.Property == WindowStateProperty) UpdateQuiet();
        };
    }

    private void UpdateQuiet()
    {
        var quiet = AnyGameRunning && (!IsActive || WindowState == WindowState.Minimized);
        if (quiet == _quiet) return;
        _quiet = quiet;
        RootGrid.Classes.Set("quiet", quiet);
        AmbientBackground.Paused = quiet;
        if (_logTimer != null) _logTimer.Interval = quiet ? LogEveryQuiet : LogEveryNormal;
    }
}
