// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>Port Status > GTAHub: The race read from gtahub.st's page data (SvelteKit's devalue encoding).</summary>
public sealed class GtaHubRaceTests
{
    // The shape of gtahub.st/__data.json, cut down: node 1 holds tracker.activity with two builds; a second line is a deferred part.
    private const string Data =
        """
        {"type":"data","nodes":[{"type":"data","data":[{"announce":1},[]]},{"type":"data","data":[{"tracker":1,"platform":40},{"activity":2,"stale":39},{"source":3,"updated":5,"playable":6,"builds":7},{"url":4},"https://activity.wtf/builds","2026-12-26T10:03:09Z",44,[8,26],{"id":9,"name":9,"author":10,"github":11,"score":12,"status":13,"vendors":14,"os":17,"verified":18,"summary":19,"page":20,"metrics":21,"mirror":23,"avatar":25,"rank":38},"qfv","lewisdoesstuff","https://github.com/lewisdoesstuff/qfv",90,"Playable",[15,16],"nvidia","amd","windows",true,"qfv: 47.1 FPS on Series S.","https://activity.wtf/builds/qfv",{"fps":22,"stability":12,"graphics":-1},27.9,{"url":24,"label":13},"https://git.gtahub.st/github/lewisdoesstuff--qfv","https://gtahub.st/_gt/avatar/github.com/lewisdoesstuff?v=1",{"id":27,"name":28,"author":29,"github":30,"score":31,"status":13,"vendors":32,"os":17,"verified":34,"summary":35,"page":36,"metrics":37,"mirror":-1,"avatar":30,"rank":-1},"lmb","larp-more-better","someone","javascript:alert(1)",88.4,[33],"nvidia",false,"",  "http://activity.wtf/builds/lmb",{},1,false,["Promise",41]]}]}
        {"type":"chunk","id":41,"data":[{}]}
        """;

    [Fact]
    public void Reads_the_builds_in_their_order()
    {
        var report = GtaHubRace.Parse(Data);
        Assert.Equal("2026-12-26T10:03:09Z", report.UpdatedAt);
        Assert.Equal(44, report.Playable);
        Assert.Equal(2, report.Total);
        Assert.Equal(["qfv", "larp-more-better"], report.Race.Select(b => b.Name));
        Assert.Same(report.Race[0], report.Leader);
    }

    [Fact]
    public void A_build_has_its_score_metrics_and_links()
    {
        var qfv = GtaHubRace.Parse(Data).Race[0];
        Assert.Equal(1, qfv.Rank);
        Assert.Equal("90%", qfv.ScoreText);
        Assert.Equal("lewisdoesstuff · NVIDIA + AMD · Windows · Playable · Verified", qfv.MetaText);
        Assert.Equal("Avg FPS  27.9", qfv.FpsText);
        Assert.Equal("Stability  90%", qfv.StabilityText);
        Assert.Equal("Graphics  -", qfv.GraphicsText);
        Assert.Equal("https://git.gtahub.st/github/lewisdoesstuff--qfv", qfv.MirrorUrl);
        Assert.Equal("https://activity.wtf/builds/qfv", qfv.ActivityUrl);
        Assert.StartsWith("https://gtahub.st/_gt/avatar/", qfv.AvatarUrl);
    }

    [Fact]
    public void Only_https_links_are_kept()
    {
        var lmb = GtaHubRace.Parse(Data).Race[1];
        Assert.False(lmb.HasGitHub);
        Assert.False(lmb.HasActivity);
        Assert.False(lmb.HasMirror);
        Assert.Equal("", lmb.AvatarUrl);
        Assert.Equal("someone · NVIDIA · Windows · Playable", lmb.MetaText);
    }

    [Fact]
    public void A_page_without_the_race_says_so()
    {
        Assert.Throws<InvalidDataException>(() => GtaHubRace.Parse("""{"type":"data","nodes":[{"type":"data","data":[{"x":1},2]}]}"""));
    }
}
