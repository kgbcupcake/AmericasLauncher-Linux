// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The Darner and FoxHound pages, laid out as Larp Based: the same "Standalone" list on the left of both (a tap on the
/// other runner opens its page), and on the right a banner with the cover art, a state pill and the runner's buttons.
/// </summary>
public partial class MainWindow
{
    // Subjects of the cover collage for the list's pictures, in the pixels of the 1672x941 collage (as Portraits).
    private static readonly (double X, double Y, double Side) DarnerPortrait = (1000, 185, 300);   // the speedboat and flamingo
    private static readonly (double X, double Y, double Side) FoxHoundPortrait = (165, 215, 300);  // the helicopter

    private bool _standaloneArtApplied;

    internal void StandaloneDarner_Tapped(object? sender, TappedEventArgs e) => NvidiaNavButton.IsChecked = true;

    internal void StandaloneFoxHound_Tapped(object? sender, TappedEventArgs e) => FoxHoundNavButton.IsChecked = true;

    internal void DarnerReleases_Click(object? sender, RoutedEventArgs e) =>
        Platforms.Current.OpenUrl($"{NvidiaSite}/{NvidiaRepo}/releases");

    /// <summary>The cover art in both banners and the pictures in both lists, once.</summary>
    private void ApplyStandaloneArt()
    {
        if (_standaloneArtApplied || NvidiaView == null || FoxHoundView == null || CoverArt.Value is not { } cover) return;
        _standaloneArtApplied = true;
        foreach (var page in new Control[] { NvidiaView, FoxHoundView })
        {
            if (page.FindControl<Border>("StandaloneDarnerArt") is { } darner) PortraitInto(darner, cover, DarnerPortrait);
            if (page.FindControl<Border>("StandaloneFoxHoundArt") is { } fox) PortraitInto(fox, cover, FoxHoundPortrait);
        }
        HeroArt(NvidiaView.DarnerHero, NvidiaView.DarnerHeroArt, NvidiaView.DarnerHeroText, cover, DarnerPortrait);
        HeroArt(FoxHoundView.FoxHoundHero, FoxHoundView.FoxHoundHeroArt, FoxHoundView.FoxHoundHeroText, cover, FoxHoundPortrait);
    }

    private static void PortraitInto(Border art, Bitmap cover, (double X, double Y, double Side) at)
    {
        var (x, y, side) = at;
        double w = cover.Size.Width, h = cover.Size.Height;
        art.Child = null;
        art.Background = new ImageBrush(cover)
        {
            SourceRect = new RelativeRect((x - side / 2) / 1672 * w, (y - side / 2) / 941 * h, side / 1672 * w, side / 941 * h, RelativeUnit.Absolute),
            Stretch = Stretch.UniformToFill,
        };
    }

    /// <summary>The runner's picture beside a banner's text, fading into it, as on Larp Based (PlaceLarpArt).</summary>
    private static void HeroArt(Border hero, Border art, Control text, Bitmap cover, (double X, double Y, double Side) portrait)
    {
        var feather = new LinearGradientBrush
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
        art.Background = HeroPortrait(cover, portrait);   // the runner's own picture, as in its icon
        art.IsVisible = true;
        void Place()
        {
            double width = hero.Bounds.Width, height = hero.Bounds.Height;
            if (width <= 0 || height <= 0) return;
            var beside = width >= 760;
            var reference = Math.Max(hero.MinHeight, 1);
            art.Width = beside ? Math.Min(reference * cover.Size.Width / cover.Size.Height, width * 0.55) : width;
            art.CornerRadius = beside ? new CornerRadius(0, 16, 16, 0) : new CornerRadius(16);
            art.Opacity = beside ? 1 : 0.12;
            art.OpacityMask = beside ? feather : null;
            text.MaxWidth = beside ? Math.Max(420, width - art.Width * (1 - ArtFeather / 2) - 32) : Math.Max(0, width - 48);
        }
        hero.SizeChanged += (_, _) => Place();
        Place();
    }

    /// <summary>The state pill of a banner: Running, Working, Installed or Not installed, in the colours of Larp Based.</summary>
    private void SetStandalonePill(Ellipse dot, TextBlock text, bool installed, bool running, bool busy)
    {
        var (label, brush) = running ? ("Running", "AccentBrush")
            : busy ? ("Working", "WarningBrush")
            : installed ? ("Installed", "OnlineBrush")
            : ("Not installed", "MutedBrush");
        dot.Fill = ThemeBrush(brush);
        text.Text = Localizer.T(label);
    }

    /// <summary>The banners' pills and the dots in both lists (green: installed).</summary>
    private void UpdateStandaloneState()
    {
        if (NvidiaView == null || FoxHoundView == null) return;
        ApplyStandaloneArt();
        SetStandalonePill(NvidiaView.DarnerStateDot, NvidiaView.DarnerStateText, NvidiaInstalled, _nvidiaRunning, _nvidiaBusy);
        SetStandalonePill(FoxHoundView.FoxHoundStateDot, FoxHoundView.FoxHoundStateText, FoxHoundInstalled, false, _foxBusy);
        foreach (var page in new Control[] { NvidiaView, FoxHoundView })
        {
            if (page.FindControl<Ellipse>("StandaloneDarnerDot") is { } d) d.Fill = ThemeBrush(NvidiaInstalled ? "OnlineBrush" : "MutedBrush");
            if (page.FindControl<Ellipse>("StandaloneFoxHoundDot") is { } f) f.Fill = ThemeBrush(FoxHoundInstalled ? "OnlineBrush" : "MutedBrush");
        }
    }
}
