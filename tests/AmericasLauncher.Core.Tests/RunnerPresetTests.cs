// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Core.Tests;

/// <summary>The preset cards of a Larp Based runner's page: what each sets, and when a runner still shows the card it was given.</summary>
public sealed class RunnerPresetTests
{
    private static RunnerPreset P(string id) => RunnerPreset.Find(id)!;

    /// <summary>The choices a runner has right after the preset was applied (null targets are removed).</summary>
    private static Dictionary<string, bool> Applied(RunnerPreset p, long? mib, bool performance, Dictionary<string, bool>? before = null)
    {
        var choices = new Dictionary<string, bool>(before ?? new());
        foreach (var (key, on) in p.VodkaTargets(mib, performance))
            if (on is { } v) choices[key] = v; else choices.Remove(key);
        return choices;
    }

    [Theory]
    [InlineData(4096L, "s", false, "low-vram")]
    [InlineData(8192L, "s", false, "low-vram")]
    [InlineData(12288L, "x", true, "rtx3080-10gb")]
    [InlineData(null, "x", true, "rtx3080-10gb")]
    public void Balanced_follows_the_cards_memory(long? mib, string console, bool rayTracing, string profile)
    {
        Assert.Equal(console, P("balanced").ConsoleFor(mib));
        Assert.Equal(rayTracing, P("balanced").RayTracingFor(mib));
        Assert.Equal(profile, P("balanced").ProfileFor(mib).Id);
    }

    [Fact]
    public void Quality_and_performance_ignore_the_card()
    {
        Assert.Equal("x", P("quality").ConsoleFor(4096));
        Assert.Equal("smooth", P("quality").ProfileFor(4096).Id);
        Assert.Equal("s", P("performance").ConsoleFor(24576));
        Assert.False(P("performance").RayTracingFor(24576));
    }

    [Fact]
    public void Performance_turns_effects_off_and_never_touches_processor_or_fixes()
    {
        var targets = P("performance").VodkaTargets(null, performanceOptions: true);
        Assert.False(targets["LARP_DEPTH_OF_FIELD"]);
        Assert.False(targets["LARP_HEAT_HAZE"]);
        Assert.True(targets["LARP_LAZY_PIPELINES"]);
        Assert.DoesNotContain("LARP_BG_ECORES", targets.Keys);
        Assert.DoesNotContain("LARP_WEATHER_FIX", targets.Keys);
        Assert.DoesNotContain("LARP_VIGNETTE", targets.Keys);
        Assert.Null(P("quality").VodkaTargets(null, true)["LARP_DEPTH_OF_FIELD"]);
    }

    [Fact]
    public void Vodka_rdna_only_gets_ray_tracing() =>
        Assert.Equal(["LARP_RT"], P("performance").VodkaTargets(null, performanceOptions: false).Keys);

    [Fact]
    public void A_vodka_runner_matches_until_a_preset_switch_changes()
    {
        var p = P("performance");
        var choices = Applied(p, null, true, new() { ["LARP_BG_ECORES"] = false, ["LARP_VSYNC"] = true });
        Assert.Equal("performance", RunnerPreset.Matching("performance", "s", "1920x1080", null, choices, true, true)?.Id);
        choices["LARP_BG_ECORES"] = true;   // not the preset's: still matches
        Assert.NotNull(RunnerPreset.Matching("performance", "s", "1920x1080", null, choices, true, true));
        choices["LARP_HEAT_HAZE"] = true;   // the preset's: Custom
        Assert.Null(RunnerPreset.Matching("performance", "s", "1920x1080", null, choices, true, true));
    }

    [Fact]
    public void A_runner_matches_its_preset_until_console_or_resolution_changes()
    {
        Assert.Equal("performance", RunnerPreset.Matching("performance", "s", "1920x1080", null)?.Id);
        Assert.Null(RunnerPreset.Matching("performance", "s", "2560x1440", null));
        Assert.Null(RunnerPreset.Matching("performance", "x", "1920x1080", null));
        Assert.Equal("performance", RunnerPreset.Matching("performance", "s", null, null)?.Id);
    }

    [Fact]
    public void No_preset_chosen_is_custom() =>
        Assert.Null(RunnerPreset.Matching(null, "x", "default", null));

    [Fact]
    public void The_card_describes_only_what_the_runner_has()
    {
        Assert.Equal("Series S", P("performance").Subtitle(null, hasResolution: false, hasRayTracing: false));
        Assert.Equal("Series S · no ray tracing · 1920x1080", P("performance").Subtitle(null, true, true));
        Assert.Equal("Series X for your 10 GB card · ray tracing", P("balanced").Subtitle(10240, false, true));
        Assert.Single(P("quality").Describe(null, false, false, false));
        Assert.Equal(5, P("quality").Describe(null, true, true, true).Count());
    }
}
