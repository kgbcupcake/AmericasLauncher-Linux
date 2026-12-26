// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The NVIDIA shader cache's 4 GiB guard, and the xset fallback of keeping the screen awake.</summary>
public sealed class KeepAwakeAndShaderCacheTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "al-nvcache-" + Guid.NewGuid().ToString("N"));

    public KeepAwakeAndShaderCacheTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch (IOException) { }
    }

    /// <summary>A sparse file of that length: no disk space used.</summary>
    private string File(string relative, long length)
    {
        var path = Path.Combine(_dir, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using (var stream = new FileStream(path, FileMode.Create)) stream.SetLength(length);
        return path;
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(3_200_000_000, false)]
    [InlineData(4294967295, false)]   // the largest size the driver can index
    [InlineData(4294967296, true)]    // 4 GiB: offsets no longer fit in 32 bits
    [InlineData(6_000_000_000, true)]
    public void A_cache_file_is_full_from_4_GiB(long length, bool full) => Assert.Equal(full, NvidiaShaderCacheGuard.IsFull(length));

    [Fact]
    public void Only_full_bin_files_and_their_toc_are_removed()
    {
        var full = File("GLCache/0ce6f6b7/92f74448a56b9fe6.bin", NvidiaShaderCacheGuard.DriverLimit);
        var fullToc = File("GLCache/0ce6f6b7/92f74448a56b9fe6.toc", 4096);
        var under = File("GLCache/0ce6f6b7/1111111111111111.bin", NvidiaShaderCacheGuard.DriverLimit - 1);
        var underToc = File("GLCache/0ce6f6b7/1111111111111111.toc", 4096);
        var notBin = File("GLCache/other.dat", NvidiaShaderCacheGuard.DriverLimit + 1);
        var lines = new List<string>();

        Assert.Equal(1, NvidiaShaderCacheGuard.DropFull(_dir, lines.Add));

        Assert.False(System.IO.File.Exists(full));
        Assert.False(System.IO.File.Exists(fullToc));
        Assert.True(System.IO.File.Exists(under));
        Assert.True(System.IO.File.Exists(underToc));
        Assert.True(System.IO.File.Exists(notBin));
        Assert.Contains(lines, l => l.Contains("compile again this session", StringComparison.Ordinal));
    }

    [Fact]
    public void Nothing_full_means_nothing_removed_and_nothing_logged()
    {
        File("GLCache/a/b.bin", 3_200_000_000);
        var lines = new List<string>();
        Assert.Equal(0, NvidiaShaderCacheGuard.DropFull(_dir, lines.Add));
        Assert.Empty(lines);
        Assert.Equal(0, NvidiaShaderCacheGuard.DropFull(Path.Combine(_dir, "missing"), lines.Add));
    }

    [Fact]
    public void A_linked_folder_is_never_entered()
    {
        var outside = Path.Combine(Path.GetTempPath(), "al-nvcache-outside-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outside);
        try
        {
            var theirs = Path.Combine(outside, "big.bin");
            using (var stream = new FileStream(theirs, FileMode.Create)) stream.SetLength(NvidiaShaderCacheGuard.DriverLimit);
            Directory.CreateSymbolicLink(Path.Combine(_dir, "linked"), outside);

            Assert.Empty(NvidiaShaderCacheGuard.FullCaches(_dir));
            NvidiaShaderCacheGuard.DropFull(_dir, null);
            Assert.True(System.IO.File.Exists(theirs));
        }
        finally { Directory.Delete(outside, recursive: true); }
    }

    private const string XsetQuery = """
        Keyboard Control:
          auto repeat:  on    key click percent:  0    LED mask:  00000000
        Screen Saver:
          prefer blanking:  yes    allow exposures:  yes
          timeout:  600    cycle:  300
        DPMS (Display Power Management Signaling):
          Standby: 600    Suspend: 600    Off: 600
          DPMS is Enabled
          Monitor is On
        """;

    [Fact]
    public void Xset_values_are_read_and_put_back()
    {
        var before = IdleInhibitor.ParseXsetQuery(XsetQuery);
        Assert.Equal(new IdleInhibitor.XsetState(600, 300, true), before);
        Assert.Equal([["s", "600", "300"], ["+dpms"]], IdleInhibitor.XsetRestoreArgs(before!));
        Assert.Equal([["s", "off"], ["-dpms"]], IdleInhibitor.XsetOffArgs);
    }

    [Fact]
    public void Dpms_that_was_off_stays_off_and_unknown_output_is_not_used()
    {
        var before = IdleInhibitor.ParseXsetQuery(XsetQuery.Replace("DPMS is Enabled", "DPMS is Disabled"));
        Assert.Equal(["-dpms"], IdleInhibitor.XsetRestoreArgs(before!)[1]);
        Assert.Null(IdleInhibitor.ParseXsetQuery("xset:  unable to open display \"\""));
    }
}
