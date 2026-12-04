// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The text of the build list, the checks, the start tools and the report, as the launcher shows it, has a translation in every language.</summary>
public sealed class LocalizerNewTextTests : IDisposable
{
    public void Dispose() => Localizer.SetLanguage(Localizer.English);

    public static TheoryData<string> Languages => new()
    {
        Localizer.Spanish, Localizer.French, Localizer.Portuguese, Localizer.Polish, Localizer.Turkish, Localizer.Russian, Localizer.SimplifiedChinese
    };

    // What is on screen, with real values in it.
    private static readonly string[] Shown =
    [
        "Build in use", "Manage builds", "Roll back", "Mark as preloaded", "Save report", "START THE GAME WITH",
        "marie-src-5   ·   not preloaded yet",
        "marie-src-4   ·   preloaded 3 Dec   ·   last played 4 Dec",
        "Last played 4 Dec, 42 min",
        "Back to the build that was in use before: marie-src-4",
        "\"marie-src-5\" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters.",
        "You changed Game Settings but did not save them, so the game would start with the old ones.",
        "Step 2 of 3: building pipelines",
        "12,480 of 31,000 pipelines · about 6 min left for this step",
        "1,200 of 4,034 files",
        "✕  Checks: 2 problems", "!  Checks: 1 to know", "✓  Checks passed",
        "\"GE-Proton\" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes.",
        "Only a software renderer was found (llvmpipe (LLVM 21.1.4, 256 bits)): the graphics card's Vulkan driver is not installed or not working.",
        "3.1 of 10.0 GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game.",
        "0.8 of 10.0 GB already in use by other programs.",
        "7 GB free for the shader cache. A full preload can take several GB.",
        "darner.exe is still running: the graphics card has no memory for two.",
        "The checks found 2 problems:",
        "Not installed, so left out of the start: mangohud, gamescope. Install with your package manager, e.g. sudo dnf install mangohud gamescope",
    ];

    [Theory, MemberData(nameof(Languages))]
    public void Every_text_is_translated_and_keeps_its_values(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in Shown)
            Assert.NotEqual(text, Localizer.T(text));
        Assert.Contains("marie-src-4", Localizer.T("marie-src-4   ·   preloaded 3 Dec   ·   last played 4 Dec"));
        Assert.Contains("3 Dec", Localizer.T("marie-src-4   ·   preloaded 3 Dec   ·   last played 4 Dec"));
        Assert.Contains("12,480", Localizer.T("12,480 of 31,000 pipelines · about 6 min left for this step"));
        Assert.Contains("31,000", Localizer.T("12,480 of 31,000 pipelines · about 6 min left for this step"));
        Assert.Contains("mangohud gamescope", Localizer.T(Shown[^1]));
    }

    [Theory, MemberData(nameof(Languages))]
    public void A_problem_in_the_start_question_has_its_title_and_text_translated(string language)
    {
        Localizer.SetLanguage(language);
        var english = "• DXC shader compiler: Not installed: the runner cannot build its shaders and the screen stays black.";
        var shown = Localizer.T(english);
        Assert.Contains(Localizer.T("DXC shader compiler"), shown);
        Assert.Contains(Localizer.T("Not installed: the runner cannot build its shaders and the screen stays black."), shown);
        Assert.DoesNotContain("stays black", shown);
    }
}
