// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace AmericasLauncher.Controls;

/// <summary>
/// The slow Vice City sunset glow behind every page: pink, orange and purple light drifting (after Marie's HQ's ambient background). Never takes a click, and
/// stops drawing while the window is minimized, or while Paused (a game runs and the launcher is not in front).
/// </summary>
public sealed class AmbientBackground : Control
{
    private static readonly Color Teal = Color.Parse("#54CFC5");
    private static readonly Color Orange = Color.Parse("#FFB183");
    private static readonly Color Lavender = Color.Parse("#8E9FC8");

    private const double Strength = 0.30;   // 0..1: how strong the lights are
    private const double Speed = 0.35;      // how fast they drift

    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly DispatcherTimer _timer;
    private Window? _window;

    private static bool _paused;
    private static event Action? PausedChanged;

    /// <summary>True while a game is played: every glow keeps its last frame and draws nothing new (MainWindow.Quiet).</summary>
    public static bool Paused
    {
        get => _paused;
        set
        {
            if (_paused == value) return;
            _paused = value;
            PausedChanged?.Invoke();
        }
    }

    public AmbientBackground()
    {
        IsHitTestVisible = false;
        _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(60), DispatcherPriority.Background, (_, _) => InvalidateVisual());
        AttachedToVisualTree += (_, _) =>
        {
            _window = TopLevel.GetTopLevel(this) as Window;
            if (_window != null) _window.PropertyChanged += OnWindowChanged;
            PausedChanged += UpdateTimer;
            UpdateTimer();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            if (_window != null) _window.PropertyChanged -= OnWindowChanged;
            PausedChanged -= UpdateTimer;
            _window = null;
            _timer.Stop();
        };
    }

    private void OnWindowChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Window.WindowStateProperty) UpdateTimer();
    }

    private void UpdateTimer()
    {
        if (_window is { WindowState: not WindowState.Minimized } && !Paused) _timer.Start();
        else _timer.Stop();
    }

    public override void Render(DrawingContext context)
    {
        var rect = new Rect(Bounds.Size);
        var t = _clock.Elapsed.TotalSeconds * Speed;
        Radial(context, rect, Teal, 0.22 + 0.18 * Math.Sin(t * 0.31), 0.18 + 0.14 * Math.Cos(t * 0.23), 0.70, 0.30);
        Radial(context, rect, Orange, 0.80 + 0.15 * Math.Cos(t * 0.27), 0.78 + 0.15 * Math.Sin(t * 0.19), 0.75, 0.26);
        Radial(context, rect, Lavender, 0.5 + 0.28 * Math.Sin(t * 0.17 + 2), 0.5 + 0.22 * Math.Cos(t * 0.21 + 1), 0.55, 0.12);
    }

    private static void Radial(DrawingContext context, Rect rect, Color color, double x, double y, double radius, double alpha)
    {
        var center = new RelativePoint(x, y, RelativeUnit.Relative);
        context.DrawRectangle(new RadialGradientBrush
        {
            Center = center,
            GradientOrigin = center,
            // The obsolete Radius was always relative; RadiusX/RadiusY in relative units are the same circle.
            RadiusX = new RelativeScalar(radius, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(radius, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Faded(color, alpha), 0), new GradientStop(Faded(color, 0), 1) },
        }, null, rect);
    }

    private static Color Faded(Color color, double alpha) =>
        Color.FromArgb((byte)Math.Clamp(alpha * Strength * 255, 0, 255), color.R, color.G, color.B);
}
