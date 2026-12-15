// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class GraphicsMemoryTests
{
    private static Dictionary<string, string> Ini(string resolution, string generation) =>
        CnfService.ParseIniValues($"resolution = {resolution}\nframe_generation = {generation}\n");

    [Fact]
    public void A_12_GB_card_at_1440p_with_frame_generation_gets_the_note()
    {
        var note = GraphicsMemory.Note(12227, Ini("2560x1440", "2x"));
        Assert.NotNull(note);
        Assert.Contains("12 GB", note);
        Assert.Contains("2560x1440", note);
        Assert.Contains("2x", note);
    }

    [Theory]
    [InlineData(16376L, "2560x1440", "2x")]   // a 16 GB card
    [InlineData(12227L, "1920x1080", "2x")]   // below 1440p
    [InlineData(12227L, "2560x1440", "off")]  // no frame generation
    [InlineData(12227L, "2560x1440", "default")]
    [InlineData(12227L, "ultrawide", "2x")]   // a size that is not WxH is not guessed
    public void No_note_otherwise(long card, string resolution, string generation) =>
        Assert.Null(GraphicsMemory.Note(card, Ini(resolution, generation)));

    [Fact]
    public void The_launchers_own_resolution_counts_first_and_unknowns_give_no_note()
    {
        Assert.Null(GraphicsMemory.Note(12227, Ini("2560x1440", "2x"), "1920x1080"));
        Assert.NotNull(GraphicsMemory.Note(8192, Ini("1920x1080", "3x"), "3840x2160"));
        Assert.NotNull(GraphicsMemory.Note(8192, Ini("2560x1440", "2x"), "default"));
        Assert.Null(GraphicsMemory.Note(null, Ini("2560x1440", "2x")));
        Assert.Null(GraphicsMemory.Note(12227, null));
    }

    [Fact]
    public void Nvidia_smi_total_takes_the_largest_card()
    {
        Assert.Equal(12227, GraphicsMemory.ParseNvidiaTotal("12227\n"));
        Assert.Equal(16376, GraphicsMemory.ParseNvidiaTotal("8192\n16376\n"));
        Assert.Null(GraphicsMemory.ParseNvidiaTotal("NVIDIA-SMI has failed"));
        Assert.Null(GraphicsMemory.ParseNvidiaTotal(null));
    }
}
