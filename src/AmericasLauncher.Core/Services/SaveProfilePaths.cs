// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public static class SaveProfilePaths
{
    public static string? SelectedDataRoot(AppConfig config, string runnerId)
    {
        if (config.SelectedSaveProfiles?.TryGetValue(runnerId, out var id) != true) return null;
        var profile = config.SaveProfiles?.FirstOrDefault(p =>
            string.Equals(p.RunnerId, runnerId, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        if (profile == null) throw new InvalidDataException("Selected save profile is missing for " + runnerId + ". Select Default or another profile in Library > Profiles.");
        return DataRoot(profile);
    }

    public static string DataRoot(SaveProfile profile)
    {
        if (!Guid.TryParseExact(profile.Id, "N", out var id) ||
            string.IsNullOrWhiteSpace(profile.RunnerId) ||
            profile.RunnerId.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '-' and not '_'))
            throw new InvalidDataException("Invalid save profile identifier.");
        var path = Path.Combine(Paths.Root, "save-profiles", profile.RunnerId, id.ToString("N"), "data");
        var current = Path.Combine(Paths.Root, "save-profiles");
        foreach (var part in new[] { profile.RunnerId, id.ToString("N"), "data" })
        {
            RefuseLink(current);
            current = Path.Combine(current, part);
        }
        RefuseLink(current);
        return path;
    }

    private static void RefuseLink(string path)
    {
        try
        {
            var attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.ReparsePoint) != 0 || (attributes & FileAttributes.Directory) == 0)
                throw new IOException("A save profile data path is linked or is not a directory: " + path);
        }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { }
    }
}
