// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Platform;

namespace AmericasLauncher;

/// <summary>
/// Linux: the screen stays on while a game runs (Settings > Linux, on by default). Now Playing's tick sees every game
/// start and end, a Stop or a crash included, and calls <see cref="UpdateKeepAwake"/>; closing the launcher lets go too.
/// </summary>
public partial class MainWindow
{
    private readonly IdleInhibitor _idle = new();
    private bool _keepAwakeHooked;

    private void UpdateKeepAwake()
    {
        if (!OperatingSystem.IsLinux()) return;
        if (!_keepAwakeHooked)
        {
            _keepAwakeHooked = true;
            // A D-Bus hold ends with the launcher anyway; xset's earlier values have to be put back.
            Closing += (_, _) =>
            {
                try { _idle.ReleaseAsync(null).Wait(TimeSpan.FromSeconds(2)); } catch (Exception) { /* closing anyway */ }
            };
        }
        var game = CurrentGame();
        if (game != null && _config.KeepScreenAwake) _ = _idle.HoldAsync($"{game.Name} is running", Log);
        else _ = _idle.ReleaseAsync(Log);
    }
}
