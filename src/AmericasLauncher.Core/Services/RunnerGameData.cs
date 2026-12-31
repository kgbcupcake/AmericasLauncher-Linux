// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// Where a runner's game keeps its data (data\TITLE_ID\settings.ini and saves): the one answer the runner page, its
/// Folder line, its Profile pill, its Game settings and Play all use, so the settings the page shows and writes are
/// the ones the next Play passes to the game (LARP_DATA_DIR).
/// </summary>
/// <remarks>
/// A custom runner based on VODKA shares its base runner's folder, but its save profiles are kept under its own id
/// (Library > Profiles). Deriving the key from the folder (CNF-Vodka → "cnf-vodka") made the page edit VODKA's
/// profile while Play passed the custom runner's: the key comes from the runner, never from its folder.
/// </remarks>
public static class RunnerGameData
{
    /// <summary>What a runner's game reads its data from.</summary>
    /// <param name="ProfileKey">The key its save profiles are kept under: a custom runner's id, else "cnf-" + the runner's key.</param>
    /// <param name="DataRoot">The data folder: the selected save profile's, else the runner folder's own data.</param>
    /// <param name="FromProfile">True when a save profile is selected; Play then passes <paramref name="DataRoot"/> as LARP_DATA_DIR.</param>
    public sealed record Target(string ProfileKey, string DataRoot, bool FromProfile);

    /// <summary>The save profile key of a runner: a custom runner's own id, else "cnf-" + the launcher's key for it.</summary>
    public static string ProfileKey(string? customRunnerId, string runnerKey) =>
        string.IsNullOrWhiteSpace(customRunnerId) ? "cnf-" + runnerKey : customRunnerId;

    /// <summary>
    /// The data a runner's game reads. Throws <see cref="InvalidDataException"/> or <see cref="IOException"/> when the
    /// selected profile is missing or unsafe, as <see cref="SaveProfilePaths.SelectedDataRoot"/> does.
    /// </summary>
    public static Target Resolve(AppConfig config, string? customRunnerId, string runnerKey, string runnerFolder)
    {
        var key = ProfileKey(customRunnerId, runnerKey);
        var profile = SaveProfilePaths.SelectedDataRoot(config, key);
        return new Target(key, profile ?? Path.Combine(runnerFolder, "data"), profile != null);
    }

    /// <summary>
    /// The title's folder in a data folder (data\TITLE_ID): the one whose settings.ini was written last, else the one
    /// whose saves were. Null until the game has made one.
    /// </summary>
    public static string? TitleFolder(string dataRoot)
    {
        try
        {
            if (!Directory.Exists(dataRoot)) return null;
            var titles = Directory.EnumerateDirectories(dataRoot).ToList();
            return titles.Where(d => File.Exists(Path.Combine(d, "settings.ini")))
                       .OrderByDescending(d => File.GetLastWriteTimeUtc(Path.Combine(d, "settings.ini"))).FirstOrDefault()
                   ?? titles.Where(d => Directory.Exists(Path.Combine(d, "saves")))
                       .OrderByDescending(d => Directory.GetLastWriteTimeUtc(Path.Combine(d, "saves"))).FirstOrDefault();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>The settings.ini the game reads from this data folder (data\TITLE_ID\settings.ini); null until its title folder exists.</summary>
    public static string? SettingsFile(string dataRoot) =>
        TitleFolder(dataRoot) is { } title ? Path.Combine(title, "settings.ini") : null;

    /// <summary>The settings.ini of <see cref="SettingsFile(string)"/> when the game has written it, else null.</summary>
    public static string? ExistingSettingsFile(string dataRoot) =>
        SettingsFile(dataRoot) is { } file && File.Exists(file) ? file : null;
}
