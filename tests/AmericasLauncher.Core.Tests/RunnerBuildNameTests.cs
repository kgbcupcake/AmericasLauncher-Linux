// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The texts are what lies around the build name in real darner.exe files: nothing marks where it ends.</summary>
public sealed class RunnerBuildNameTests
{
    [Fact]
    public void A_release_tag_is_read_without_the_text_that_follows_it() =>
        Assert.Equal("v2026.12.02.03", RunnerBuildName.DetectIn("DARNER_ADVISOR_FIRSTv2026.12.02.03-playtestadvisor-shownthe performance", []));

    [Fact]
    public void A_build_made_after_a_tag_keeps_its_count_of_commits() =>
        Assert.Equal("v2026.12.02.01-112", RunnerBuildName.DetectIn("DARNER_ADVISOR_FIRSTv2026.12.02.01-112advisor-shownthe performance", []));

    [Fact]
    public void A_name_like_a_known_one_with_another_number_is_found() =>
        Assert.Equal("marie-src-5", RunnerBuildName.DetectIn("ComputeRelocations since startmarie-src-5\0 | Darner ", ["stock-v2026.12.02.02", "marie-src-4", "marie-src-3"]));

    [Fact]
    public void Without_a_known_name_like_it_a_name_of_ones_own_is_not_guessed() =>
        Assert.Null(RunnerBuildName.DetectIn("ComputeRelocations since startmarie-src-5\0 | Darner ", ["v2026.12.02.03"]));

    [Fact]
    public void Two_different_tags_in_one_file_name_nothing() =>
        Assert.Null(RunnerBuildName.DetectIn("v2026.12.02.03 and also v2026.11.28.03", []));

    [Fact]
    public void A_known_release_tag_is_not_taken_as_a_numbered_name() =>
        // "v2026.12.02.0" + digits would match the other build's tag only by its last number.
        Assert.Equal("v2026.12.03.02", RunnerBuildName.DetectIn("xxv2026.12.03.02yy", ["v2026.12.02.03"]));

    [Theory]
    [InlineData("stock-v2026.12.02.03-playtest", "Darner v2026.12.02.03-playtest")]
    [InlineData("stock-v2026.12.02.02", "Darner v2026.12.02.02")]
    [InlineData("v2026.12.03.02", "Darner v2026.12.03.02")]
    [InlineData("v2026.12.02.01-112", "Darner v2026.12.02.01-112")]
    [InlineData("Darner v2026.12.03.02", "Darner v2026.12.03.02")]
    [InlineData("marie-src-5", "marie-src-5")]
    [InlineData("darner.exe of 4 Dec 01:42", "darner.exe of 4 Dec 01:42")]
    public void An_official_release_is_listed_as_Darner_and_its_version(string name, string shown) =>
        Assert.Equal(shown, RunnerBuildName.Display(name));

    [Fact]
    public void A_listed_release_does_not_stop_a_name_of_ones_own_from_being_found() =>
        Assert.Equal("marie-src-5", RunnerBuildName.DetectIn("startmarie-src-5\0", ["Darner v2026.12.02.02", "marie-src-4"]));
}
