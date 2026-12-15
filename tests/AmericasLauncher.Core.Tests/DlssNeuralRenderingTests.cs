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
    [InlineData("NVIDIA GeForce RTX 5090", true)]
    [InlineData("NVIDIA GeForce RTX 5070 Ti", true)]
    [InlineData("NVIDIA RTX PRO 5000", true)]
    [InlineData("NVIDIA RTX 5000 Ada Generation", false)]
    [InlineData("NVIDIA GeForce RTX 3080", false)]
    [InlineData("NVIDIA GeForce RTX 4090", false)]
    [InlineData(null, false)]
    public void Only_rtx_50_cards_get_the_signed_build(string? card, bool blackwell) =>
        Assert.Equal(blackwell, DlssNeuralRendering.IsBlackwell(card));

    [Fact]
    public void The_compat_build_stays_off_the_dlss_folder()
    {
        Assert.Equal(Path.Combine("dlss", "nvngx_dlssnr.dll"), DlssNeuralRendering.RelativePath(true));
        Assert.Equal(Path.Combine("dlss-nr-compat", "nvngx_dlssnr.dll"), DlssNeuralRendering.RelativePath(false));
    }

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
