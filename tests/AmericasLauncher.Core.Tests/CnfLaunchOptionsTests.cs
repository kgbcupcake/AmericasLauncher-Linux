// SPDX-License-Identifier: GPL-2.0-only
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// options.ini: the launch options of a larp package, named in plain words above each key (no "; Values:" line).
/// Shaped like the files of Larpcity 1.2.4, Larp-AMD 4.6.1 and Gimzzy (upstream's tests/LaunchOptions).
/// </summary>
public sealed class CnfLaunchOptionsTests
{
    private const string LaunchOptions = """
        ; What series-x.cmd and series-s.cmd start the game with: read at each launch.

        ; Frames a second the game aims for: default (the frame-rate cap set in the launcher or in the game, F10),
        ; or 30, 40, 60 to fix it here (then it wins over F10).
        frame_rate = default

        ; The upscaler (DLSS or FSR), its mode and sharpening are set in the game: a change there is kept in data\.

        ; The game's budget for streamed textures and geometry in MB: default, or a number lower than
        ; the game's own (6236 as a Series X, 3977 as a Series S), as 2000.
        stream_budget = default

        ; Mouse and keyboard as in Darner: the mouse turns the camera 1:1 (no stick emulation). on or off.
        darner_mouse = default

        ; The version of FSR frame generation: default (the newest the card offers), 3.1 or 4.0.
        fsr_fg_version = default

        ; Threads the game records its drawing on: default, or 5 to 8. default is larp's 8.
        recording_threads = default

        ; RX 6000 crash fix: default (on for RX 6000, off elsewhere), off, or shader
        ; hashes separated by commas. A change compiles all shaders again.
        heap_nonuniform = default

        ; With a pipeline list from a previous run, skip lets you play while compilation finishes.
        shader_wait = full

        ; Ray tracing: full, reduced, or off (off turns every ray-traced switch off). Reduced is cheaper.
        ray_tracing = reduced
        RAY_TRACING = off
        """;

    private static readonly List<CnfLaunchOptions.Option> Options = CnfLaunchOptions.Read(LaunchOptions);

    private static string Choices(string key)
    {
        var option = Options.Single(o => o.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        return string.Join(",", option.Choices) + (option.FreeForm ? " +typed" : "");
    }

    [Fact]
    public void EveryKeyOnceInFileOrder() =>
        Assert.Equal(["frame_rate", "stream_budget", "darner_mouse", "fsr_fg_version", "recording_threads", "heap_nonuniform", "shader_wait", "ray_tracing"],
            Options.Select(o => o.Key));

    [Theory]
    [InlineData("frame_rate", "default,30,40,60")]          // values around a bracket, the last running into the sentence
    [InlineData("stream_budget", "default +typed")]         // "a number lower than ..." is typed
    [InlineData("darner_mouse", "on,off,default")]          // a list in a later sentence, the stored value kept
    [InlineData("fsr_fg_version", "default,3.1,4.0")]       // version numbers are values, not sentence ends
    [InlineData("recording_threads", "default,5,6,7,8")]    // a range is expanded
    [InlineData("heap_nonuniform", "default,off +typed")]   // hashes separated by commas are typed
    [InlineData("shader_wait", "full +typed")]              // no readable list: a field with the stored value
    [InlineData("ray_tracing", "full,reduced,off")]
    public void ValuesAreReadFromTheComment(string key, string expected) => Assert.Equal(expected, Choices(key));

    [Fact]
    public void LastAssignmentWins() => Assert.Equal("off", Options.Single(o => o.Key == "ray_tracing").Value);

    [Fact]
    public void LabelsAndHints()
    {
        Assert.Equal("FSR FG version", CnfLaunchOptions.Label("fsr_fg_version"));
        Assert.Equal("Stream budget", CnfLaunchOptions.Label("stream_budget"));
        Assert.StartsWith("Frames a second the game aims for", Options.Single(o => o.Key == "frame_rate").Hint, StringComparison.Ordinal);
    }

    [Fact]
    public void SavingAndRestoringKeepsTheFile()
    {
        var file = Path.GetTempFileName();
        try
        {
            var original = LaunchOptions.ReplaceLineEndings("\r\n");
            File.WriteAllText(file, original, new UTF8Encoding(false));
            CnfIni.Save(file, "", "fsr_fg_version", "3.1", "default", StringComparison.OrdinalIgnoreCase);
            Assert.Equal("3.1", CnfLaunchOptions.Read(File.ReadAllText(file)).Single(o => o.Key == "fsr_fg_version").Value);
            CnfIni.Save(file, "", "fsr_fg_version", "default", "3.1", StringComparison.OrdinalIgnoreCase);
            Assert.Equal(original, File.ReadAllText(file));
        }
        finally { File.Delete(file); }
    }
}
