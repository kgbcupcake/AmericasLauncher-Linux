// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A fork of VODKA runs from a folder that looks like VODKA's: its own exe and shaders, links to the rest.</summary>
public sealed class ForkRunFolderTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();
    private string Base => Path.Combine(_root.FullName, "CNF-Vodka");
    private string Run => Path.Combine(_root.FullName, "CNF-custom-1");
    private string Build => Path.Combine(_root.FullName, "source", "target", "release");
    private string Shaders => Path.Combine(_root.FullName, "source", "target", "shader-replace");

    public ForkRunFolderTests()
    {
        foreach (var dir in new[] { "data", "mods", "plugins", "logs", "shader-replace" }) Directory.CreateDirectory(Path.Combine(Base, dir));
        File.WriteAllText(Path.Combine(Base, "vodka.exe"), "upstream");
        File.WriteAllText(Path.Combine(Base, "xinput1_4.dll"), "vise loader");
        File.WriteAllText(Path.Combine(Base, "mods", "Kerosene.asi"), "mod");
        File.WriteAllText(Path.Combine(Base, "plugins", "ExtendedShops.asi"), "plugin");
        Directory.CreateDirectory(Path.Combine(Base, "scripts", "lib"));
        Directory.CreateDirectory(Path.Combine(Base, "scripts", ".data"));
        File.WriteAllText(Path.Combine(Base, "scripts", "real_garages.luau"), "local Data = require(\"real_garages_data\")");
        File.WriteAllText(Path.Combine(Base, "scripts", "lib", "real_garages_data.luau"), "return {}");
        File.WriteAllText(Path.Combine(Base, "scripts", ".data", "drug_orders.json"), "{\"sales\":94}");
        Directory.CreateDirectory(Build);
        Directory.CreateDirectory(Shaders);
        File.WriteAllText(Path.Combine(Build, "vodka.exe"), "fork build");
    }

    public void Dispose()
    {
        if (Directory.Exists(Run)) ForkRunFolder.Remove(Run);
        _root.Delete(recursive: true);
    }

    private string Sync() => ForkRunFolder.Sync(Base, Run, Path.Combine(Build, "vodka.exe"), Shaders, _ => { });

    [Fact]
    public void The_fork_runs_its_own_exe_beside_the_base_runner_files()
    {
        if (OperatingSystem.IsWindows()) return;   // links need no rights on Linux, the launcher's platform here
        var exe = Sync();
        Assert.Equal(Path.Combine(Run, "vodka.exe"), exe);
        Assert.Equal("fork build", File.ReadAllText(exe));
        Assert.Null(new FileInfo(exe).LinkTarget);
        // What Windows loads from beside the exe, and the plugins VISE loads, are the base runner's.
        Assert.Equal(Path.Combine(Base, "xinput1_4.dll"), new FileInfo(Path.Combine(Run, "xinput1_4.dll")).LinkTarget);
        Assert.Equal("plugin", File.ReadAllText(Path.Combine(Run, "plugins", "ExtendedShops.asi")));
        Assert.Equal("mod", File.ReadAllText(Path.Combine(Run, "mods", "Kerosene.asi")));
        // Its shaders are its build's, its logs its own.
        Assert.Equal(Shaders, new FileInfo(Path.Combine(Run, "shader-replace")).LinkTarget);
        Assert.Null(new FileInfo(Path.Combine(Run, "logs")).LinkTarget);
    }

    [Fact]
    public void A_save_written_in_the_fork_lands_in_the_base_runner()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        File.WriteAllText(Path.Combine(Run, "data", "save1"), "progress");
        Assert.Equal("progress", File.ReadAllText(Path.Combine(Base, "data", "save1")));
    }

    [Fact]
    public void New_mods_are_linked_and_deleted_ones_unlinked_on_the_next_start()
    {
        if (OperatingSystem.IsWindows()) return;
        File.WriteAllText(Path.Combine(Base, "vise_core.dll"), "core");
        Sync();
        File.Delete(Path.Combine(Base, "vise_core.dll"));
        File.WriteAllText(Path.Combine(Base, "SDL3.dll"), "sdl");
        Sync();
        Assert.False(Path.Exists(Path.Combine(Run, "vise_core.dll")));
        Assert.Null(new FileInfo(Path.Combine(Run, "vise_core.dll")).LinkTarget);
        Assert.Equal("sdl", File.ReadAllText(Path.Combine(Run, "SDL3.dll")));
    }

    [Fact]
    public void A_new_build_replaces_the_copied_exe()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        File.WriteAllText(Path.Combine(Build, "vodka.exe"), "fork build 2, longer");
        Assert.Equal("fork build 2, longer", File.ReadAllText(Sync()));
    }

    [Fact]
    public void Removing_the_run_folder_keeps_the_base_runner_files()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        ForkRunFolder.Remove(Run);
        Assert.False(Directory.Exists(Run));
        Assert.True(File.Exists(Path.Combine(Base, "mods", "Kerosene.asi")));
        Assert.True(File.Exists(Path.Combine(Base, "xinput1_4.dll")));
        Assert.True(File.Exists(Path.Combine(Shaders, "..", "release", "vodka.exe")));
    }

    [Fact]
    public void Run_folders_are_not_installs_of_their_own()
    {
        Assert.True(ForkRunFolder.IsRunFolder(ForkRunFolder.FolderName("custom-a604d617578e49c599ab3ddd4823d40f")));
        Assert.False(ForkRunFolder.IsRunFolder("CNF-Vodka"));
    }

    [Fact]
    public void Lua_module_folders_are_real_folders_of_hard_links_so_VISE_can_require_from_them()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        var scripts = Path.Combine(Run, "scripts");
        var module = Path.Combine(scripts, "lib", "real_garages_data.luau");
        // No link anywhere on the module's path: VISE refuses to require() through one.
        Assert.Null(new FileInfo(scripts).LinkTarget);
        Assert.Null(new FileInfo(Path.Combine(scripts, "lib")).LinkTarget);
        Assert.Null(new FileInfo(module).LinkTarget);
        Assert.Equal("return {}", File.ReadAllText(module));
        // A hard link: a change made in place is the base runner's too.
        using (var stream = new FileStream(module, FileMode.Open, FileAccess.Write)) stream.Write("return {1}"u8);
        Assert.Equal("return {1}", File.ReadAllText(Path.Combine(Base, "scripts", "lib", "real_garages_data.luau")));
        // The scripts' saved state stays shared.
        Assert.Equal(Path.Combine(Base, "scripts", ".data"), new FileInfo(Path.Combine(scripts, ".data")).LinkTarget);
    }

    [Fact]
    public void A_run_folder_from_before_mirroring_gets_real_module_folders()
    {
        if (OperatingSystem.IsWindows()) return;
        Directory.CreateDirectory(Run);
        Directory.CreateSymbolicLink(Path.Combine(Run, "scripts"), Path.Combine(Base, "scripts"));
        Sync();
        Assert.Null(new FileInfo(Path.Combine(Run, "scripts")).LinkTarget);
        Assert.True(File.Exists(Path.Combine(Base, "scripts", "real_garages.luau")));   // unlinking never touched the base runner's files
    }

    [Fact]
    public void A_script_removed_from_the_base_runner_goes_and_a_file_made_during_play_is_kept()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        File.Delete(Path.Combine(Base, "scripts", "real_garages.luau"));
        File.WriteAllText(Path.Combine(Run, "scripts", "new_state.json"), "made in game");
        Sync();
        Assert.False(File.Exists(Path.Combine(Run, "scripts", "real_garages.luau")));
        Assert.Equal("made in game", File.ReadAllText(Path.Combine(Base, "scripts", "new_state.json")));
        Assert.Equal("made in game", File.ReadAllText(Path.Combine(Run, "scripts", "new_state.json")));
        Sync();   // a second start keeps it where it now is
        Assert.True(File.Exists(Path.Combine(Base, "scripts", "new_state.json")));
    }

    [Fact]
    public void Removing_the_run_folder_keeps_the_base_runner_scripts_and_their_state()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        ForkRunFolder.Remove(Run);
        Assert.Equal("return {}", File.ReadAllText(Path.Combine(Base, "scripts", "lib", "real_garages_data.luau")));
        Assert.Equal("{\"sales\":94}", File.ReadAllText(Path.Combine(Base, "scripts", ".data", "drug_orders.json")));
    }

    [Fact]
    public void A_mirrored_folder_holds_exactly_the_base_runner_files()
    {
        if (OperatingSystem.IsWindows()) return;
        Sync();
        Sync();
        // LeonidaExchange refused to load with a file of the launcher's in its folder.
        static string[] Names(string dir) => Directory.EnumerateFileSystemEntries(dir, "*", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(dir, p)).Where(p => !p.StartsWith(".data")).Order().ToArray();
        Assert.Equal(Names(Path.Combine(Base, "scripts")), Names(Path.Combine(Run, "scripts")));
    }
}
