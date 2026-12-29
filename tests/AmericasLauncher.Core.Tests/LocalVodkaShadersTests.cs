// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// #693: a VODKA built with cargo into target\release has its replacement shaders in target\shader-replace, which VODKA
/// itself does not look in (beside the exe, and two levels above it). The launcher points LARP_SHADER_REPLACE there.
/// </summary>
public sealed class LocalVodkaShadersTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("vodka-shaders-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Release(params string[] parts)
    {
        var dir = Path.Combine([_root, .. parts]);
        Directory.CreateDirectory(dir);
        return dir;
    }

    private void Shaders(string dir)
    {
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "0001.compute.dxil"), "dxil");
    }

    private Dictionary<string, string?> Run(string workDir)
    {
        var env = new Dictionary<string, string?>();
        LaunchService.UseLocalVodkaShaders(workDir, env, _ => { }, path => "Z:" + path.Replace('/', '\\'));
        return env;
    }

    [Fact]
    public void A_target_release_build_gets_the_shaders_next_to_target_as_a_runner_path()
    {
        var workDir = Release("vodka", "target", "release");
        var shaders = Path.Combine(_root, "vodka", "target", "shader-replace");
        Shaders(shaders);
        Assert.Equal("Z:" + shaders.Replace('/', '\\'), Run(workDir)["LARP_SHADER_REPLACE"]);
    }

    [Fact]
    public void Nothing_is_set_when_vodka_finds_the_shaders_itself_or_there_are_none()
    {
        var beside = Release("a", "target", "release");
        Shaders(Path.Combine(_root, "a", "target", "shader-replace"));
        Shaders(Path.Combine(beside, "shader-replace"));
        Assert.Empty(Run(beside));                                        // a folder beside the exe wins

        Assert.Empty(Run(Release("b", "target", "release")));             // no shader-replace at all
        Directory.CreateDirectory(Path.Combine(_root, "c", "target", "shader-replace"));
        Assert.Empty(Run(Release("c", "target", "release")));             // a folder without shaders

        // cargo-xwin: target\x86_64-pc-windows-msvc\release, two levels below target: VODKA finds target\shader-replace.
        Shaders(Path.Combine(_root, "d", "target", "shader-replace"));
        Assert.Empty(Run(Release("d", "target", "x86_64-pc-windows-msvc", "release")));
    }

    [Fact]
    public void The_players_own_setting_is_kept()
    {
        var workDir = Release("e", "target", "release");
        Shaders(Path.Combine(_root, "e", "target", "shader-replace"));
        var env = new Dictionary<string, string?> { ["LARP_SHADER_REPLACE"] = "mine" };
        LaunchService.UseLocalVodkaShaders(workDir, env, _ => { }, p => p);
        Assert.Equal("mine", env["LARP_SHADER_REPLACE"]);
    }
}
