// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class RunnerBuildStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-builds-" + Guid.NewGuid().ToString("N"));
    private readonly string _game;
    private readonly string _exe;

    public RunnerBuildStoreTests()
    {
        _game = Path.Combine(_root, "game");
        Directory.CreateDirectory(_game);
        _exe = Path.Combine(_game, "darner.exe");
    }

    public void Dispose() => Directory.Delete(_root, true);

    private RunnerBuildStore Store() => new(Path.Combine(_root, "store"));

    private string FileWith(string name, string content)
    {
        var path = Path.Combine(_root, name);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void The_same_file_twice_is_one_build()
    {
        var store = Store();
        var a = store.Add(FileWith("a.exe", "one"), "first", "file");
        var again = store.Add(FileWith("copy.exe", "one"), "second", "file");
        Assert.Same(a, again);
        Assert.Equal("first", Assert.Single(store.Builds).Name);
    }

    [Fact]
    public void Two_builds_never_share_a_name()
    {
        var store = Store();
        store.Add(FileWith("a.exe", "one"), "test", "file");
        Assert.Equal("Test (2)", store.Add(FileWith("b.exe", "two"), "Test", "file").Name);
    }

    [Fact]
    public void Use_puts_the_build_in_place_and_keeps_the_exe_that_was_there()
    {
        File.WriteAllText(_exe, "by hand");
        var store = Store();
        var build = store.Add(FileWith("new.exe", "new build"), "new", "file");
        Assert.Null(store.ActiveFor(_exe));

        store.Activate(build, _exe, "what was there");

        Assert.Equal("new build", File.ReadAllText(_exe));
        Assert.Same(build, store.ActiveFor(_exe));
        var kept = Assert.Single(store.Builds, b => b.Name == "what was there");
        Assert.Equal("found", kept.Source);
        Assert.Equal("by hand", File.ReadAllText(store.FileOf(kept)));
        Assert.Same(kept, store.Previous);
        Assert.False(File.Exists(_exe + ".part"));
    }

    [Fact]
    public void Roll_back_goes_to_the_build_used_before_and_back_again()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        var two = store.Add(FileWith("2.exe", "two"), "two", "file");
        store.Activate(one, _exe, "");
        store.Activate(two, _exe, "");
        Assert.Same(one, store.Previous);

        store.Activate(store.Previous!, _exe, "");

        Assert.Equal("one", File.ReadAllText(_exe));
        Assert.Same(two, store.Previous);
    }

    [Fact]
    public void Using_the_build_in_use_changes_nothing()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        var two = store.Add(FileWith("2.exe", "two"), "two", "file");
        store.Activate(one, _exe, "");
        store.Activate(two, _exe, "");
        store.Activate(two, _exe, "");
        Assert.Same(one, store.Previous);
    }

    [Fact]
    public void A_download_over_the_exe_keeps_the_old_one_for_roll_back()
    {
        File.WriteAllText(_exe, "old release");
        var store = Store();
        store.KeepBeforeReplace(_exe, "old");
        File.WriteAllText(_exe, "new release");
        var added = store.Add(_exe, "v2", "release", "v2");

        Assert.Equal("old", store.Previous?.Name);
        Assert.Same(added, store.ActiveFor(_exe));
        Assert.Equal("v2", added.Tag);
    }

    [Fact]
    public void A_found_build_takes_the_name_of_the_release_it_turns_out_to_be()
    {
        File.WriteAllText(_exe, "release bytes");
        var store = Store();
        var found = store.Add(_exe, "darner.exe of 4 Dec", "found");
        var same = store.Add(FileWith("dl.exe", "release bytes"), "v2026.12.03.02", "release", "v2026.12.03.02");
        Assert.Same(found, same);
        Assert.Equal(("v2026.12.03.02", "release", "v2026.12.03.02"), (found.Name, found.Source, found.Tag));
    }

    [Fact]
    public void Notes_and_builds_are_still_there_after_a_restart()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        var two = store.Add(FileWith("2.exe", "two"), "two", "file");
        store.Activate(one, _exe, "");
        store.Activate(two, _exe, "");
        var when = new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc);
        store.MarkPreloaded(two, when);
        store.MarkRun(two, when, TimeSpan.FromMinutes(41.6));
        store.Rename(one, "the good one");

        var again = Store();

        Assert.Equal(2, again.Builds.Count);
        var active = again.ActiveFor(_exe)!;
        Assert.Equal(("two", when, 42), (active.Name, active.PreloadedUtc, active.LastRunMinutes));
        Assert.Equal("the good one", again.Previous?.Name);
        Assert.Null(again.Previous?.PreloadedUtc);
    }

    [Fact]
    public void A_build_whose_file_is_gone_is_dropped_from_the_list()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        store.Add(FileWith("2.exe", "two"), "two", "file");
        File.Delete(store.FileOf(one));
        Assert.Equal("two", Assert.Single(Store().Builds).Name);
    }

    [Fact]
    public void Delete_removes_the_copy_and_forgets_it_as_the_one_to_roll_back_to()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        var two = store.Add(FileWith("2.exe", "two"), "two", "file");
        store.Activate(one, _exe, "");
        store.Activate(two, _exe, "");
        var file = store.FileOf(one);

        store.Remove(one);

        Assert.False(File.Exists(file));
        Assert.Null(store.Previous);
        Assert.Equal("two", File.ReadAllText(_exe));
    }

    [Fact]
    public void A_changed_exe_is_hashed_again()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        store.Activate(one, _exe, "");
        Assert.Same(one, store.ActiveFor(_exe));
        File.WriteAllText(_exe, "something else, longer");
        Assert.Null(store.ActiveFor(_exe));
    }

    [Fact]
    public void A_named_copy_in_the_game_folder_becomes_a_build_and_names_the_exe_in_use()
    {
        File.WriteAllText(_exe, "src 4");
        var store = Store();
        var active = store.Add(_exe, "darner.exe of 4 Dec 01:42", "found");
        var copy = Path.Combine(_game, "darner-marie-src-4.exe");
        File.WriteAllText(copy, "src 4");

        Assert.Same(active, store.AddFromFolder(copy, "marie-src-4"));
        Assert.Equal(("marie-src-4", "file"), (active.Name, active.Source));
        Assert.Equal("marie-src-3", store.AddFromFolder(FileWith("darner-marie-src-3.exe", "src 3"), "marie-src-3")?.Name);
        Assert.Equal(2, store.Builds.Count);
    }

    [Fact]
    public void A_deleted_build_is_not_brought_back_from_the_game_folder_but_can_be_added_again()
    {
        var copy = FileWith("darner-old.exe", "old");
        var store = Store();
        store.Remove(store.AddFromFolder(copy, "old")!);

        Assert.Null(Store().AddFromFolder(copy, "old"));
        var again = Store();
        Assert.Equal("old", again.Add(copy, "old", "file").Name);
        Assert.NotNull(Store().AddFromFolder(copy, "old"));
    }

    [Fact]
    public void The_preloaded_mark_can_be_set_by_hand_and_taken_away()
    {
        var store = Store();
        var one = store.Add(FileWith("1.exe", "one"), "one", "file");
        store.MarkPreloaded(one, new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc));
        Assert.NotNull(Assert.Single(Store().Builds).PreloadedUtc);
        var again = Store();
        again.MarkPreloaded(again.Builds[0], null);
        Assert.Null(Assert.Single(Store().Builds).PreloadedUtc);
    }

    [Fact]
    public void A_build_placed_for_a_preload_is_put_back_even_by_the_next_launcher()
    {
        var store = Store();
        var mine = store.Add(FileWith("mine.exe", "the build in use"), "mine", "file");
        var fresh = store.Add(FileWith("new.exe", "a new build"), "new", "file");
        store.Activate(mine, _exe, "");
        var previous = store.Previous;

        store.Place(fresh, _exe, mine);
        Assert.Equal("a new build", File.ReadAllText(_exe));
        Assert.Same(previous, store.Previous);   // Roll back still goes where it went

        // The launcher ended here. The next one finds what is left to do.
        var next = Store();
        Assert.Equal("mine", next.PendingPutBack?.Name);
        Assert.Equal("mine", next.PutBack(_exe)?.Name);
        Assert.Equal("the build in use", File.ReadAllText(_exe));
        Assert.Null(next.PendingPutBack);
        Assert.Null(Store().PendingPutBack);
        Assert.Null(next.PutBack(_exe));   // nothing left: the exe stays as it is
        Assert.Equal("the build in use", File.ReadAllText(_exe));
    }

    [Fact]
    public void Nothing_is_put_back_when_no_build_was_in_use_or_it_was_deleted()
    {
        var store = Store();
        var fresh = store.Add(FileWith("new.exe", "a new build"), "new", "file");
        store.Place(fresh, _exe, null);
        Assert.Null(store.PendingPutBack);

        var mine = store.Add(FileWith("mine.exe", "the build in use"), "mine", "file");
        store.Place(fresh, _exe, mine);
        store.Remove(mine);
        Assert.Null(Store().PutBack(_exe));
        Assert.Equal("a new build", File.ReadAllText(_exe));
    }
}
