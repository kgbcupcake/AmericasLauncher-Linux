// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

/// <summary>
/// The runner and game output with its terminal colours. One selectable text block in a scroll view: each line is a
/// row of <see cref="Run"/>s and a line break. Old lines are dropped so the box never grows without limit.
/// </summary>
public sealed class AnsiLogBox : UserControl
{
    private const int MaxChars = 200_000;
    private const int MaxLines = 2_500;
    private readonly Queue<(int Length, int Inlines)> _lines = new();
    private readonly Dictionary<(Rgb Color, byte Alpha), IBrush> _brushes = new();
    private readonly SelectableTextBlock _text;
    private readonly ScrollViewer _scroll;
    private int _charCount;

    public AnsiLogBox()
    {
        _text = new SelectableTextBlock { TextWrapping = TextWrapping.Wrap, Inlines = new InlineCollection() };
        _scroll = new ScrollViewer
        {
            Content = _text,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        Content = _scroll;
    }

    internal void AppendLines(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return;
        var inlines = _text.Inlines!;
        var atEnd = _scroll.Offset.Y >= _scroll.Extent.Height - _scroll.Viewport.Height - 4;

        var added = new List<Inline>();
        foreach (var line in lines)
        {
            var segments = TerminalText.Segments(line).ToArray();
            var total = segments.Sum(segment => segment.Text.Length);
            var clipped = Math.Max(0, total - MaxChars / 2 + 1);
            var skip = clipped;
            var count = 0;
            foreach (var segment in segments)
            {
                if (skip >= segment.Text.Length)
                {
                    skip -= segment.Text.Length;
                    continue;
                }
                added.Add(CreateRun(segment.Text[skip..], segment.Style));
                count++;
                skip = 0;
            }
            added.Add(new LineBreak());
            count++;

            var length = total - clipped + 1;
            _lines.Enqueue((length, count));
            _charCount += length;
        }
        inlines.AddRange(added);

        if (_charCount > MaxChars || _lines.Count > MaxLines)
        {
            var remove = 0;
            while (_charCount > MaxChars / 2 || _lines.Count > MaxLines * 4 / 5)
            {
                var (length, count) = _lines.Dequeue();
                _charCount -= length;
                remove += count;
            }
            inlines.RemoveRange(0, Math.Min(remove, inlines.Count));
        }

        // Follow the output, unless the user scrolled up or is selecting text to copy.
        if (atEnd && _text.SelectionStart == _text.SelectionEnd) _scroll.ScrollToEnd();
    }

    private Run CreateRun(string text, TerminalText.Style style)
    {
        var run = new Run(text);
        var foreground = style.Foreground;
        byte alpha = 255;
        if (style.Dim)
        {
            foreground ??= (Foreground as ISolidColorBrush)?.Color is { } c ? new Rgb(c.R, c.G, c.B) : new Rgb(211, 211, 211);
            alpha = 160;
        }
        if (foreground is { } fg) run.Foreground = GetBrush(fg, alpha);
        if (style.Background is { } bg) run.Background = GetBrush(bg, 255);
        if (style.Bold) run.FontWeight = FontWeight.Bold;
        if (style.Italic) run.FontStyle = FontStyle.Italic;
        if (style.Underline) run.TextDecorations = TextDecorations.Underline;
        return run;
    }

    private IBrush GetBrush(Rgb color, byte alpha)
    {
        if (_brushes.TryGetValue((color, alpha), out var existing)) return existing;
        var brush = new ImmutableSolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B));
        if (_brushes.Count < 512) _brushes[(color, alpha)] = brush;
        return brush;
    }
}
