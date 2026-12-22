// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// "Based on" for a custom runner: a fork of a runner the launcher knows (VODKA, Vodka-RDNA) gets a runner page shaped like
/// that runner's (MainWindow.CustomRunnerPage), with its own settings, and that runner's saves, mods, upscalers and Streamline.
/// </summary>
public static class RunnerBase
{
    /// <summary>Never set: the base follows the exe (<see cref="Suggest"/>), so a VODKA fork added before this setting is one.</summary>
    public const string Auto = "";
    /// <summary>Chosen in the dialog: no base, even for a vodka.exe.</summary>
    public const string None = "none";
    public const string Vodka = "vodka";
    public const string VodkaRdna = "vodka-rdna";

    /// <summary>The choices of the Add runner dialog, in order: key and name.</summary>
    public static readonly (string Key, string Name)[] Choices = [(None, "None"), (Vodka, "VODKA"), (VodkaRdna, "Vodka-RDNA")];

    /// <summary>The runner a custom runner is based on, or null for none (or a key this launcher does not know).</summary>
    public static CnfRunner? RunnerFor(string? basedOn) => (basedOn ?? "").Trim().ToLowerInvariant() switch
    {
        Vodka => CnfRunner.Vodka,
        VodkaRdna => CnfRunner.VodkaRdna,
        _ => null,
    };

    /// <summary>The runner a custom runner is based on: its choice, or when it never made one, what its exe suggests.</summary>
    public static CnfRunner? RunnerOf(RunnerProfile profile) =>
        !profile.IsCustom ? null : RunnerFor(string.IsNullOrWhiteSpace(profile.BasedOn) ? Suggest(profile.Exe) : profile.BasedOn);

    /// <summary>The key the base runner's choices, resolution, watchdog and save profile are kept under ("vodka", "vodka-rdna").</summary>
    public static string KeyOf(CnfRunner runner) => runner == CnfRunner.VodkaRdna ? VodkaRdna : Vodka;

    public static string NameOf(CnfRunner runner) => runner == CnfRunner.VodkaRdna ? "Vodka-RDNA" : "VODKA";

    /// <summary>The base suggested for a new runner: VODKA when its exe is a vodka.exe (a VODKA fork), else none.</summary>
    public static string Suggest(string? exe) =>
        string.Equals(Path.GetFileName((exe ?? "").Replace('\\', '/')), CnfService.VodkaExe, StringComparison.OrdinalIgnoreCase) ? Vodka : None;
}
