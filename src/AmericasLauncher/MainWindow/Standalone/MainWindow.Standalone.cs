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
/// The FoxHound page, laid out as Larp Based: a "Standalone" list on the left, and on the right a banner with the cover
/// art, a state pill and the runner's buttons.
/// </summary>
public partial class MainWindow
{
    // Subjects of the cover collage for the list's pictures, in the pixels of the 1672x941 collage (as Portraits).
    // The speedboat and flamingo: the game screen's picture, and that of a mod made for Darner.
    private static readonly (double X, double Y, double Side) BoatPortrait = (1000, 185, 300);
    private static readonly (double X, double Y, double Side) FoxHoundPortrait = (165, 215, 300);  // the helicopter

    private bool _standaloneArtApplied;

    internal void StandaloneFoxHound_Tapped(object? sender, TappedEventArgs e) => FoxHoundNavButton.IsChecked = true;

    /// <summary>The cover art in both banners and the pictures in both lists, once.</summary>
    private void ApplyStandaloneArt()
    {
        if (_standaloneArtApplied || FoxHoundView == null || CoverArt.Value is not { } cover) return;
        _standaloneArtApplied = true;
        if (FoxHoundView.FindControl<Border>("StandaloneFoxHoundArt") is { } fox) PortraitInto(fox, cover, FoxHoundPortrait);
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

    /// <summary>The banner's pill and the list's dot (green: installed).</summary>
    private void UpdateStandaloneState()
    {
        if (FoxHoundView == null) return;
        ApplyStandaloneArt();
        SetStandalonePill(FoxHoundView.FoxHoundStateDot, FoxHoundView.FoxHoundStateText, FoxHoundInstalled, false, _foxBusy);
        if (FoxHoundView.FindControl<Ellipse>("StandaloneFoxHoundDot") is { } f) f.Fill = ThemeBrush(FoxHoundInstalled ? "OnlineBrush" : "MutedBrush");
    }

    /// <summary>The tag of a combo box's chosen item, or "".</summary>
    private static string SelectedTag(ComboBox box) => (box.SelectedItem as ComboBoxItem)?.Tag as string ?? "";

    /// <summary>Chooses the item whose tag is <paramref name="tag"/>, else the one of <paramref name="fallback"/>.</summary>
    private static void SelectTag(ComboBox box, string tag, string fallback)
    {
        foreach (var o in box.Items)
            if (o is ComboBoxItem it && string.Equals(it.Tag as string, tag, StringComparison.Ordinal))
            {
                box.SelectedItem = it;
                return;
            }
        if (tag != fallback) SelectTag(box, fallback, fallback);
    }
}
