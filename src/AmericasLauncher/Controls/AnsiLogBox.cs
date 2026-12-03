// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

/// <summary>
/// The runner and game output with its terminal colours. A virtualized list of lines: only the lines on screen are
/// laid out, so a runner that logs many lines a second (Darner) costs the launcher almost no CPU while a game runs.
/// Lines can be selected (click, Shift / Ctrl + click) and copied with Ctrl+C. Old lines are dropped past a limit.
/// </summary>
public sealed class AnsiLogBox : UserControl
{
    private const int MaxLines = 2_500;
    private const int MaxLineChars = 4_000;

    private sealed record Line(string Text, TerminalText.Segment[] Segments);

    private readonly AvaloniaList<Line> _lines = new();
    private readonly Dictionary<(Rgb Color, byte Alpha), IBrush> _brushes = new();
    private readonly ListBox _list;

    public AnsiLogBox()
    {
        _list = new ListBox
        {
            ItemsSource = _lines,
            SelectionMode = SelectionMode.Multiple,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            ItemTemplate = new FuncDataTemplate<Line>((line, _) => line == null ? new TextBlock() : MakeRow(line)),
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(_list, Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled);
        // Rows are plain text lines: no padding or minimum height of a list item.
        _list.Styles.Add(new Avalonia.Styling.Style(x => x.OfType<ListBoxItem>())
        {
            Setters =
            {
                new Avalonia.Styling.Setter(ListBoxItem.PaddingProperty, new Thickness(0)),
                new Avalonia.Styling.Setter(ListBoxItem.MinHeightProperty, 0d),
            }
        });
        _list.KeyDown += (_, e) =>
        {
            if (e.Key == Key.C && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { _ = CopySelectionAsync(); e.Handled = true; }
        };
        Content = _list;
    }

    internal void AppendLines(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return;
        var scroller = _list.Scroll;
        var atEnd = scroller == null || scroller.Offset.Y >= scroller.Extent.Height - scroller.Viewport.Height - 4;

        var added = new List<Line>(lines.Count);
        foreach (var raw in lines)
        {
            var text = raw.Length > MaxLineChars ? raw[..MaxLineChars] : raw;
            added.Add(new Line(text, TerminalText.Segments(text).ToArray()));
        }
        _lines.AddRange(added);
        if (_lines.Count > MaxLines)
            _lines.RemoveRange(0, _lines.Count - MaxLines * 4 / 5);

        // Follow the output, unless the user scrolled up or picked lines to copy.
        if (atEnd && (_list.SelectedItems?.Count ?? 0) == 0 && _lines.Count > 0)
            _list.ScrollIntoView(_lines.Count - 1);
    }

    private async Task CopySelectionAsync()
    {
        if (_list.SelectedItems is not { Count: > 0 } selected) return;
        var text = string.Join(Environment.NewLine,
            selected.OfType<Line>().OrderBy(l => _lines.IndexOf(l)).Select(l => TerminalText.StripControlSequences(l.Text)));
        if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(text);
    }

    private Control MakeRow(Line line)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap, Inlines = new InlineCollection() };
        foreach (var segment in line.Segments) block.Inlines!.Add(CreateRun(segment.Text, segment.Style));
        return block;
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
