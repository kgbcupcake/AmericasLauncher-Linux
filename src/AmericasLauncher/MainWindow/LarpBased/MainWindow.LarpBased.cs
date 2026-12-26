// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based (the CNF page), as upstream's v3.3 page: the cover collage whole at the banner's right, fading into the
/// banner's ground under the text, and a square cut from it as each runner row's portrait. Without the picture the
/// banner is plain and the rows keep their letter tiles.
/// </summary>
public partial class MainWindow
{
    private const double ArtFeather = 0.26;   // the share of the picture that fades in from the banner's ground
    private bool _larpArtApplied;
    private IBrush? _larpFeather;

    private static readonly Lazy<Bitmap?> CoverArt = new(() =>
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/covers/cover.png"));
            return new Bitmap(stream);
        }
        catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException)
        {
            return null;
        }
    });

    // Centre and side of a subject for each runner, in the pixels of upstream's 1672x941 collage (MainWindow.CoverArt.cs there).
    private static readonly Dictionary<CnfRunner, (double X, double Y, double Side)> Portraits = new()
    {
        [CnfRunner.Vodka] = (170, 555, 240),
        [CnfRunner.Community] = (505, 725, 300),
        [CnfRunner.VodkaRdna] = (1505, 625, 300),   // upstream's vodka-rdna portrait
        [CnfRunner.MiniXs] = (1185, 485, 250),
        [CnfRunner.Gimzzy] = (795, 490, 440),   // upstream's cnf-gimzzy portrait
        [CnfRunner.Bogdy] = (180, 185, 260),   // upstream gives VIctory - Bogdy the FoxHound picture
        [CnfRunner.Lmb] = (1185, 485, 250),   // upstream gives LMB the ReVIctory picture
        [CnfRunner.Original] = (455, 245, 230),
    };

    /// <summary>A brush of the theme by its key (AccentBrush, OnlineBrush ...).</summary>
    private IBrush ThemeBrush(string key) =>
        this.TryFindResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : Brushes.Gray;

    /// <summary>Installed: the runner's exe is in its folder, or the launcher installed it there.</summary>
    private bool CnfInstalledFor(CnfRunner runner)
    {
        var folder = CnfFolderFor(runner);
        var exe = runner switch
        {
            CnfRunner.MiniXs => Path.Combine(folder, CnfService.MiniXsExe),
            CnfRunner.Bogdy => BogdyPackage.ExePath,
            CnfRunner.Vodka or CnfRunner.VodkaRdna => Path.Combine(folder, CnfService.VodkaExe),
            _ => Path.Combine(folder, "bin", "larp.exe"),
        };
        var tag = runner switch
        {
            CnfRunner.Community => _config.CnfCommunityTag, CnfRunner.Vodka => _config.CnfVodkaTag, CnfRunner.VodkaRdna => _config.CnfVodkaRdnaTag, CnfRunner.Gimzzy => _config.CnfGimzzyTag, CnfRunner.Bogdy => BogdyPackage.InstalledTag ?? "",
            CnfRunner.MiniXs => _config.CnfMiniXsTag, CnfRunner.Lmb => _config.CnfLmbTag, _ => _config.CnfTag,
        };
        return File.Exists(exe) || (!string.IsNullOrEmpty(tag) && Directory.Exists(folder));
    }

    /// <summary>
    /// Gimzzy's start: its options.ini, its bin\extra-env.txt (the player's) or else the release's
    /// extra-env.defaults.txt, and whether its keyboard bindings and MFG Unlocker are there (CnfService.PlanGimzzyStart).
    /// </summary>
    private CnfService.CnfStart GimzzyStart(string folder, string? gameExe, bool seriesS)
    {
        static string? Read(string path) => File.Exists(path) ? File.ReadAllText(path) : null;
        var bin = Path.Combine(folder, "bin");
        var extra = Read(Path.Combine(bin, "extra-env.txt")) ?? Read(Path.Combine(bin, "extra-env.defaults.txt"));
        return CnfService.PlanGimzzyStart(Read(Path.Combine(folder, "options.ini")) ?? "", extra, Win(folder), Win(gameExe), seriesS,
            CnfResolution, CnfWatchdogOff, coreUltra: CpuIsCoreUltra(),
            hasBindings: File.Exists(Path.Combine(bin, "bindings.ini")), hasMfg: File.Exists(Path.Combine(bin, "mfg", "MFGUnlocker.dll")),
            performance: _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey), switches: CnfRunnerSwitches);
    }

    /// <summary>An Intel Core Ultra (Arrow Lake / Meteor Lake) CPU, from /proc/cpuinfo on Linux. Never throws.</summary>
    private static bool CpuIsCoreUltra()
    {
        try
        {
            if (OperatingSystem.IsLinux())
                return File.ReadLines("/proc/cpuinfo").Any(l => l.StartsWith("model name", StringComparison.Ordinal) && l.Contains("Core(TM) Ultra"));
            return (Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "").Contains("Ultra");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>Larp Based > VODKA > VODKA Launcher: the VODKA page (its own launcher and its runtimes).</summary>

    private void ApplyLarpBasedArt()
    {
        if (_larpArtApplied || CnfHero == null || CoverArt.Value is not { } cover) return;
        _larpArtApplied = true;

        foreach (var (runner, art) in new[] { (CnfRunner.Vodka, CnfCardVodkaArt), (CnfRunner.VodkaRdna, CnfCardVodkaRdnaArt), (CnfRunner.Community, CnfCardCommunityArt),
                     (CnfRunner.MiniXs, CnfCardMiniXsArt), (CnfRunner.Gimzzy, CnfCardGimzzyArt), (CnfRunner.Bogdy, CnfCardBogdyArt), (CnfRunner.Lmb, CnfCardLmbArt), (CnfRunner.Original, CnfCardOriginalArt) })
        {
            var (x, y, side) = Portraits[runner];
            var w = cover.Size.Width;
            var h = cover.Size.Height;
            art.Child = null;
            art.Background = new ImageBrush(cover)
            {
                SourceRect = new RelativeRect((x - side / 2) / 1672 * w, (y - side / 2) / 941 * h, side / 1672 * w, side / 941 * h, RelativeUnit.Absolute),
                Stretch = Stretch.UniformToFill,
            };
        }

        CnfHeroArt.Background = HeroPortrait(cover, Portraits[CnfActive]);
        CnfHeroArt.OpacityMask = _larpFeather = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Colors.Transparent, 0),
                new GradientStop(Color.FromArgb(0x59, 0, 0, 0), ArtFeather / 2),
                new GradientStop(Colors.Black, ArtFeather),
            },
        };
        CnfHeroArt.IsVisible = true;
        CnfHero.SizeChanged += (_, _) => PlaceLarpArt(cover);
        PlaceLarpArt(cover);
    }

    /// <summary>The banner shows the open runner's own picture: the part of the cover art its small icon shows, larger.</summary>
    private void ShowLarpHeroPortrait()
    {
        if (!_larpArtApplied || CoverArt.Value is not { } cover || !Portraits.TryGetValue(CnfActive, out var at)) return;
        CnfHeroArt.Background = HeroPortrait(cover, at);
    }

    /// <summary>
    /// A wide crop of the cover around a subject, for a banner (about 16:9, the shape the banner gives the art). The crop
    /// is 1.15 times the icon's square in height, kept inside the picture.
    /// </summary>
    internal static ImageBrush HeroPortrait(Bitmap cover, (double X, double Y, double Side) at)
    {
        double w = cover.Size.Width, h = cover.Size.Height;
        var cropH = Math.Min(941, at.Side * 1.15);
        var cropW = Math.Min(1672, cropH * 16 / 9);
        var left = Math.Clamp(at.X - cropW / 2, 0, 1672 - cropW);
        var top = Math.Clamp(at.Y - cropH / 2, 0, 941 - cropH);
        return new ImageBrush(cover)
        {
            SourceRect = new RelativeRect(left / 1672 * w, top / 941 * h, cropW / 1672 * w, cropH / 941 * h, RelativeUnit.Absolute),
            Stretch = Stretch.UniformToFill,
        };
    }

    /// <summary>
    /// The picture at the banner's full height beside the text; a banner too narrow for both shows it only faintly
    /// behind the text, as upstream does.
    /// </summary>
    private void PlaceLarpArt(Bitmap cover)
    {
        double width = CnfHero.Bounds.Width, height = CnfHero.Bounds.Height;
        if (width <= 0 || height <= 0) return;
        var beside = width >= 760;
        var reference = Math.Max(CnfHero.MinHeight, 1);
        CnfHeroArt.Width = beside ? Math.Min(reference * cover.Size.Width / cover.Size.Height, width * 0.55) : width;
        CnfHeroArt.CornerRadius = beside ? new CornerRadius(0, 16, 16, 0) : new CornerRadius(16);
        CnfHeroArt.Opacity = beside ? 1 : 0.12;
        CnfHeroArt.OpacityMask = beside ? _larpFeather : null;
        CnfHeroText.MaxWidth = beside ? Math.Max(420, width - CnfHeroArt.Width * (1 - ArtFeather / 2) - 32) : Math.Max(0, width - 48);
    }
}
