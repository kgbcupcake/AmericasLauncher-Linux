// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Only a plain Rust library is built from source; anything that would run project code on this PC is refused.</summary>
[Collection("Localizer")]   // the language is global: tests that switch it or read translated text run one at a time
public sealed class PortwatchSourceTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("al-pwsource-").FullName;
    public void Dispose() => Directory.Delete(_dir, recursive: true);

    // The Cargo.toml of a real source-only mod (storewatch-rs).
    private const string Storewatch = """
        [package]
        name = "storewatch"
        version = "0.2.0"
        edition = "2021"
        license = "Apache-2.0"

        [lib]
        name = "storewatch"
        path = "storewatch.rs"
        crate-type = ["cdylib", "rlib"]

        [profile.release]
        opt-level = "z"
        lto = true
        strip = "symbols"
        panic = "abort"
        """;

    private string Project(string cargo, params string[] files)
    {
        File.WriteAllText(Path.Combine(_dir, "Cargo.toml"), cargo);
        foreach (var f in files)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_dir, f))!);
            File.WriteAllText(Path.Combine(_dir, f), "x");
        }
        return _dir;
    }

    [Fact]
    public void A_plain_cdylib_is_built_and_named_after_its_library() =>
        Assert.Equal("storewatch", PortwatchSource.Check(Project(Storewatch, "storewatch.rs")));

    [Fact]
    public void The_package_name_is_used_when_the_library_has_none() =>
        Assert.Equal("vice_peds", PortwatchSource.Check(Project("[package]\nname = \"vice-peds\"\n[lib]\ncrate-type = [\"cdylib\"]\n")));

    [Theory]
    [InlineData("[package]\nname = \"a\"\n[lib]\ncrate-type = [\"cdylib\"]\n[dependencies]\nwindows = \"0.58\"\n", "dependencies")]
    [InlineData("[package]\nname = \"a\"\n[lib]\ncrate-type = [\"cdylib\"]\n[target.'cfg(windows)'.dependencies]\nwinapi = \"0.3\"\n", "dependencies")]
    [InlineData("[package]\nname = \"a\"\nbuild = \"gen.rs\"\n[lib]\ncrate-type = [\"cdylib\"]\n", "build script")]
    [InlineData("[package]\nname = \"a\"\n[lib]\nproc-macro = true\ncrate-type = [\"cdylib\"]\n", "proc macro")]
    [InlineData("[workspace]\nmembers = [\"a\"]\n", "workspace")]
    [InlineData("[package]\nname = \"a\"\n[lib]\ncrate-type = [\"rlib\"]\n", "cdylib")]
    [InlineData("[package]\nname = \"a\"\n", "cdylib")]
    public void Anything_that_runs_or_fetches_code_or_makes_no_dll_is_refused(string cargo, string reason)
    {
        var ex = Assert.Throws<InvalidDataException>(() => PortwatchSource.Check(Project(cargo)));
        Assert.Contains(reason, ex.Message);
    }

    [Fact]
    public void A_build_script_file_or_own_cargo_configuration_is_refused()
    {
        Assert.Contains("build.rs", Assert.Throws<InvalidDataException>(() => PortwatchSource.Check(Project(Storewatch, "build.rs"))).Message);
        File.Delete(Path.Combine(_dir, "build.rs"));
        Assert.Contains(".cargo", Assert.Throws<InvalidDataException>(() => PortwatchSource.Check(Project(Storewatch, ".cargo/config.toml"))).Message);
    }

    [Fact]
    public void The_project_is_found_inside_the_one_folder_an_archive_wraps_it_in()
    {
        Directory.CreateDirectory(Path.Combine(_dir, "storewatch-rs"));
        File.WriteAllText(Path.Combine(_dir, "storewatch-rs", "Cargo.toml"), Storewatch);
        Assert.Equal(Path.Combine(_dir, "storewatch-rs"), PortwatchSource.FindProject(_dir));
    }

    [Fact]
    public void A_project_in_another_language_says_only_rust_is_built()
    {
        Directory.CreateDirectory(Path.Combine(_dir, "mod"));
        File.WriteAllText(Path.Combine(_dir, "mod", "CMakeLists.txt"), "x");
        Assert.Contains("only Rust", Assert.Throws<InvalidDataException>(() => PortwatchSource.FindProject(_dir)).Message);
    }

    [Fact]
    public void A_source_folder_is_copied_without_build_output_or_git_data()
    {
        var from = Path.Combine(_dir, "mine");
        Directory.CreateDirectory(Path.Combine(from, "target", "release"));
        Directory.CreateDirectory(Path.Combine(from, ".git"));
        Directory.CreateDirectory(Path.Combine(from, "src"));
        File.WriteAllText(Path.Combine(from, "Cargo.toml"), Storewatch);
        File.WriteAllText(Path.Combine(from, "src", "lib.rs"), "x");
        File.WriteAllText(Path.Combine(from, "target", "release", "old.dll"), "x");
        File.WriteAllText(Path.Combine(from, ".git", "HEAD"), "x");

        var to = Path.Combine(_dir, "copy");
        PortwatchSource.CopyFolder(from, to, CancellationToken.None);

        Assert.True(File.Exists(Path.Combine(to, "Cargo.toml")));
        Assert.True(File.Exists(Path.Combine(to, "src", "lib.rs")));
        Assert.False(Directory.Exists(Path.Combine(to, "target")));
        Assert.False(Directory.Exists(Path.Combine(to, ".git")));
        Assert.True(File.Exists(Path.Combine(from, "target", "release", "old.dll")));   // the player's folder is untouched
    }

    [Fact]
    public void A_source_folder_with_a_link_is_refused()
    {
        var from = Path.Combine(_dir, "mine");
        Directory.CreateDirectory(from);
        File.WriteAllText(Path.Combine(from, "Cargo.toml"), Storewatch);
        File.CreateSymbolicLink(Path.Combine(from, "secret.rs"), "/etc/hostname");
        Assert.Throws<InvalidDataException>(() => PortwatchSource.CopyFolder(from, Path.Combine(_dir, "copy"), CancellationToken.None));
    }

    private static ZipArchive Zip(params string[] names)
    {
        var mem = new MemoryStream();
        using (var a = new ZipArchive(mem, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var n in names) using (var w = new StreamWriter(a.CreateEntry(n).Open())) w.Write("x");
        mem.Position = 0;
        return new ZipArchive(mem, ZipArchiveMode.Read);
    }

    [Fact]
    public void A_built_release_picked_to_build_is_named_as_such()
    {
        using var withSetup = Zip("Homestead-x64/Homestead.exe", "Homestead-x64/Player/homestead.dll", "Homestead-x64/Player/vi-inject.exe");
        Assert.Contains("Homestead.exe", PortwatchSource.NotSourceReason(withSetup));
        using var dllOnly = Zip("Mod/mods/Mod.dll");
        Assert.Contains("Install local mod", PortwatchSource.NotSourceReason(dllOnly));
        using var source = Zip("storewatch-rs/Cargo.toml", "storewatch-rs/storewatch.rs");
        Assert.Null(PortwatchSource.NotSourceReason(source));
    }

    [Fact]
    public void An_archive_that_writes_outside_its_folder_is_refused()
    {
        using var zip = new MemoryStream();
        using (var a = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            using (var w = new StreamWriter(a.CreateEntry("../escape.txt").Open())) w.Write("x");
        zip.Position = 0;
        Assert.Throws<InvalidDataException>(() => PortwatchSource.Extract(zip, Path.Combine(_dir, "src"), CancellationToken.None));
        Assert.False(File.Exists(Path.Combine(_dir, "escape.txt")));
    }
}
