// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;


namespace AmericasLauncher.Services;

/// <summary>A 24-bit colour from the terminal output (the UI turns it into a brush).</summary>
public readonly record struct Rgb(byte R, byte G, byte B);

public static partial class TerminalText
{
    private static readonly Rgb[] Palette =
    [
        new Rgb(25, 27, 33), new Rgb(241, 76, 76), new Rgb(35, 209, 139), new Rgb(229, 206, 81),
        new Rgb(86, 156, 255), new Rgb(188, 63, 188), new Rgb(41, 184, 219), new Rgb(204, 204, 204),
        new Rgb(116, 124, 142), new Rgb(255, 113, 113), new Rgb(79, 232, 164), new Rgb(255, 226, 117),
        new Rgb(132, 181, 255), new Rgb(221, 121, 221), new Rgb(92, 225, 255), new Rgb(255, 255, 255)
    ];

    public readonly record struct Style(
        Rgb? Foreground = null, Rgb? Background = null,
        bool Bold = false, bool Dim = false, bool Italic = false, bool Underline = false);

    public readonly record struct Segment(string Text, Style Style);

    // CSI includes color, style, and cursor commands. Require a control prefix so ordinary brackets survive.
    [GeneratedRegex(@"(?:\x1B\[|\x9B)([0-?]*)([ -/]*)([@-~])")]
    private static partial Regex ControlSequence();

    public static string StripControlSequences(string text) => ControlSequence().Replace(text, "");

    public static IEnumerable<Segment> Segments(string text)
    {
        var style = new Style();
        var offset = 0;
        foreach (Match match in ControlSequence().Matches(text))
        {
            if (match.Index > offset)
                yield return new Segment(text[offset..match.Index], style);

            if (match.Groups[3].Value == "m" && match.Groups[2].Length == 0)
                style = ApplyStyle(style, match.Groups[1].Value);

            offset = match.Index + match.Length;
        }
        if (offset < text.Length)
            yield return new Segment(text[offset..], style);
    }

    private static Style ApplyStyle(Style style, string parameters)
    {
        var values = parameters.Split(';');
        for (var i = 0; i < values.Length; i++)
        {
            var code = ParseParameter(values[i]);
            if (code is 38 or 48)
            {
                if (ReadExtendedColor(values, ref i) is { } color)
                    style = code == 38 ? style with { Foreground = color } : style with { Background = color };
                continue;
            }

            style = code switch
            {
                0 => default,
                1 => style with { Bold = true },
                2 => style with { Dim = true },
                3 => style with { Italic = true },
                4 => style with { Underline = true },
                22 => style with { Bold = false, Dim = false },
                23 => style with { Italic = false },
                24 => style with { Underline = false },
                >= 30 and <= 37 => style with { Foreground = Palette[code - 30] },
                39 => style with { Foreground = null },
                >= 40 and <= 47 => style with { Background = Palette[code - 40] },
                49 => style with { Background = null },
                >= 90 and <= 97 => style with { Foreground = Palette[code - 90 + 8] },
                >= 100 and <= 107 => style with { Background = Palette[code - 100 + 8] },
                _ => style
            };
        }
        return style;
    }

    private static int ParseParameter(string value) => value.Length == 0 ? 0
        : int.TryParse(value, out var result) ? result : -1;

    private static Rgb? ReadExtendedColor(string[] values, ref int i)
    {
        if (++i >= values.Length) return null;

        var mode = ParseParameter(values[i]);
        if (mode == 5 && ++i < values.Length && byte.TryParse(values[i], out var index))
            return IndexedColor(index);

        if (mode == 2)
        {
            var start = i + 1;
            i = Math.Min(i + 3, values.Length - 1);
            if (i - start == 2 &&
                byte.TryParse(values[start], out var r) &&
                byte.TryParse(values[start + 1], out var g) &&
                byte.TryParse(values[start + 2], out var b))
                return new Rgb(r, g, b);
        }
        return null;
    }

    private static Rgb IndexedColor(byte index)
    {
        if (index < 16) return Palette[index];
        if (index >= 232)
        {
            var level = (byte)(8 + (index - 232) * 10);
            return new Rgb(level, level, level);
        }

        var cube = index - 16;
        static byte Level(int n) => (byte)(n == 0 ? 0 : 55 + 40 * n);
        return new Rgb(Level(cube / 36), Level(cube / 6 % 6), Level(cube % 6));
    }
}
