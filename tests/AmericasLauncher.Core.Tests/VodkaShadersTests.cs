// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>VODKA's replacement shaders for Vodka-RDNA, taken from VODKA's own release zip as its get-runtimes.ps1 does.</summary>
public sealed class VodkaShadersTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("vodka-shaders-test-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Zip(params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(_root, "vodka-win64.zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries)
            using (var writer = new StreamWriter(zip.CreateEntry(name).Open())) writer.Write(text);
        return path;
    }

    [Fact]
    public void The_zips_sha_is_read_from_sha256sums()
    {
        var sha = new string('A', 64);
        var sums = $"# VODKA v0.7.5\n{new string('b', 64)}  VODKA-Setup.exe\n{sha} *vodka-win64.zip\n";
        Assert.Equal(new string('a', 64), VodkaShaders.ShaFor(sums, "vodka-win64.zip"));
        Assert.Null(VodkaShaders.ShaFor(sums, "vodka-rdna-win64.zip"));
        Assert.Null(VodkaShaders.ShaFor("not-a-hash  vodka-win64.zip", "vodka-win64.zip"));
    }

    [Fact]
    public void Only_plain_files_under_shader_replace_are_taken()
    {
        var zip = Zip(("vodka.exe", "exe"), ("shader-replace/a1b2.dxil", "one"), ("shader-replace/notes.txt", "two"),
            ("shader-replace/sub/c.dxil", "nested"), ("shader-replace/../escape.dxil", "out"), ("shader-replace/.hidden", "h"));
        var target = Path.Combine(_root, "rdna", VodkaShaders.Folder);

        var files = VodkaShaders.Extract(zip, target);

        Assert.Equal(new[] { "a1b2.dxil", "notes.txt" }, files.Keys.Order(StringComparer.Ordinal).ToArray());
        Assert.Equal(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("one"))).ToLowerInvariant(), files["a1b2.dxil"]);
        Assert.False(File.Exists(Path.Combine(_root, "rdna", "escape.dxil")));
        Assert.Equal(new[] { "a1b2.dxil", "notes.txt" },
            Directory.EnumerateFileSystemEntries(target).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray());
        Assert.True(VodkaShaders.Present(Path.Combine(_root, "rdna")));
    }

    [Fact]
    public void A_zip_without_shaders_is_refused()
    {
        var zip = Zip(("vodka.exe", "exe"), ("shader-replace/readme.txt", "no dxil"));
        Assert.Throws<InvalidDataException>(() => VodkaShaders.Extract(zip, Path.Combine(_root, "t")));
        Assert.False(VodkaShaders.Present(Path.Combine(_root, "nothing")));
    }

    [Fact]
    public void The_manifest_matches_only_the_same_release_with_every_file_intact()
    {
        var target = Path.Combine(_root, VodkaShaders.Folder);
        var files = VodkaShaders.Extract(Zip(("shader-replace/a.dxil", "one")), target);
        var manifest = Path.Combine(_root, VodkaShaders.ManifestFile);
        var archive = new string('c', 64);
        File.WriteAllText(manifest, JsonSerializer.Serialize(new { tag = "v0.7.5", archiveSha256 = archive, files }));

        Assert.True(VodkaShaders.ManifestMatches(manifest, "v0.7.5", archive, target));
        Assert.False(VodkaShaders.ManifestMatches(manifest, "v0.7.6", archive, target));
        Assert.False(VodkaShaders.ManifestMatches(manifest, "v0.7.5", new string('d', 64), target));
        File.WriteAllText(Path.Combine(target, "a.dxil"), "changed");
        Assert.False(VodkaShaders.ManifestMatches(manifest, "v0.7.5", archive, target));
        Assert.False(VodkaShaders.ManifestMatches(Path.Combine(_root, "none.json"), "v0.7.5", archive, target));
    }
}
