// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A local sweep of the whole Portwatch catalog: SWEEP_LIST=file writes every downloadable mod (id, repo); SWEEP_DIR=dir
/// runs every release file found under dir/&lt;id&gt;/ through the installer's checks and writes dir/report.tsv.
/// </summary>
public sealed class CatalogSweepTests
{
    [Fact]
    public async Task List()
    {
        var file = Environment.GetEnvironmentVariable("SWEEP_LIST");
        if (file == null) return;
        var catalog = await new PortwatchClient().FetchAsync(CancellationToken.None);
        await File.WriteAllLinesAsync(file, catalog.Mods.Where(m => m.CanCheckRelease).Select(m => m.Id + "\t" + m.Repo + "\t" + m.Name));
    }

    [Fact]
    public void Prepare_every_release()
    {
        var dir = Environment.GetEnvironmentVariable("SWEEP_DIR");
        if (dir == null) return;
        var root = Directory.CreateTempSubdirectory("al-sweep-").FullName;
        try
        {
            var report = new List<string>();
            foreach (var mod in Directory.GetDirectories(dir).Order())
            foreach (var asset in Directory.GetFiles(mod).Order())
            {
                var name = Path.GetFileName(asset);
                if (Path.GetExtension(name).ToLowerInvariant() is not (".zip" or ".asi" or ".dll" or ".luau")) continue;
                var runner = Runner(Path.Combine(root, Path.GetFileName(mod) + "-" + name));
                string result;
                try
                {
                    using var file = File.OpenRead(asset);
                    using var package = PortwatchPackage.Prepare(file, name, runner, CancellationToken.None);
                    result = "OK\t" + package.Paths.Count() + " files";
                }
                catch (Exception e) { result = "FAIL\t" + e.GetType().Name + ": " + e.Message.Replace("\n", " | "); }
                report.Add(Path.GetFileName(mod) + "\t" + name + "\t" + result);
            }
            File.WriteAllLines(Path.Combine(dir, "report.tsv"), report);
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static PortwatchRunner Runner(string root)
    {
        Directory.CreateDirectory(root);
        foreach (var name in new[] { "vodka.exe", "vise.ini", "vise_core.dll", "plugins/vise-luau.asi", "mods/ViceHook.dll" })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(root, name))!);
            File.WriteAllText(Path.Combine(root, name), "x");
        }
        if (Environment.GetEnvironmentVariable("SWEEP_VICEHOOK") is { } vh) File.Copy(vh, Path.Combine(root, "mods", "ViceHook.dll"), true);
        return new PortwatchRunner("vodka", "VODKA", Path.Combine(root, "vodka.exe"), Path.Combine(root, "mods"));
    }
}
