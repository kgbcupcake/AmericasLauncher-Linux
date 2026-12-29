// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Where a runner's saves folder goes when it has none yet: data\TITLE_ID\saves. A runner that was set up (its data
/// folder is there) but whose game has not saved yet has no saves folder, and a restore or an installed save must still
/// be able to go there; the folder is made first. The Profiles page does the same for a new profile.
/// </summary>
public static partial class SaveFolders
{
    /// <summary>The game's title id: data\7952987A holds its settings.ini and its saves.</summary>
    public const string GameTitleId = "7952987A";

    [GeneratedRegex("^[0-9A-Fa-f]{8}$")]
    private static partial Regex TitleIdPattern();

    /// <summary>True for a folder name that is a title id (eight hex digits, like 7952987A).</summary>
    public static bool IsTitleId(string? name) => name != null && TitleIdPattern().IsMatch(name);

    /// <summary>
    /// The saves folder to make under <paramref name="dataRoot"/>, or null when that data folder does not exist (the runner
    /// was never set up: there is nowhere sensible to put a save). The title id is, in order: the one of
    /// <paramref name="fromSaves"/> (the saves folder the save came from, ...\data\TITLE_ID\saves), the one title folder
    /// the data folder has, else the game's own (<see cref="GameTitleId"/>).
    /// </summary>
    public static string? SavesToCreate(string dataRoot, string? fromSaves = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dataRoot) || !Directory.Exists(dataRoot)) return null;
            var title = TitleOf(fromSaves);
            if (title == null)
            {
                var titles = Directory.EnumerateDirectories(dataRoot).Select(Path.GetFileName).Where(IsTitleId).ToList();
                title = titles.Count == 1 ? titles[0] : titles.FirstOrDefault(t => t!.Equals(GameTitleId, StringComparison.OrdinalIgnoreCase));
            }
            return Path.Combine(dataRoot, title ?? GameTitleId, "saves");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>The title id of a saves folder (...\data\7952987A\saves gives 7952987A), or null when it has none.</summary>
    public static string? TitleOf(string? savesFolder)
    {
        if (string.IsNullOrWhiteSpace(savesFolder)) return null;
        var trimmed = savesFolder.Replace('\\', '/').TrimEnd('/');
        if (!trimmed.EndsWith("/saves", StringComparison.OrdinalIgnoreCase)) return null;
        var parent = Path.GetFileName(trimmed[..^"/saves".Length]);
        return IsTitleId(parent) ? parent : null;
    }
}
