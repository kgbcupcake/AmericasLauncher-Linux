// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class NvidiaAppProfileTests
{
    // The file as it was written by hand on the PC the fix was found on.
    private const string ByHand = """
        {
            "rules": [
                { "pattern": { "feature": "commname", "matches": "explorer.exe" }, "profile": "no-shader-cache-for-wine-helpers" },
                { "pattern": { "feature": "cmdline",  "matches": "explorer.exe" }, "profile": "no-shader-cache-for-wine-helpers" },
                { "pattern": { "feature": "commname", "matches": "xalia.exe" },    "profile": "no-shader-cache-for-wine-helpers" },
                { "pattern": { "feature": "cmdline",  "matches": "xalia.exe" },    "profile": "no-shader-cache-for-wine-helpers" }
            ],
            "profiles": [
                { "name": "no-shader-cache-for-wine-helpers", "settings": [ { "key": "GLShaderDiskCache", "value": false } ] }
            ]
        }
        """;

    [Fact]
    public void A_file_that_has_the_profile_for_both_helpers_needs_nothing()
    {
        Assert.True(NvidiaAppProfile.Covers(ByHand));
        Assert.Null(NvidiaAppProfile.With(ByHand));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{}")]
    public void No_file_or_an_empty_one_gets_the_rules_and_the_profile(string? before)
    {
        Assert.False(NvidiaAppProfile.Covers(before));
        var after = NvidiaAppProfile.With(before)!;
        Assert.True(NvidiaAppProfile.Covers(after));
        using var doc = JsonDocument.Parse(after);
        Assert.Equal(4, doc.RootElement.GetProperty("rules").GetArrayLength());
        Assert.Equal(1, doc.RootElement.GetProperty("profiles").GetArrayLength());
        Assert.Null(NvidiaAppProfile.With(after));   // a second time adds nothing
    }

    [Fact]
    public void What_the_user_has_in_the_file_stays()
    {
        const string own = """
            {
              // my own
              "rules": [ { "pattern": "mygame", "profile": "fast" },
                         { "pattern": { "feature": "commname", "matches": "explorer.exe" }, "profile": "no-shader-cache-for-wine-helpers" } ],
              "profiles": [ { "name": "fast", "settings": [ "GLThreadedOptimizations", true ] },
                            { "name": "no-shader-cache-for-wine-helpers", "settings": [ "GLShaderDiskCache", false ] } ],
            }
            """;
        Assert.False(NvidiaAppProfile.Covers(own));   // xalia.exe is missing
        var after = NvidiaAppProfile.With(own)!;
        Assert.True(NvidiaAppProfile.Covers(after));
        using var doc = JsonDocument.Parse(after);
        var rules = doc.RootElement.GetProperty("rules");
        Assert.Equal(4, rules.GetArrayLength());      // the two that were there, and two for xalia.exe
        Assert.Equal("mygame", rules[0].GetProperty("pattern").GetString());
        Assert.Equal(2, doc.RootElement.GetProperty("profiles").GetArrayLength());   // the profile that was there is used
    }

    [Fact]
    public void A_profile_of_that_name_that_does_something_else_is_left_alone()
    {
        const string taken = """{ "profiles": [ { "name": "no-shader-cache-for-wine-helpers", "settings": [ { "key": "GLShaderDiskCache", "value": true } ] } ] }""";
        var after = NvidiaAppProfile.With(taken)!;
        Assert.True(NvidiaAppProfile.Covers(after));
        Assert.Contains("americas-launcher-wine-helpers", after);
        using var doc = JsonDocument.Parse(after);
        Assert.True(doc.RootElement.GetProperty("profiles")[0].GetProperty("settings")[0].GetProperty("value").GetBoolean());
    }

    [Fact]
    public void A_file_that_is_not_JSON_is_not_touched()
    {
        Assert.Null(NvidiaAppProfile.Covers("rules = explorer.exe"));
        Assert.Null(NvidiaAppProfile.With("rules = explorer.exe"));
        Assert.Null(NvidiaAppProfile.Covers("[1, 2]"));
    }

    [Theory]
    [InlineData("Unable to read VR Path Registry from C:\\users\\steamuser\\AppData\\Local\\openvr\\openvrpaths.vrpath", true)]
    [InlineData("ProtonFixes[416280] WARN: Skipping fix execution. Execution conditions are not satisfied.", true)]
    [InlineData("\u001b[2mProtonFixes[1] WARN: Skipping upscaler setup. Execution conditions are not satisfied.\u001b[0m", true)]
    [InlineData("gamemodeauto: dlopen failed - libgamemode.so: cannot open shared object file: No such file or directory", true)]
    [InlineData("ProtonFixes[416280] ERROR: something broke", false)]
    [InlineData("darner.exe exited with code 3.", false)]
    [InlineData("0 shaders in the cache, file 1 of 56 (1 %, 0 % of bytes), 0 s", false)]
    [InlineData("", false)]
    public void Only_lines_known_to_be_harmless_are_left_out_of_the_log(string line, bool noise) =>
        Assert.Equal(noise, LogNoise.IsNoise(line));

    [Fact]
    public void The_check_says_what_the_file_lacks()
    {
        Assert.Equal(CheckState.Ok, LinuxPreflight.HelperProfile(true).State);
        var missing = LinuxPreflight.HelperProfile(false);
        Assert.Equal((CheckState.Warning, LinuxPreflight.FixHelperProfile, "Add the profile"), (missing.State, missing.FixId, missing.FixLabel));
        Assert.Null(LinuxPreflight.HelperProfile(null).FixId);
    }
}
