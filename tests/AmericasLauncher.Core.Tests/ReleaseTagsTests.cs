// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>When the sidebar shows an update badge for a runner installed from a release.</summary>
public sealed class ReleaseTagsTests
{
    [Theory]
    [InlineData("v1.2.3", "v1.2.4", true)]
    [InlineData("v1.9", "v1.10", true)]
    [InlineData("v2026.12.02.9", "v2026.12.02.10", true)]
    [InlineData("v2026.12.05-amd-4", "v2026.12.06-amd-4.5.1", true)]
    [InlineData("v1.2.3", "v1.2.3", false)]
    [InlineData("v1.2.4", "v1.2.3", false)]                // a newer test build is installed
    [InlineData("v1.2.3", "v1.2.3-linux.1", false)]        // the same version for Linux
    [InlineData("v1.2.3-linux.1", "v1.2.3", false)]
    [InlineData("v1.2.3-linux.1", "v1.2.4", true)]
    public void A_newer_version_is_an_update(string installed, string latest, bool expected) =>
        Assert.Equal(expected, ReleaseTags.IsNewer(installed, latest));

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("manual")]
    [InlineData("from larp.zip")]
    [InlineData("community v1.2.3")]
    [InlineData("nightly")]
    public void A_tag_that_is_not_a_release_is_never_out_of_date(string? installed)
    {
        Assert.False(ReleaseTags.CanCompare(installed));
        Assert.False(ReleaseTags.IsNewer(installed, "v99"));
    }
}
