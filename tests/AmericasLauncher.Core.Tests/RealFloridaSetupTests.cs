// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A Real Miami Suite ZIP (Real Brands VI and the others) installs as its own installer would, and only when every file
/// matches its SHA256SUMS.txt and the ZIP is one of the creator's GitHub releases.
/// </summary>
public sealed class RealFloridaSetupTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-realflorida-").FullName;
    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static string Sha(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    private const string Setup = """
        {"id":"Demo","title":"Demo Mod","version":"1.2.0","whole":false,"done":"Done.","radio":true,
         "parts":[{"id":"tex","name":"Pictures","needs":["vise-textures.asi"],"folders":["mods/textures/demo"],"files":[],"count":2,"bytes":4},
                  {"id":"names","name":"Names","names":true,"needs":["vise-luau.asi"],"folders":[],"files":["scripts/lib/demo_*.luau","scripts/demo.luau"],"count":2,"bytes":11}],
         "roots":["mods/textures/demo"],"old":["mods/OldDemo.asi"]}
        """;

    private static readonly Dictionary<string, string> Files = new()
    {
        ["bin/mods/textures/demo/a.dds"] = "aa",
        ["bin/mods/textures/demo/b.dds"] = "bb",
        ["bin/scripts/lib/demo_x.luau"] = "lib()",
        ["bin/scripts/demo.luau"] = "main()",
    };

    private string Zip(string? tamper = null, string setup = Setup, bool listSetup = true)
    {
        var path = Path.Combine(_root, "demo.zip");
        if (File.Exists(path)) File.Delete(path);
        var sums = string.Concat(Files.Select(f => $"{Sha(f.Value)}  {f.Key}\n"))
                   + (listSetup ? $"{Sha(setup)}  installer/setup.json\n" : "");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in Files.Append(new("installer/setup.json", setup)).Append(new("SHA256SUMS.txt", sums)))
            using (var w = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false)))
                w.Write(name == tamper ? "X" + text[1..] : text);   // same size: only the SHA-256 tells
        return path;
    }

    private string Runner()
    {
        var runner = Path.Combine(_root, "runner");
        Directory.CreateDirectory(Path.Combine(runner, "plugins"));
        File.WriteAllText(Path.Combine(runner, "vise_core.dll"), "x");
        foreach (var p in new[] { "vise-textures.asi", "vise-luau.asi" }) File.WriteAllText(Path.Combine(runner, "plugins", p), "x");
        return runner;
    }

    [Fact]
    public void A_package_installs_its_parts_with_the_main_script_last_and_records_its_version()
    {
        var zip = Zip();
        Assert.True(RealFloridaSetup.IsPackage(zip));
        var plan = RealFloridaSetup.Read(zip);
        Assert.Equal("scripts/demo.luau", plan.Items[^1].Target);

        var runner = Runner();
        Directory.CreateDirectory(Path.Combine(runner, "mods", "textures", "demo", "gone"));
        File.WriteAllText(Path.Combine(runner, "mods", "textures", "demo", "stale.dds"), "old");
        File.WriteAllText(Path.Combine(runner, "mods", "OldDemo.asi"), "old");
        File.WriteAllText(Path.Combine(runner, "scripts.keep"), "player's");
        var (files, _, notes) = RealFloridaSetup.Install(zip, plan, runner, null);

        Assert.Equal(4, files.Count);
        Assert.Equal("main()", File.ReadAllText(Path.Combine(runner, "scripts", "demo.luau")));
        Assert.False(File.Exists(Path.Combine(runner, "mods", "textures", "demo", "stale.dds")));   // an older version's
        Assert.False(Directory.Exists(Path.Combine(runner, "mods", "textures", "demo", "gone")));
        Assert.False(File.Exists(Path.Combine(runner, "mods", "OldDemo.asi")));
        Assert.True(File.Exists(Path.Combine(runner, "scripts.keep")));
        Assert.Contains("\"Demo\": \"1.2.0\"", File.ReadAllText(Path.Combine(runner, "real-florida-setup.json")));
        Assert.Contains("text_label_max_overrides = 4096", File.ReadAllText(Path.Combine(runner, "vise.ini")));
        Assert.Contains(notes, n => n.Contains("data/ttdb"));
    }

    [Fact]
    public void A_file_that_does_not_match_its_sha256_stops_the_install()
    {
        var zip = Zip(tamper: "bin/scripts/demo.luau");
        var plan = RealFloridaSetup.Read(zip);     // sizes are setup.json's, so only the hash can tell
        var e = Assert.Throws<InvalidDataException>(() => RealFloridaSetup.Install(zip, plan, Runner(), null));
        Assert.Contains("SHA256SUMS.txt", e.Message);
    }

    [Fact]
    public void A_changed_setup_or_a_missing_file_is_refused_before_anything_is_copied()
    {
        Assert.Contains("setup.json", Assert.Throws<InvalidDataException>(() => RealFloridaSetup.Read(Zip(listSetup: false))).Message);
        var extra = Setup.Replace("\"count\":2,\"bytes\":4", "\"count\":3,\"bytes\":4");
        Assert.Contains("not complete", Assert.Throws<InvalidDataException>(() => RealFloridaSetup.Read(Zip(setup: extra))).Message);
    }

    [Theory]
    [InlineData("mods/textures/demo", true)]
    [InlineData("scripts/lib/x.luau", true)]
    [InlineData("mods", false)]
    [InlineData("../mods/x", false)]
    [InlineData("mods/../../etc", false)]
    [InlineData("plugins/x.asi", false)]
    [InlineData("C:/Windows/x", false)]
    public void It_writes_only_below_mods_and_scripts(string path, bool allowed)
    {
        if (allowed) RealFloridaSetup.Own(path);
        else Assert.Throws<InvalidDataException>(() => RealFloridaSetup.Own(path));
    }

    private static string Releases(string uploader, string digest) =>
        "[{\"tag_name\":\"v1.3.0\",\"draft\":false,\"prerelease\":false,\"assets\":[{\"name\":\"Demo-v1.3.0.zip\",\"digest\":\"sha256:" + new string('1', 64)
        + "\",\"uploader\":{\"login\":\"Maker\"}}]},"
        + "{\"tag_name\":\"v1.2.0\",\"draft\":false,\"prerelease\":false,\"assets\":[{\"name\":\"Demo-v1.2.0.zip\",\"digest\":\"sha256:" + digest
        + "\",\"uploader\":{\"login\":\"" + uploader + "\"}}]}]";

    [Fact]
    public void The_zip_counts_as_the_creators_only_when_it_is_their_upload()
    {
        var sha = new string('a', 64);
        var ok = RealFloridaSetup.Judge(Releases("Maker", sha), "Maker/Demo", sha);
        Assert.True(ok.Matches);
        Assert.Equal(("v1.2.0", "v1.3.0"), (ok.Tag, ok.Newest));

        Assert.False(RealFloridaSetup.Judge(Releases("Someone", sha), "Maker/Demo", sha).Matches);       // uploaded by another account
        Assert.False(RealFloridaSetup.Judge(Releases("Maker", sha), "Maker/Demo", new string('b', 64)).Matches);  // not one of theirs
    }

    [Fact]
    public void Vise_names_are_raised_but_a_larger_value_and_other_lines_stay()
    {
        var ini = Path.Combine(_root, "vise.ini");
        File.WriteAllText(ini, "[vise]\r\nenabled = 1\r\ntext_label_max_overrides = 8192\r\n\r\n[other]\r\nx = 1\r\n");
        Assert.True(RealFloridaSetup.SetViseNames(ini));
        var text = File.ReadAllText(ini);
        Assert.Contains("text_label_max_overrides = 8192", text);
        Assert.Contains("text_label_store_kib = 2048\r\n", text);
        Assert.Contains("[other]\r\nx = 1", text);
        Assert.False(RealFloridaSetup.SetViseNames(ini));
    }
}
