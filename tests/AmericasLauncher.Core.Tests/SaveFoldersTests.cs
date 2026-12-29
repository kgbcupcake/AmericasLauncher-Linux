// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A runner that is set up (data\ is there) but has not saved yet gets data\TITLE_ID\saves made for a restore or an
/// installed save, with the save's own title id; a runner that was never set up gets nothing.
/// </summary>
public sealed class SaveFoldersTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-savefolders-").FullName;
    private string Data => Path.Combine(_root, "CNF-Vodka", "data");

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void A_runner_that_was_never_set_up_gets_no_saves_folder() =>
        Assert.Null(SaveFolders.SavesToCreate(Data, @"C:\x\data\7952987A\saves"));

    [Fact]
    public void Its_title_folder_without_saves_gets_one_there()
    {
        // VODKA started once: data\7952987A has settings.ini, homestead files beside it, no saves yet.
        Directory.CreateDirectory(Path.Combine(Data, "7952987A"));
        File.WriteAllText(Path.Combine(Data, "stalls.log"), "");
        Assert.Equal(Path.Combine(Data, "7952987A", "saves"), SaveFolders.SavesToCreate(Data));
    }

    [Fact]
    public void An_empty_data_folder_gets_the_games_title_id()
    {
        Directory.CreateDirectory(Data);
        Assert.Equal(Path.Combine(Data, SaveFolders.GameTitleId, "saves"), SaveFolders.SavesToCreate(Data));
    }

    [Fact]
    public void The_backups_own_title_id_comes_first()
    {
        Directory.CreateDirectory(Path.Combine(Data, "7952987A"));
        Assert.Equal(Path.Combine(Data, "1234ABCD", "saves"),
            SaveFolders.SavesToCreate(Data, "/home/x/CNF-Larp-Community/data/1234ABCD/saves"));
        Assert.Equal(Path.Combine(Data, "1234ABCD", "saves"),
            SaveFolders.SavesToCreate(Data, @"C:\Users\x\AppData\Local\CNF-Vodka\data\1234ABCD\saves\"));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("/home/x/data/7952987A/saves", "7952987A")]
    [InlineData(@"C:\x\data\7952987a\saves\", "7952987a")]
    [InlineData("/home/x/data/notatitle/saves", null)]   // a folder named otherwise is no title id
    [InlineData("/home/x/data/7952987A", null)]          // not a saves folder
    public void The_title_id_of_a_saves_folder(string? saves, string? title) => Assert.Equal(title, SaveFolders.TitleOf(saves));

    [Fact]
    public void With_several_title_folders_the_games_own_is_used()
    {
        Directory.CreateDirectory(Path.Combine(Data, "1234ABCD"));
        Directory.CreateDirectory(Path.Combine(Data, "7952987A"));
        Assert.Equal(Path.Combine(Data, "7952987A", "saves"), SaveFolders.SavesToCreate(Data));
    }
}
