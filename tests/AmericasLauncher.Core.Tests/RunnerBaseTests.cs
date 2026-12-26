// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Which runner a custom runner is based on.</summary>
public sealed class RunnerBaseTests
{

    [Theory]
    [InlineData("vodka", CnfRunner.Vodka)]
    [InlineData(" VODKA ", CnfRunner.Vodka)]
    [InlineData("vodka-rdna", CnfRunner.VodkaRdna)]
    public void Known_bases_are_found(string key, CnfRunner runner) => Assert.Equal(runner, RunnerBase.RunnerFor(key));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("larpcity")]
    public void Other_values_are_no_base(string? key) => Assert.Null(RunnerBase.RunnerFor(key));

    [Fact]
    public void A_vodka_exe_suggests_vodka()
    {
        Assert.Equal(RunnerBase.Vodka, RunnerBase.Suggest("target/x86_64-pc-windows-msvc/release/vodka.exe"));
        Assert.Equal(RunnerBase.Vodka, RunnerBase.Suggest(@"target\release\VODKA.EXE"));
        Assert.Equal(RunnerBase.None, RunnerBase.Suggest("target/release/larp.exe"));
        Assert.Equal(RunnerBase.None, RunnerBase.Suggest(null));
    }

    [Fact]
    public void A_runner_that_never_chose_follows_its_exe_and_a_choice_wins()
    {
        RunnerProfile Custom(string basedOn, string exe = "target/x86_64-pc-windows-msvc/release/vodka.exe") =>
            new() { Id = "custom-" + Guid.NewGuid().ToString("N"), BasedOn = basedOn, Exe = exe };
        Assert.Equal(CnfRunner.Vodka, RunnerBase.RunnerOf(Custom("")));
        Assert.Null(RunnerBase.RunnerOf(Custom(RunnerBase.None)));
        Assert.Equal(CnfRunner.VodkaRdna, RunnerBase.RunnerOf(Custom(RunnerBase.VodkaRdna)));
        Assert.Null(RunnerBase.RunnerOf(Custom("", "target/release/larp.exe")));
        // Built-in runners have their own pages already.
        Assert.Null(RunnerBase.RunnerOf(new RunnerProfile { Id = "vodka", Exe = "vodka.exe" }));
    }

    [Theory]
    [InlineData("main", true)]
    [InlineData("test/v0.9.0-rc.4", true)]
    [InlineData("linux/proton-tuning", true)]
    [InlineData("", false)]
    [InlineData("-c", false)]
    [InlineData("--upload-pack=x", false)]
    [InlineData("a..b", false)]
    [InlineData("a b", false)]
    [InlineData("a;rm", false)]
    [InlineData("/abs", false)]
    [InlineData("x.lock", false)]
    [InlineData("a/.hidden", false)]
    public void Only_plain_branch_names_are_taken(string branch, bool ok) => Assert.Equal(ok, GitBranch.IsValidName(branch));

    [Fact]
    public void A_runner_with_a_branch_is_checked_and_updated_against_that_branch()
    {
        RunnerProfile Custom(string? branch) => new() { Id = "custom-" + Guid.NewGuid().ToString("N"), Branch = branch };
        Assert.Equal("refs/heads/test/v0.9.0-rc.4", RunnerService.RemoteRef(Custom("test/v0.9.0-rc.4")));
        Assert.Equal("test/v0.9.0-rc.4", RunnerService.BranchOf(Custom(" test/v0.9.0-rc.4 ")));
        Assert.Equal("HEAD", RunnerService.RemoteRef(Custom(null)));
        Assert.Equal("HEAD", RunnerService.RemoteRef(Custom("")));
        // A name git would read as an option is never passed to it.
        Assert.Equal("HEAD", RunnerService.RemoteRef(Custom("--upload-pack=x")));
        Assert.Null(RunnerService.BranchOf(new RunnerProfile { Id = "vodka", Branch = "main" }));
    }
}
