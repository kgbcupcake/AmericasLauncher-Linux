// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Upstream v3.4.9 to v3.5.3: Larp More Better 0.8 and the annotated settings.ini.</summary>
public sealed class Upstream353Tests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("upstream353-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static JsonElement Release(params string[] names) => JsonDocument.Parse(
        "{\"tag_name\":\"v0.8.1\",\"assets\":[" + string.Join(",", names.Select(n =>
            $"{{\"name\":\"{n}\",\"size\":10,\"browser_download_url\":\"https://x/{n}\",\"digest\":\"sha256:AB\"}}")) + "]}").RootElement;

    [Fact]
    public void Lmb_takes_the_new_zip_and_not_the_dropin()
    {
        var (url, sha) = LmbPackage.Asset(Release("LarpMoreBetter-0.8.1-dropin-from-0.8.0.zip", "LarpMoreBetter-0.8.1.SHA256SUMS.txt", "LarpMoreBetter-0.8.1.zip"));
        Assert.Equal("https://x/LarpMoreBetter-0.8.1.zip", url);
        Assert.Equal("ab", sha);
        Assert.Equal("https://x/larp-more-better-v0.6.3-universal.zip", LmbPackage.Asset(Release("larp-more-better-v0.6.3-universal.zip")).Url);
    }

    [Fact]
    public void Lmb_passes_the_profile_only_when_it_changes()
    {
        Assert.Equal(["--play", "--hardware", "{\"gpu\":1}", "--profile", "Series X"], LmbPackage.PlayArguments(_root, "Series X", "{\"gpu\":1}"));
        LmbPackage.MarkProfileApplied(_root, "Series X");
        Assert.Equal(["--play"], LmbPackage.PlayArguments(_root, "Series X", null));
        Assert.Equal(["--play", "--profile", "PS5 Pro"], LmbPackage.PlayArguments(_root, "PS5 Pro", " "));
    }

    [Fact]
    public void Lmb_toml_keeps_other_lines_and_sets_its_keys_in_their_sections()
    {
        File.WriteAllLines(Path.Combine(_root, "lmb.toml"), ["# mine", "[meta]", "version = 2", "", "[graphics]", "preset = \"x\""]);
        LmbToml.WriteGameDir(_root, @"Z:\games\GTA VI");
        LmbToml.WriteAddon(_root, LmbToml.UltimateEdition, true);
        LmbToml.WriteAddon(_root, LmbToml.ViceCityPack, false);
        LmbToml.WriteAddon(_root, LmbToml.UltimateEdition, false);
        var lines = File.ReadAllLines(Path.Combine(_root, "lmb.toml"));
        Assert.Equal(["# mine", "[meta]", "version = 2", "", "game_dir = \"Z:\\\\games\\\\GTA VI\"", "[graphics]", "preset = \"x\"", "", "[addons]",
            "ultimate_edition = false", "vice_city_pack = false"], lines);
        Assert.False(LmbToml.Read(_root, LmbToml.UltimateEdition));
        LmbToml.WriteAddon(_root, LmbToml.ViceCityPack, true);
        Assert.True(LmbToml.Read(_root, LmbToml.ViceCityPack));
    }

    [Fact]
    public void Lmb_launcher_build_needs_both_exes()
    {
        Assert.False(LmbPackage.HasLauncher(_root));
        File.WriteAllText(Path.Combine(_root, "larp-launcher.exe"), "");
        Assert.False(LmbPackage.HasLauncher(_root));
        Directory.CreateDirectory(Path.Combine(_root, "bin"));
        File.WriteAllText(Path.Combine(_root, "bin", "larp.exe"), "");
        Assert.True(LmbPackage.HasLauncher(_root));
    }

    [Fact]
    public void A_described_value_makes_a_free_form_setting()
    {
        var row = Assert.Single(CnfIni.Rows("[layer]\n; Shader cache folder.\n; Values: default, a folder's path.\npipeline_cache_dir = default\n"));
        Assert.True(row.Setting!.FreeForm);
        Assert.Equal(["default"], row.Setting.Values.Select(v => v.Value));
        var choice = Assert.Single(CnfIni.Rows("[picture]\n; Sharpness.\n; Values: default, 0 to 2.\nsharp = 1\n"));
        Assert.False(choice.Setting!.FreeForm);
        Assert.Equal(["default", "0", "1", "2"], choice.Setting.Values.Select(v => v.Value));
    }
}
