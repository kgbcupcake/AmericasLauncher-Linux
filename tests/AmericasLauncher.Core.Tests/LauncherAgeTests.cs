// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The red warning: two or more releases behind.</summary>
public sealed class LauncherAgeTests
{
    [Theory]
    [InlineData("2.2.7", "v2.2.8", false)]
    [InlineData("2.2.7", "v2.2.9", true)]
    [InlineData("2.2.7", "v2.3.0", true)]
    [InlineData("2.2.7", "v3.0.0", true)]
    [InlineData("2.2.7", "v2.2.7", false)]
    [InlineData("2.2.9", "v2.2.7", false)]
    [InlineData("2.2.7-dev", "v2.2.10", true)]
    [InlineData("2.2.7", null, false)]
    [InlineData("2.2.7", "nonsense", false)]
    public void Two_releases_behind_or_a_newer_version_is_very_old(string current, string? latest, bool old) =>
        Assert.Equal(old, LauncherAge.IsVeryOld(current, latest));
}
