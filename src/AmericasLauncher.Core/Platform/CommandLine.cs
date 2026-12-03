// SPDX-License-Identifier: GPL-2.0-only
using System.Text;

namespace AmericasLauncher.Platform;

/// <summary>Splits a Windows command line into arguments the way Windows programs do (CommandLineToArgvW).</summary>
public static class CommandLine
{
    public static List<string> Split(string commandLine)
    {
        var args = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;
        var hasArg = false;
        var i = 0;
        while (i < commandLine.Length)
        {
            var c = commandLine[i];
            if (c == '\\')
            {
                var slashes = 0;
                while (i < commandLine.Length && commandLine[i] == '\\') { slashes++; i++; }
                if (i < commandLine.Length && commandLine[i] == '"')
                {
                    // 2n backslashes + quote: n backslashes and a quote mark; 2n+1: n backslashes and a literal quote.
                    current.Append('\\', slashes / 2);
                    if (slashes % 2 == 1) { current.Append('"'); i++; }
                }
                else
                {
                    current.Append('\\', slashes);
                }
                hasArg = true;
                continue;
            }
            if (c == '"')
            {
                if (inQuotes && i + 1 < commandLine.Length && commandLine[i + 1] == '"')
                {
                    current.Append('"');   // "" inside quotes is a literal quote
                    i += 2;
                    continue;
                }
                inQuotes = !inQuotes;
                hasArg = true;
                i++;
                continue;
            }
            if (!inQuotes && char.IsWhiteSpace(c))
            {
                if (hasArg) { args.Add(current.ToString()); current.Clear(); hasArg = false; }
                i++;
                continue;
            }
            current.Append(c);
            hasArg = true;
            i++;
        }
        if (hasArg) args.Add(current.ToString());
        return args;
    }

    /// <summary>Splits a Unix-style command ("cargo +stable build --release") on spaces, honouring simple quotes.</summary>
    public static List<string> SplitWords(string command)
    {
        var words = new List<string>();
        var current = new StringBuilder();
        char quote = '\0';
        var has = false;
        foreach (var c in command)
        {
            if (quote != '\0')
            {
                if (c == quote) quote = '\0'; else current.Append(c);
                continue;
            }
            if (c is '"' or '\'') { quote = c; has = true; continue; }
            if (char.IsWhiteSpace(c))
            {
                if (has) { words.Add(current.ToString()); current.Clear(); has = false; }
                continue;
            }
            current.Append(c);
            has = true;
        }
        if (has) words.Add(current.ToString());
        return words;
    }
}
