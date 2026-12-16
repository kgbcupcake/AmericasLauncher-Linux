// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class ModUpdatesTests
{
    [Theory]
    [InlineData("v4.2.0", "v4.3.1", true)]
    [InlineData("4.3.1", "v4.3.1", false)]        // the same version with or without its v
    [InlineData("v4.3.1", "v4.3.1", false)]
    [InlineData("v4.4.0", "v4.3.1", false)]       // newer than the release (a test build): not an update
    [InlineData("v0.12.0-alpha", "v0.13.0-alpha", true)]
    [InlineData(null, "v1.0", true)]              // version unknown: updating notes it
    [InlineData("?", "v1.0", true)]
    [InlineData("", "v1.0", true)]
    [InlineData("nightly", "v1.0", true)]         // cannot be compared and differs
    [InlineData("v1.0", null, false)]             // newest release not known
    [InlineData(null, "", false)]
    public void Behind(string? installed, string? latest, bool behind) => Assert.Equal(behind, ModUpdates.Behind(installed, latest));

    [Fact]
    public void UnknownIsShownAsAQuestionMark()
    {
        Assert.Equal("?", ModUpdates.Shown(null));
        Assert.Equal("?", ModUpdates.Shown(" "));
        Assert.Equal("v1.2", ModUpdates.Shown("v1.2 "));
    }
}
