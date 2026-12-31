// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// VODKA Linux's checkout (linux/fetch-release.sh): its card names the release it has the code of, and commits on main
/// that change only documentation or the Linux scripts are no update; a newer release or new code is.
/// </summary>
public sealed class ReleaseBackedSourceTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("release-backed-").FullName;

    public void Dispose()
    {
        foreach (var f in Directory.EnumerateFiles(_root, "*", SearchOption.AllDirectories)) File.SetAttributes(f, FileAttributes.Normal);
        Directory.Delete(_root, recursive: true);
    }

    private string Remote => Path.Combine(_root, "remote");
    private string Local => Path.Combine(_root, "local");
    private string RemoteUrl => new Uri(Remote).AbsoluteUri;

    private static string Git(string dir, string args)
    {
        var psi = new ProcessStartInfo("git", "-c user.name=t -c user.email=t@example.invalid -c init.defaultBranch=main " + args)
        {
            WorkingDirectory = dir, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false
        };
        using var p = Process.Start(psi)!;
        var output = p.StandardOutput.ReadToEnd();
        var error = p.StandardError.ReadToEnd();
        p.WaitForExit();
        Assert.True(p.ExitCode == 0, $"git {args}: {error}");
        return output.Trim();
    }

    private string Commit(string file, string text)
    {
        var path = Path.Combine(Remote, file);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
        Git(Remote, "add -A");
        Git(Remote, $"commit -q -m \"{file}\"");
        return Git(Remote, "rev-parse HEAD");
    }

    private void Tag(string tag) => Git(Remote, $"tag -a {tag} -m {tag}");

    /// <summary>The remote of the player's case: linux.5, its checkout two docs commits later, and the tags it has.</summary>
    private void PlayersCheckout()
    {
        Directory.CreateDirectory(Remote);
        Git(Remote, "init -q");
        Commit(ReleaseBackedSource.Script, "# vodka.exe\n");
        Commit("src/main.rs", "fn main() {}\n");
        Tag("v0.9.2-linux.5");
        Commit("README.md", "docs\n");
        Commit("docs/guide.md", "more docs\n");
        Git(_root, $"clone -q {RemoteUrl} local");   // its tags: linux.5 only
    }

    private async Task<UpdateStatus> Check()
    {
        var local = Git(Local, "rev-parse HEAD");
        var lines = Git(_root, $"ls-remote {RemoteUrl} HEAD \"refs/tags/v*\"").Split('\n');
        var remote = RunnerService.RemoteHead(lines, "HEAD");
        Assert.NotEqual("", remote);
        return await ReleaseBackedSource.CheckAsync(Local, RemoteUrl, "HEAD", local, remote, ReleaseBackedSource.RemoteReleaseTags(lines));
    }

    [Theory]
    [InlineData("v0.9.2-linux.6", true)]
    [InlineData("v0.10.0-linux.1", true)]
    [InlineData("v0.9.2", false)]
    [InlineData("v0.9.2-linux.6-rc", false)]
    [InlineData("0.9.2-linux.6", false)]
    public void Release_tags_are_the_scripts(string tag, bool release) => Assert.Equal(release, ReleaseBackedSource.IsReleaseTag(tag));

    [Fact]
    public void Newest_release_orders_by_version_then_linux_number()
    {
        Assert.Equal("v0.9.2-linux.10", ReleaseBackedSource.Newest(["v0.9.2-linux.9", "v0.9.2-linux.10", "v0.9.1-linux.12", "nightly"]));
        Assert.Equal("v0.10.0-linux.1", ReleaseBackedSource.Newest(["v0.9.2-linux.6", "v0.10.0-linux.1"]));
        Assert.Null(ReleaseBackedSource.Newest(["main", "v1"]));
    }

    [Fact]
    public void Remote_tags_take_the_peeled_commit_and_remote_head_the_asked_ref()
    {
        string Sha(char c) => new(c, 40);
        var lines = new[]
        {
            $"{Sha('a')}\tHEAD",
            $"{Sha('b')}\trefs/tags/v0.9.2-linux.6",
            $"{Sha('c')}\trefs/tags/v0.9.2-linux.6^{{}}",
            $"{Sha('d')}\trefs/tags/v0.9.2",
        };

        var tags = ReleaseBackedSource.RemoteReleaseTags(lines);

        Assert.Equal(Sha('c'), Assert.Single(tags).Value);
        Assert.Equal(Sha('a'), RunnerService.RemoteHead(lines, "HEAD"));
        Assert.Equal("", RunnerService.RemoteHead(lines, "refs/heads/main"));
    }

    [Fact]
    public async Task Checkout_is_named_by_the_release_with_its_code()
    {
        PlayersCheckout();
        Assert.Equal("v0.9.2-linux.5", await ReleaseBackedSource.ReleaseOfHeadAsync(Local));

        File.WriteAllText(Path.Combine(Local, "src", "main.rs"), "fn main() { changed(); }\n");
        Git(Local, "commit -q -am code");
        Assert.Null(await ReleaseBackedSource.ReleaseOfHeadAsync(Local));
    }

    [Fact]
    public async Task Main_moved_with_docs_and_scripts_only_and_no_newer_release_is_up_to_date()
    {
        // The player's case: linux.6 is a docs commit the checkout does not have; main then moved with the Linux scripts.
        PlayersCheckout();
        Commit("CHANGELOG.md", "0.9.2-linux.6\n");
        Tag("v0.9.2-linux.6");
        Commit("linux/sign-release.sh", "echo sign\n");

        Assert.Equal(UpdateStatus.UpToDate, await Check());
        Assert.Equal("v0.9.2-linux.6", await ReleaseBackedSource.ReleaseOfHeadAsync(Local));   // its tag was fetched
        Assert.Equal("# vodka.exe\n", File.ReadAllText(Path.Combine(Local, ReleaseBackedSource.Script)));   // files untouched
    }

    [Fact]
    public async Task New_code_on_main_is_an_update()
    {
        PlayersCheckout();
        Commit("src/main.rs", "fn main() { faster(); }\n");

        Assert.Equal(UpdateStatus.UpdateAvailable, await Check());
    }

    [Fact]
    public async Task A_newer_release_with_new_code_is_an_update()
    {
        PlayersCheckout();
        Commit("src/main.rs", "fn main() { faster(); }\n");
        Tag("v0.9.2-linux.6");
        Commit("README.md", "docs again\n");

        Assert.Equal(UpdateStatus.UpdateAvailable, await Check());
    }

    [Fact]
    public async Task Same_commit_as_main_is_up_to_date()
    {
        PlayersCheckout();
        Assert.Equal(UpdateStatus.UpToDate, await Check());
    }
}
