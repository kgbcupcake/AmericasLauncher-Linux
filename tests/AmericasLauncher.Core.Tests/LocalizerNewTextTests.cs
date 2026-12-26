// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The text of the build list, the checks, the start tools and the report, as the launcher shows it, has a translation in every language.</summary>
[Collection("Localizer")]   // the language is global: tests that switch it or read translated text run one at a time
public sealed class LocalizerNewTextTests : IDisposable
{
    public void Dispose() => Localizer.SetLanguage(Localizer.English);

    [Fact]
    public void Changing_language_while_translating_does_not_modify_the_pattern_enumerator()
    {
        Parallel.For(0, 8, worker =>
        {
            for (var i = 0; i < 40; i++)
            {
                Localizer.SetLanguage((worker + i) % 2 == 0 ? Localizer.Spanish : Localizer.Arabic);
                Localizer.T("A message without an exact translation: 42 items\nAnother line: 7 items");
            }
        });
    }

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
        "NVIDIA GRAPHICS", "NVIDIA driver", "Install lsfg-vk", "Remove lsfg-vk", "Could not install lsfg-vk: tar was not found.",
        "lsfg-vk is not installed on this PC, so this switch does nothing yet. Get it from lsfg-vk.dev, and Lossless Scaling from Steam.",
        "Lighter frame generation: a faster model with a slightly worse picture, for a graphics card that is already busy.",
        "This processor has fast and slow cores: with Performance cores only on, the game runs on cores 0-15.",
        "Low input delay: at most one finished frame waits to be shown, so the game answers sooner. It can cost a little speed.",
        "3.1 of 10.0 GB already in use by other programs. Close programs that use the graphics card (browsers, video, other games) for a smoother game. The most is held by: firefox 1.5 GB.",
        "NVIDIA GeForce GTX 1070, driver 550.120. Drivers older than 555 can show frames out of order on Wayland: update the driver.",
        "The NVIDIA card is the only graphics card of this PC: the game runs on it already, so the first switch changes nothing.",
        "Frame rate limit: the game draws at most this many frames a second, which keeps frame times even:",
        "Shader cache of Wine's helper programs", "Add the profile", "Started", "Length", "How it ended", "Ended well",
        "42 sessions, 3 h 12 min played", "1 session, 42 min played", "Error code 3", "Ended well · with a preload",
        "The newest 200 are shown.\nThe frame rates are measured by MangoHud: turn it on in Settings > Linux.",
        "Add a profile to NVIDIA's settings file (~/.nv/nvidia-application-profiles-rc) that switches the shader cache off for Wine's explorer.exe and xalia.exe?\n\nWhat is in the file stays, and a copy of it as it is now is kept beside it. It applies from the next start of the game.",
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

    // The Proton manager, the Intel preset, the notifications and the slower-build warning.
    private static readonly string[] ShownNewest =
    [
        "Manage Proton", "INTEL GRAPHICS", "★ Following", "☆ Follow", "ON THIS PC", "GE-PROTON RELEASES", "Installed",
        "Tell me when an installed runner has new commits.",
        "This PC has an Intel graphics card and another one: turned on, the game runs on the Intel one.",
        "In use · Z:\\home\\me\\GE-Proton10-4",
        "GE-Proton10-4 is installed. Choose it in the Proton list.",
        "Downloading GE-Proton10-4: 37%", "Unpacking GE-Proton10-4...",
        "Delete GE-Proton10-4 from this PC?",
        "Go back to marie-src-4",
        "marie-src-5 runs slower than marie-src-4: average 51 fps, was 60 (-15%).",
        "marie-src-5 runs slower than marie-src-4: average 51 fps, was 60 (-15%); 1% low 30 fps, was 40 (-25%).",
        "Its Proton \"GE-Proton10-4\" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile.",
    ];

    [Theory, MemberData(nameof(Languages))]
    public void The_newest_text_is_translated_and_keeps_its_values(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in ShownNewest)
            Assert.NotEqual(text, Localizer.T(text));
        var both = Localizer.T(ShownNewest[^2]);
        foreach (var value in new[] { "marie-src-5", "marie-src-4", "51", "60", "15", "30", "40", "25" })
            Assert.Contains(value, both);
        Assert.DoesNotContain("average", both);
        Assert.DoesNotContain("was", both);
        Assert.Contains("37", Localizer.T("Downloading GE-Proton10-4: 37%"));
        Assert.Contains("GE-Proton10-4", Localizer.T(ShownNewest[^1]));
    }

    // The CNF page with its two runners, and its cards on Save, Mods and Storage. It is in this class because the
    // language is one setting for the whole program: tests of one class do not run at the same time.
    private static readonly string[] ShownCnf =
    [
        "Original CNF", "Community CNF-Larp", "3. Game settings", "Play Series S", "Original CNF save folder",
        "Larpcity (Community) Mods Folder", "Pipeline / shared cache for CNF", "Check manually added CNF", "Move CNF folder",
        "Could not load the CNF releases: timed out", "Wait until CNF has finished.", "Install from a zip file",
        "Install Larpcity (Community) instead?", "Installed (manual install).",
        "Install downloads a FULL build from git.larpcity.xyz/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd.",
    ];

    [Theory, MemberData(nameof(Languages))]
    public void The_text_of_the_CNF_page_is_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in ShownCnf)
            Assert.NotEqual(text, Localizer.T(text));
        Assert.Contains("timed out", Localizer.T("Could not load the CNF releases: timed out"));
    }

    public static TheoryData<string> AllLanguages => new()
    {
        Localizer.Spanish, Localizer.French, Localizer.Portuguese, Localizer.Polish, Localizer.Turkish, Localizer.Russian,
        Localizer.Ukrainian, Localizer.SimplifiedChinese, Localizer.TraditionalChinese, Localizer.German, Localizer.Dutch,
        Localizer.Italian, Localizer.Romanian, Localizer.Catalan, Localizer.Galician, Localizer.Arabic, Localizer.Persian, Localizer.Thai,
    };

    // The CNF page's VODKA and MiniXS extras and the long-stall watchdog switch, in every language.
    private static readonly string[] ShownCnfExtras =
    [
        "Keep the game running through long stalls (turn off the 30-second watchdog)",
        "The game closes itself when no frame comes for 30 seconds, as a crash at +0x23cf683. Turned off (LARP_TITLE_WATCHDOG=0), a long hitch can pass, but a graphics card that has really hung leaves the game frozen until you press Stop. Kept for this runner, from the next start.",
        "Download the files this runner needs beside its exe (Direct3D 12, DLSS, Streamline, FSR ...).",
        "Writes a text file with your system, graphics card and driver, this runner's version and settings, and the end of its log. Your user name is left out. Attach it to a bug report.",
        "skuza's larp fork, NVIDIA RTX only", "lowest VRAM and RAM, NVIDIA and AMD", "Resolution",
    ];

    [Theory, MemberData(nameof(AllLanguages))]
    public void Cnf_extras_and_the_watchdog_switch_are_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in ShownCnfExtras)
            Assert.NotEqual(text, Localizer.T(text));
        Assert.Contains("LARP_TITLE_WATCHDOG=0", Localizer.T(ShownCnfExtras[1]));
        Assert.Contains("+0x23cf683", Localizer.T(ShownCnfExtras[1]));
    }

    [Theory, MemberData(nameof(AllLanguages))]
    public void Runner_uninstall_and_the_update_note_are_translated_with_their_values(string language)
    {
        Localizer.SetLanguage(language);
        var ask = "Uninstall VODKA? These are removed from Z:\\VODKA:\n\n  bin/\n  vodka.exe\n\n" +
            "Your saves and settings (data), mods, options.ini, controls.ini and game-dir.txt stay, so installing it again finds them.";
        var shown = Localizer.T(ask);
        Assert.NotEqual(ask, shown);
        Assert.Contains("VODKA", shown);
        Assert.Contains("Z:\\VODKA", shown);
        Assert.Contains("  bin/\n  vodka.exe", shown);
        foreach (var text in new[] { "Uninstall this runner", "MiniXS is not installed.",
                     "VODKA could not be uninstalled completely: 0x80070020",
                     "The update is already downloading; the launcher restarts when it is done." })
            Assert.NotEqual(text, Localizer.T(text));
        Assert.Contains("0x80070020", Localizer.T("VODKA could not be uninstalled completely: 0x80070020"));
    }

    [Theory, MemberData(nameof(AllLanguages))]
    public void Larp_based_page_and_sidebar_are_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in new[] { "Backups", "Runners built on larp. Pick one.", "Already have it?",
                     "Use the copy on your PC instead of downloading it again.", "VODKA Launcher ›", "Game settings",
                     "Running", "Working", "Update available", "LIBRARY", "MORE", "PLAY", "Installed", "Not installed", "VODKA for AMD Radeon cards", "VODKA replacement shaders (latest, from gtahub skuza/vodka)", "Weather fix", "Allow tearing", "Async compute", "Rain fix", "Skip intro", "VODKA options", "Hardware ray tracing", "Weather settings", "Hosting guide", "Turned off while VarIable Weather Everywhere is installed for this runner (Mods page)." })
            Assert.NotEqual(text, Localizer.T(text));
        Assert.Equal("Larp Based", Localizer.T("Larp Based"));   // a name, as upstream keeps it
    }

    [Theory, MemberData(nameof(AllLanguages))]
    public void The_welcome_setup_dlss_5_and_auto_save_are_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in new[] { "Welcome to", "Let's begin", "Setup your Runner", "How to use", "Select your language", "Find game",
                     "Choose the game folder.", "Choose the game exe.", "Other runners", "Recommended Runners for now", "Back", "Skip", "Finish",
                     "We recommend selecting the game folder and exe.", "You can choose them on the first page of this setup.",
                     "Install, update and build the other runners.", "Back up your saves and move them between runners.",
                     "NVIDIA DLSS 5 Neural Rendering 310.9.16 (experimental, about 745 MB)",
                     "Close the game first: its saves folder cannot be changed while it runs.", "Install cancelled.", "No saves were installed." })
            Assert.NotEqual(text, Localizer.T(text));
    }

    [Theory, MemberData(nameof(AllLanguages))]
    public void The_standalone_list_of_darner_and_foxhound_is_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in new[] { "Standalone", "Runners that run on their own, without larp. Pick one.", "by TrustNo1-Coder, best with NVIDIA",
                     "by readmet3xt-lab, own settings window", "Build in use", "Save report", "Installed", "Not installed" })
            Assert.NotEqual(text, Localizer.T(text));
    }

    [Theory, MemberData(nameof(AllLanguages))]
    public void Play_time_the_warning_and_the_game_screen_are_translated(string language)
    {
        Localizer.SetLanguage(language);
        foreach (var text in new[] { "Play time", "In all:", "Your launcher is very out of date", "Update now", "NOW PLAYING", "Game screen",
                     "A game is running. Stop it first (Now Playing bar at the bottom).", "This session", "Played in all", "Shortcuts",
                     "Session details", "Live log", "Started outside the launcher.", "Saves folder", "Runner folder" })
            Assert.NotEqual(text, Localizer.T(text));
    }
}
