using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

public class PengvinServiceTests
{
    private static Func<string, string?> Env(params (string Key, string Value)[] vars) =>
        key => vars.FirstOrDefault(v => v.Key == key).Value;

    [Theory]
    [InlineData("pengvin", null, true)]
    [InlineData("PengVIn", "", true)]
    [InlineData("other", "rad:z2K8fticzSEZb5PF9YDFk2GHY3V3b@iris.radicle.network", true)]
    [InlineData("vodka", "skuza-oss/vodka", false)]
    [InlineData(null, null, false)]
    public void Recognises_the_PengVIn_card(string? id, string? repo, bool expected) =>
        Assert.Equal(expected, PengvinService.IsPengvin(id, repo));

    [Fact]
    public void Finds_the_install_under_XDG_DATA_HOME_like_its_installer()
    {
        Assert.Equal("/data/PengVIn/current/pengvin", PengvinService.ExePath(Env(("XDG_DATA_HOME", "/data")), "/home/p"));
        Assert.Equal("/home/p/.local/share/PengVIn/current/pengvin", PengvinService.ExePath(Env(), "/home/p"));
        // A relative XDG_DATA_HOME is ignored, as install.sh does.
        Assert.Equal("/home/p/.local/share/PengVIn/current/pengvin", PengvinService.ExePath(Env(("XDG_DATA_HOME", "rel")), "/home/p"));
    }

    [Fact]
    public void Prefers_Radicles_own_bin_over_PATH()
    {
        var files = new HashSet<string> { "/home/p/.radicle/bin/rad", "/usr/bin/rad" };
        Assert.Equal("/home/p/.radicle/bin/rad", PengvinService.FindRadicle(Env(("PATH", "/usr/bin")), "/home/p", files.Contains));
        Assert.Equal("/r/bin/rad", PengvinService.FindRadicle(Env(("RAD_HOME", "/r")), "/home/p", "/r/bin/rad".Equals));
        Assert.Equal("/usr/bin/rad", PengvinService.FindRadicle(Env(("PATH", "relative:/usr/bin")), "/home/p", "/usr/bin/rad".Equals));
        Assert.Null(PengvinService.FindRadicle(Env(("PATH", "/usr/bin")), "/home/p", _ => false));
    }

    [Fact]
    public void An_identity_is_its_public_key()
    {
        Assert.True(PengvinService.HasIdentity(Env(), "/home/p", "/home/p/.radicle/keys/radicle.pub".Equals));
        Assert.False(PengvinService.HasIdentity(Env(), "/home/p", _ => false));
    }

    [Theory]
    [InlineData("Kgbcupcake", true)]
    [InlineData("", false)]
    [InlineData("two words", false)]
    [InlineData("quo\"te", false)]
    [InlineData("back\\slash", false)]
    [InlineData("abcdefghijklmnopqrstuvwxyz0123456", false)]
    public void Accepts_only_aliases_that_pass_as_one_argument(string alias, bool expected) =>
        Assert.Equal(expected, PengvinService.ValidAlias(alias));

    [Theory]
    [InlineData("::pengvin::build", "build")]
    [InlineData("::pengvin::verify 2aba0df3a036", "verify")]
    [InlineData("==> Building PengVIn", null)]
    [InlineData("   Compiling pengvin v0.3.1", null)]
    public void Reads_the_installers_progress_lines(string line, string? stage) =>
        Assert.Equal(stage, PengvinService.ProgressStage(line));

    [Fact]
    public void The_failure_reason_is_the_installers_last_line()
    {
        string[] lines = ["==> Looking for the latest signed release", "::pengvin::verify abc", "Install glslang: sudo dnf install glslang", ""];
        Assert.Equal("Install glslang: sudo dnf install glslang", PengvinService.FailureReason(lines));
        Assert.Null(PengvinService.FailureReason(["::pengvin::sync"]));
    }

    [Fact]
    public void The_bundled_installer_matches_its_pinned_hash()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null && !File.Exists(Path.Combine(dir, "AmericasLauncher.sln"))) dir = Path.GetDirectoryName(dir);
        Assert.NotNull(dir);
        Assert.True(PengvinService.InstallerMatches(Path.Combine(dir!, "src", "AmericasLauncher", "assets", "pengvin", "install.sh")));
    }
}
