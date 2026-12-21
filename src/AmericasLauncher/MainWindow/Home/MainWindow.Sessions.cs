// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Keep run durations for Home's recent sessions and playtime totals.</summary>
public partial class MainWindow
{
    private SessionStore? _sessionStore;
    private SessionStore Sessions => _sessionStore ??= new SessionStore(Paths.Root);

    // The profile "Play" was pressed on: the start that follows takes it, for its session.
    private string? _sessionProfile;

    private void RecordSession(RunInfo run, Action<string> log, string? buildSha, bool preload, string? profile)
    {
        try
        {
            SaveBackupAfterGame();
            if (SessionStore.From(run, buildSha, profile, preload, frames: null) is not { } session) return;
            Sessions.Add(session);
            UpdateHomePlayTime();
            log($"Session: {SessionStore.PlayedText(TimeSpan.FromSeconds(session.Seconds))}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("The session could not be written down: " + ex.Message);
        }
    }
}
