// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Library > Mods > Folders: each card's runner icon and picture. The icon is the runner's own app icon when it is
/// bundled (assets/launchers: Darner, VODKA), else its portrait from the Larp Based cover, as on the Larp Based and
/// Backups pages. The picture is a wider cut of the same cover around that runner, faded into the card's top-right corner.
/// Without the cover a card keeps its letter tile and no picture.
/// </summary>
public partial class MainWindow
{
    private bool _modFolderArtApplied;
    private static readonly Dictionary<string, Bitmap?> ModFolderIcons = new();

    /// <summary>The XAML cards of FoldersPage: name prefix of their icon and art, and the runner each one is for.</summary>
    private static readonly (string Name, string Build)[] FolderPageCards =
        [("Darner", "darner"), ("Vic", "victory"), ("Bogdy", "victory-bogdy"), ("Cnf", "cnf-original"), ("Larpcity", "cnf")];

    /// <summary>The XAML cards' icons and pictures, once.</summary>
    private void ApplyModFolderArt()
    {
        if (_modFolderArtApplied || FoldersView is not { } page) return;
        _modFolderArtApplied = true;
        foreach (var (name, build) in FolderPageCards)
            SetModFolderArt(page.FindControl<Border>(name + "FolderIcon"), page.FindControl<Border>(name + "FolderArt"), build);
    }

    /// <summary>Puts <paramref name="build"/>'s icon into <paramref name="icon"/> and its picture into <paramref name="art"/>.</summary>
    private static void SetModFolderArt(Border? icon, Border? art, string build)
    {
        var portrait = ModFolderPortrait(build);
        var cover = CoverArt.Value;
        if (icon != null)
        {
            IBrush? brush = ModFolderBundledIcon(build) is { } bundled
                ? new ImageBrush(bundled) { Stretch = Stretch.UniformToFill }
                : cover != null && portrait is { } at ? CoverCut(cover, at, 1, 1) : null;
            if (brush != null)
            {
                icon.Child = null;
                icon.Background = brush;
            }
        }
        if (art != null && cover != null && portrait is { } p)
        {
            CornerArt(art, CoverCut(cover, p, 1.7, 1.1));
        }
    }

    /// <summary>
    /// A card's picture: full in its top-right corner, fading out towards the bottom-left, so the text beside it stays
    /// clear. Used by the Mod Folders cards and the MP and Launchers cards.
    /// </summary>
    private static void CornerArt(Border art, IBrush picture)
    {
        art.Background = picture;
        art.OpacityMask = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Colors.Black, 0),
                new GradientStop(Color.FromArgb(0x80, 0, 0, 0), 0.25),
                new GradientStop(Colors.Transparent, 0.5),
            },
        };
    }

    /// <summary>
    /// The picture of a card on Play > MP or Launchers: the bundled Port Status art for SixM (night drive), AmericasM
    /// (sunset coast), VI:MP (neon skyline) and PengVIn (palms); a runner's cover portrait for VODKA.
    /// </summary>
    internal static void ApplyLauncherCardArt(Border? art, string key)
    {
        if (art == null) return;
        var file = key switch
        {
            "sixm" => "night-drive", "americasm" => "sunset-coast", "vimp" => "neon-skyline", "pengvin" => "palms", _ => null,
        };
        if (file == null)
        {
            SetModFolderArt(null, art, key);
            return;
        }
        if (!ModFolderIcons.TryGetValue("art:" + file, out var bitmap))
        {
            try
            {
                using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/port-status/{file}.png"));
                bitmap = Bitmap.DecodeToWidth(stream, 520);
            }
            catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException) { }
            ModFolderIcons["art:" + file] = bitmap;
        }
        if (bitmap != null) CornerArt(art, new ImageBrush(bitmap) { Stretch = Stretch.UniformToFill });
    }

    /// <summary>
    /// A cut of the cover around a subject: <paramref name="wide"/> and <paramref name="tall"/> times the subject's side,
    /// kept inside the 1672x941 collage.
    /// </summary>
    private static ImageBrush CoverCut(Bitmap cover, (double X, double Y, double Side) at, double wide, double tall)
    {
        double w = Math.Min(at.Side * wide, 1672), h = Math.Min(at.Side * tall, 941);
        var x = Math.Clamp(at.X - w / 2, 0, 1672 - w);
        var y = Math.Clamp(at.Y - h / 2, 0, 941 - h);
        double sx = cover.Size.Width / 1672, sy = cover.Size.Height / 941;
        return new ImageBrush(cover)
        {
            SourceRect = new RelativeRect(x * sx, y * sy, w * sx, h * sy, RelativeUnit.Absolute),
            Stretch = Stretch.UniformToFill,
        };
    }

    /// <summary>The subject of the cover for a runner's card. The shared VIctory folder takes ReVIctory's picture.</summary>
    private static (double X, double Y, double Side)? ModFolderPortrait(string build)
    {
        if (build == "darner") return DarnerPortrait;
        CnfRunner? runner = build switch
        {
            "cnf-original" => CnfRunner.Original,
            "cnf" => CnfRunner.Community,
            "vodka" => CnfRunner.Vodka,
            "vodka-rdna" => CnfRunner.VodkaRdna,
            "gimmzy" => CnfRunner.Gimzzy,
            "minixs" => CnfRunner.MiniXs,
            "victory-bogdy" => CnfRunner.Bogdy,
            "lmb" or "victory" => CnfRunner.Lmb,
            _ => null,
        };
        return runner is { } r && Portraits.TryGetValue(r, out var at) ? at : null;
    }

    /// <summary>The runner's own bundled app icon (assets/launchers), or null.</summary>
    private static Bitmap? ModFolderBundledIcon(string build)
    {
        var file = build switch
        {
            "darner" => "darner",
            "vodka" or "vodka-rdna" => "vodka",
            _ => null,
        };
        if (file == null) return null;
        if (ModFolderIcons.TryGetValue(file, out var cached)) return cached;
        Bitmap? bitmap = null;
        try
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/launchers/{file}.png"));
            bitmap = Bitmap.DecodeToWidth(stream, 128);
        }
        catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException) { }
        return ModFolderIcons[file] = bitmap;
    }

    /// <summary>A card's file-count badge: "N files" (its flyout lists them), hidden when the folder is empty.</summary>
    private static void SetFolderCount(Button badge, TextBlock countText, TextBox list, int count, string text)
    {
        badge.IsVisible = count > 0;
        countText.Text = count == 1 ? Localizer.T("1 file") : string.Format(Localizer.T("{0} files"), count.ToString("N0"));
        list.Text = text;
    }
}
