// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A runner's page, its Game settings and Play find the game's data in one place (RunnerGameData), so a change on the
/// page is in the settings.ini the next Play passes. The case that went wrong: VODKA Linux, a custom runner on VODKA's
/// folder (CNF-Vodka), whose page edited VODKA's save profile while Play passed its own.
/// </summary>
public sealed class RunnerGameDataTests : IDisposable
{
    private const string CustomId = "custom-a604d617578e49c599ab3ddd4823d40f";
    private readonly string _root = Directory.CreateTempSubdirectory("runner-game-data-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string VodkaFolder => Path.Combine(_root, "CNF-Vodka");

    /// <summary>A config with a selected profile for VODKA and another for VODKA Linux, as the player had them.</summary>
    private static (AppConfig Config, SaveProfile Vodka, SaveProfile Custom) TwoProfiles()
    {
        var vodka = new SaveProfile { Id = Guid.NewGuid().ToString("N"), RunnerId = "cnf-vodka", Name = "marie" };
        var custom = new SaveProfile { Id = Guid.NewGuid().ToString("N"), RunnerId = CustomId, Name = "linux" };
        var config = new AppConfig
        {
            SaveProfiles = [vodka, custom],
            SelectedSaveProfiles = new() { ["cnf-vodka"] = vodka.Id, [CustomId] = custom.Id }
        };
        return (config, vodka, custom);
    }

    [Fact]
    public void Profile_key_is_the_custom_runners_own_id_never_its_base_folders()
    {
        Assert.Equal(CustomId, RunnerGameData.ProfileKey(CustomId, CustomId));
        Assert.Equal(CustomId, RunnerGameData.ProfileKey(CustomId, "vodka"));
        Assert.Equal("cnf-vodka", RunnerGameData.ProfileKey(null, "vodka"));
        Assert.Equal("cnf-vodka", RunnerGameData.ProfileKey(" ", "vodka"));
    }

    [Fact]
    public void Custom_runner_on_vodkas_folder_resolves_to_its_own_profile()
    {
        var (config, vodka, custom) = TwoProfiles();

        var page = RunnerGameData.Resolve(config, CustomId, CustomId, VodkaFolder);

        Assert.True(page.FromProfile);
        Assert.Equal(CustomId, page.ProfileKey);
        Assert.Equal(SaveProfilePaths.DataRoot(custom), page.DataRoot);
        Assert.NotEqual(SaveProfilePaths.DataRoot(vodka), page.DataRoot);
    }

    [Fact]
    public void Builtin_vodka_on_the_same_folder_keeps_its_own_profile()
    {
        var (config, vodka, _) = TwoProfiles();

        var page = RunnerGameData.Resolve(config, null, "vodka", VodkaFolder);

        Assert.Equal("cnf-vodka", page.ProfileKey);
        Assert.Equal(SaveProfilePaths.DataRoot(vodka), page.DataRoot);
    }

    [Fact]
    public void Default_profile_is_the_runner_folders_data_and_is_not_passed()
    {
        var page = RunnerGameData.Resolve(new AppConfig(), CustomId, CustomId, VodkaFolder);

        Assert.False(page.FromProfile);
        Assert.Equal(Path.Combine(VodkaFolder, "data"), page.DataRoot);
    }

    [Fact]
    public void A_selected_profile_that_is_gone_is_an_error_not_another_file()
    {
        var config = new AppConfig { SelectedSaveProfiles = new() { [CustomId] = Guid.NewGuid().ToString("N") } };
        Assert.Throws<InvalidDataException>(() => RunnerGameData.Resolve(config, CustomId, CustomId, VodkaFolder));
    }

    [Fact]
    public void Settings_file_is_in_the_title_folder_of_the_data_root()
    {
        var data = Path.Combine(_root, "data");
        Assert.Null(RunnerGameData.SettingsFile(data));

        var title = Directory.CreateDirectory(Path.Combine(data, "7952987A")).FullName;
        Assert.Null(RunnerGameData.SettingsFile(data));   // an empty folder is not the game's yet
        Directory.CreateDirectory(Path.Combine(title, "saves"));
        Assert.Equal(Path.Combine(title, "settings.ini"), RunnerGameData.SettingsFile(data));
        Assert.Null(RunnerGameData.ExistingSettingsFile(data));

        File.WriteAllText(Path.Combine(title, "settings.ini"), "[picture]\nframe_rate = 30\n");
        Assert.Equal(Path.Combine(title, "settings.ini"), RunnerGameData.ExistingSettingsFile(data));
    }

    [Fact]
    public void Title_folder_with_settings_wins_over_one_with_only_saves()
    {
        var data = Path.Combine(_root, "data");
        Directory.CreateDirectory(Path.Combine(data, "OLDTITLE", "saves"));
        var title = Directory.CreateDirectory(Path.Combine(data, "7952987A")).FullName;
        File.WriteAllText(Path.Combine(title, "settings.ini"), "");

        Assert.Equal(title, RunnerGameData.TitleFolder(data));
    }

    [Fact]
    public void Title_folder_with_saves_only_is_found_before_the_game_writes_settings()
    {
        var data = Path.Combine(_root, "data");
        var title = Directory.CreateDirectory(Path.Combine(data, "7952987A", "saves")).Parent!.FullName;

        Assert.Equal(title, RunnerGameData.TitleFolder(data));
    }

    [Fact]
    public void Page_edit_lands_in_the_file_play_passes()
    {
        // Both profiles have a settings.ini, as on the player's machine (VODKA's 40 fps, VODKA Linux's 30 fps).
        var (config, vodka, custom) = TwoProfiles();
        string Ini(SaveProfile p, string fps)
        {
            var title = Directory.CreateDirectory(Path.Combine(_root, p.RunnerId, "data", "7952987A")).FullName;
            var file = Path.Combine(title, "settings.ini");
            File.WriteAllText(file, $"[picture]\nframe_rate = {fps}\n");
            return file;
        }
        var vodkaIni = Ini(vodka, "40");
        var customIni = Ini(custom, "30");
        // The data roots under the test's folder instead of the launcher's: the same resolution with a folder per profile.
        string Root(RunnerGameData.Target t) => Path.Combine(_root, t.ProfileKey, "data");

        var page = RunnerGameData.Resolve(config, CustomId, CustomId, VodkaFolder);
        var play = RunnerGameData.Resolve(config, CustomId, CustomId, VodkaFolder);
        var edited = RunnerGameData.ExistingSettingsFile(Root(page))!;
        File.WriteAllText(edited, CnfService.SetIniValue(File.ReadAllText(edited), "picture", "frame_rate", "60"));

        Assert.Equal(page, play);
        Assert.Equal(customIni, edited);
        Assert.Equal("60", CnfService.ParseIniValues(File.ReadAllText(RunnerGameData.ExistingSettingsFile(Root(play))!))["frame_rate"]);
        Assert.Equal("40", CnfService.ParseIniValues(File.ReadAllText(vodkaIni))["frame_rate"]);
    }
}
