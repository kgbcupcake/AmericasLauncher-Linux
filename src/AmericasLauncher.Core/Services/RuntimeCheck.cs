using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace AmericasLauncher.Services;

/// <summary>
/// Runtime files of a runner (Data\runtimes.json, built into the exe): each file's path inside the runner's
/// folder and the SHA-256 of the exact version the runner needs. A file counts as downloaded only when it exists
/// and its SHA-256 matches; a different version with the same name does not count.
/// </summary>
public static class RuntimeCheck
{
    /// <summary>One file. Component is the runtime it belongs to (DLSS, Streamline, FSR, XeSS, ...), also the Vodka download key.</summary>
    public sealed record RuntimeFile(string Component, string Path, string Sha256);
    public sealed record RuntimeSet(string Runner, List<RuntimeFile> Files);
    /// <summary>The manifest from the exe; empty when it cannot be read.</summary>
    public static Dictionary<string, RuntimeSet> Manifest()
    {
        try
        {
            using var stream = typeof(RuntimeCheck).Assembly.GetManifestResourceStream("Data/runtimes.json");
            if (stream == null) return new();
            var list = JsonSerializer.Deserialize<List<RuntimeSet>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return (list ?? new()).ToDictionary(s => s.Runner, StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception e) when (e is IOException or JsonException or NotSupportedException) { return new(); }
    }
}
