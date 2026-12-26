// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>DLSS 5 Neural Rendering: the signed build for RTX 50 cards, the openNR build for older ones.</summary>
public sealed class DlssNeuralRenderingTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("dlss-nr-test-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Theory]
    [InlineData("NVIDIA GeForce RTX 5090", "dlss")]
    [InlineData("NVIDIA GeForce RTX 5070 Ti", "dlss")]
    [InlineData("NVIDIA RTX PRO 5000", "dlss")]
    [InlineData("NVIDIA RTX 5000 Ada Generation", "dlss-nr-compat")]
    [InlineData("NVIDIA GeForce RTX 3080", "dlss-nr-compat")]
    [InlineData("NVIDIA GeForce RTX 4090", "dlss-nr-compat")]
    public void One_card_gets_one_build(string card, string folder)
    {
        var builds = DlssNeuralRendering.BuildsFor([card]);
        Assert.Equal(Path.Combine(folder, "nvngx_dlssnr.dll"), Assert.Single(builds).RelativePath);
    }

    [Fact]
    public void A_mixed_rtx_pc_gets_both_builds_whatever_the_order()
    {
        var a = DlssNeuralRendering.BuildsFor(["NVIDIA GeForce RTX 4070", "NVIDIA GeForce RTX 5080"]).Select(b => b.Folder).ToArray();
        var b = DlssNeuralRendering.BuildsFor(["NVIDIA GeForce RTX 5080", "NVIDIA GeForce RTX 4070"]).Select(b => b.Folder).ToArray();
        Assert.Equal(["dlss", "dlss-nr-compat"], a);
        Assert.Equal(a, b);
    }

    [Fact]
    public void No_card_found_keeps_the_compat_build() =>
        Assert.Equal("dlss-nr-compat", Assert.Single(DlssNeuralRendering.BuildsFor([])).Folder);

    [Fact]
    public async Task A_member_is_only_installed_when_its_sha_matches()
    {
        var archive = Path.Combine(_root, "nr.zip");
        using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create))
        using (var writer = new StreamWriter(zip.CreateEntry("nvngx_dlssnr.dll").Open())) writer.Write("dll");
        var target = Path.Combine(_root, "out", "dlss-nr-compat", "nvngx_dlssnr.dll");
        var good = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("dll")));

        await Assert.ThrowsAsync<InvalidDataException>(() => DlssNeuralRendering.ExtractMemberAsync(archive, "nvngx_dlssnr.dll", new string('0', 64), target));
        Assert.False(File.Exists(target));
        await DlssNeuralRendering.ExtractMemberAsync(archive, "nvngx_dlssnr.dll", good, target);
        Assert.Equal("dll", File.ReadAllText(target));
        Assert.Single(Directory.EnumerateFiles(Path.GetDirectoryName(target)!));
    }
}
