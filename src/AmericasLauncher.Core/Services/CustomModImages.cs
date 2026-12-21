// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// Card pictures the player chose for mods (mod-images/ in the launcher's data folder). The chosen file is copied in, so
/// moving or deleting the original does not lose it. One picture per mod id, shared by every runner.
/// </summary>
internal static class CustomModImages
{
    internal static readonly string[] Extensions = [".png", ".jpg", ".jpeg", ".webp", ".bmp", ".gif"];
    internal const long MaxBytes = 15 * 1024 * 1024;

    internal static string Folder => Path.Combine(Paths.Root, "mod-images");

    /// <summary>The saved picture for <paramref name="modId"/>, or null.</summary>
    internal static string? Find(string modId, string? folder = null)
    {
        var stem = Stem(modId);
        if (stem.Length == 0) return null;
        folder ??= Folder;
        return Extensions.Select(ext => Path.Combine(folder, stem + ext)).FirstOrDefault(File.Exists);
    }

    /// <summary>Copies <paramref name="source"/> in as the picture for <paramref name="modId"/>, replacing any earlier one.</summary>
    /// <exception cref="InvalidDataException">Not a supported picture, or too large.</exception>
    internal static string Set(string modId, string source, string? folder = null)
    {
        var stem = Stem(modId);
        var ext = Path.GetExtension(source).ToLowerInvariant();
        if (stem.Length == 0) throw new InvalidDataException("This mod has no name to save a picture under.");
        if (!Extensions.Contains(ext))
            throw new InvalidDataException("Choose a PNG, JPG, WebP, BMP or GIF picture.");
        if (new FileInfo(source).Length > MaxBytes)
            throw new InvalidDataException("The picture is larger than 15 MB.");

        folder ??= Folder;
        Directory.CreateDirectory(folder);
        var target = Path.Combine(folder, stem + ext);
        File.Copy(source, target + ".part", overwrite: true);
        Clear(modId, folder);
        File.Move(target + ".part", target, overwrite: true);
        return target;
    }

    /// <summary>Deletes the saved picture for <paramref name="modId"/>, if any.</summary>
    internal static void Clear(string modId, string? folder = null)
    {
        var stem = Stem(modId);
        if (stem.Length == 0) return;
        folder ??= Folder;
        foreach (var ext in Extensions)
        {
            var path = Path.Combine(folder, stem + ext);
            if (File.Exists(path)) File.Delete(path);
        }
    }

    // "local:Phone-Kit" and "local:phone_kit" are the same mod; the id's kind stays, so a local file and a catalog mod
    // with the same name keep separate pictures.
    private static string Stem(string modId)
    {
        var colon = modId.IndexOf(':');
        var kind = colon > 0 ? PortwatchDetect.Key(modId[..colon]) : "";
        var name = PortwatchDetect.Key(colon > 0 ? modId[(colon + 1)..] : modId);
        return name.Length == 0 ? "" : kind.Length > 0 ? kind + "-" + name : name;
    }
}
