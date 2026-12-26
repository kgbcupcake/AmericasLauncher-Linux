// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Leonida Exchange 1.3.1 is made for VISE 0.9.7: on VISE 0.9.5 its plugin refused to load.</summary>
public sealed class LeonidaViseVersionTests
{
    [Fact]
    public void An_older_VISE_than_the_release_was_made_for_stops_the_install()
    {
        var stop = LeonidaPackage.TooOldVise(new Version(0, 9, 5), new Version(0, 9, 7));
        Assert.Equal((new Version(0, 9, 5), new Version(0, 9, 7)), stop);
    }

    [Theory]
    [InlineData("0.9.7", "0.9.7")]   // the same: only Leonida's own files go in
    [InlineData("0.9.8", "0.9.7")]   // newer: kept, as upstream's installer keeps it
    [InlineData("0.6.0", "0.9.7")]   // 0.6.0 and older: the installer's full install path, as before
    public void The_same_or_a_newer_VISE_or_the_old_full_install_path_go_ahead(string installed, string bundled) =>
        Assert.Null(LeonidaPackage.TooOldVise(Version.Parse(installed), Version.Parse(bundled)));

    [Fact]
    public void Without_a_VISE_or_a_known_bundle_nothing_is_stopped()
    {
        Assert.Null(LeonidaPackage.TooOldVise(null, new Version(0, 9, 7)));
        Assert.Null(LeonidaPackage.TooOldVise(new Version(0, 9, 5), null));
    }
}
