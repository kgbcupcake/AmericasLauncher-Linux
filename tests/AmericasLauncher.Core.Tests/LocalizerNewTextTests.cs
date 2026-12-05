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

    // Sessions, profiles and the background preload.
    private static readonly string[] ShownLater =
    [
        "Compare builds", "Hide the comparison", "Darner build", "Played", "Average fps", "1% low", "Ended with an error", "Last played",
        "under a minute", "Profiles", "Save the current setup as a profile", "New profile", "Preload", "Waiting",
        "Preload new builds in the background",
        "NVIDIA shader cache", "Empty it",
        "A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game.",
        "A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile.",
        "Darner is running. Stop it on the Darner page first.",
        "13.0 GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start.",
        "1.4 GB of compiled shaders (the limit is 4 GB).",
        "Empty the NVIDIA shader cache?\n\nThe next start of the game is slow once, while the driver fills it again. Nothing else is lost.",
        "Preloading in the background: marie-src-6 (2 more waiting)",
        "Preloading in the background: marie-src-6",
        "There is a profile named \"Evening\" already. Press Update on it, or choose another name.",
        "Delete the profile \"Evening\"?",
        "\"Evening\" was not started. Stop the game (or the preload) first.",
        "This setup uses the build \"marie-src-5\". There is nothing to update.",
        "The build \"marie-src-3\" is no longer kept. Use the gear > New Setup.",
        "\"Evening\" was not started. Its build \"marie-src-3\" is no longer kept. Choose a build on the Darner page and press Update on the profile.",
    ];

    [Theory, MemberData(nameof(Languages))]
    public void Sessions_profiles_and_the_background_preload_are_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in ShownLater)
            Assert.NotEqual(text, Localizer.T(text));
        Assert.Contains("marie-src-6", Localizer.T("Preloading in the background: marie-src-6 (2 more waiting)"));
        Assert.Contains("2", Localizer.T("Preloading in the background: marie-src-6 (2 more waiting)"));
        var notStarted = Localizer.T("\"Evening\" was not started. Stop the game (or the preload) first.");
        Assert.Contains("Evening", notStarted);
        Assert.Contains(Localizer.T("Stop the game (or the preload) first."), notStarted);
        Assert.Contains("marie-src-3", Localizer.T(ShownLater[^1]));
        // A length keeps its numbers (the unit is the same word in some languages).
        Assert.Contains("42", Localizer.T("42 min"));
        Assert.Contains("12", Localizer.T("3 h 12 min"));
        // What was there before still reads the same.
        Assert.Contains("42", Localizer.T("Last played 4 Dec, 42 min"));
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
