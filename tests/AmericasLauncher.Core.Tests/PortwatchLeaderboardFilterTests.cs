// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class PortwatchLeaderboardFilterTests
{
    private static PortwatchLeaderboardBuild Parse(string id, string fields) =>
        PortwatchLeaderboard.Parse(JsonDocument.Parse("{\"builds\":{" + JsonSerializer.Serialize(id)
            + ":{\"status\":\"testing\"," + fields + "}}}").RootElement).Single();

    [Theory]
    [InlineData("vodka-rdna", false, true)]
    [InlineData("larp-amd", false, true)]
    [InlineData("larp-amd-rdna1", false, true)]
    [InlineData("vodka", true, false)]
    public void Vendor_specific_variants_do_not_cross_filters(string id, bool nvidia, bool amd)
    {
        var build = Parse(id, "\"rt\":\"on\",\"byVendor\":{\"NVIDIA\":{\"reports\":100,\"fps\":30},\"AMD\":{\"reports\":100,\"fps\":30}}");
        Assert.Equal(nvidia, build.RunsOnNvidia);
        Assert.Equal(amd, build.RunsOnAmd);
    }

    [Theory]
    [InlineData(12, 4.3, false)]
    [InlineData(4, 35.2, false)]
    [InlineData(5, 17.6, true)]
    [InlineData(5, 17.5, false)]
    public void Reports_need_enough_samples_and_meaningful_performance(int reports, double fps, bool expected)
    {
        var fields = JsonSerializer.Serialize(new { rt = "on", byVendor = new { NVIDIA = new { reports, fps }, AMD = new { reports = 135, fps = 35.2 } } });
        var build = Parse("new-runner", fields[1..^1]);
        Assert.Equal(expected, build.RunsOnNvidia);
        Assert.True(build.RunsOnAmd);
    }

    [Fact]
    public void Rt_off_reports_are_not_used_as_rt_on_support()
    {
        var build = Parse("new-runner", "\"rt\":\"off\",\"byVendor\":{\"NVIDIA\":{\"reports\":20,\"fps\":30}},\"modes\":{\"on\":{\"byVendor\":{\"AMD\":{\"reports\":20,\"fps\":30}}}}");
        Assert.False(build.RunsOnNvidia);
        Assert.True(build.RunsOnAmd);
    }

    [Fact]
    public void Missing_evidence_is_not_treated_as_support()
    {
        var build = Parse("new-runner", "\"rt\":\"on\",\"byVendor\":{\"NVIDIA\":{\"reports\":100},\"AMD\":{\"reports\":10,\"fps\":0}}");
        Assert.False(build.RunsOnNvidia);
        Assert.False(build.RunsOnAmd);
    }

    [Fact]
    public void Renamed_vendor_specific_runner_is_matched_by_repository()
    {
        var build = Parse("new-id", "\"repo\":\"https://github.com/VGLALALA/vodka-rdna.git\",\"rt\":\"on\",\"byVendor\":{\"NVIDIA\":{\"reports\":100,\"fps\":30}}");
        Assert.False(build.RunsOnNvidia);
        Assert.True(build.RunsOnAmd);
    }
}
