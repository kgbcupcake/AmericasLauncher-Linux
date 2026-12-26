// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>Upstream v3.4.8: Leonida Exchange's install and delete, the download progress text and custom runner exes.</summary>
public sealed class UpstreamV348Tests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-v348-").FullName;
    private readonly string _runner = "test-" + Guid.NewGuid().ToString("N");

    public void Dispose()
    {
        try { LeonidaPackage.Delete(_runner); } catch (IOException) { }
        Directory.Delete(_root, recursive: true);
    }

    private string Put(string relative, string text)
    {
        var path = Path.Combine(_root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
        return path;
    }

    private static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    /// <summary>A package laid out as the 1.1.1 release: runtime files listed in SHA256SUMS.txt (with backslashes), scripts.</summary>
    private string Package()
    {
        var sums = new StringBuilder();
        foreach (var rel in new[] { "xinput1_4.dll", "vise.ini", "vise-bundle.json", "vise_core.dll", "vise-luau.asi",
                     @"plugins\LeonidaExchange.asi", @"profiles\1.0.2.1.json", @"profiles\natives.1.0.2.1.json" })
        {
            // VISE's real loader carries its proxy marker (ViseBundle.IsViseLoader).
            var text = rel == "vise-bundle.json" ? "{\"version\":\"0.6.0\",\"target_build\":\"1.0.2.1\"}"
                : rel == "xinput1_4.dll" ? "package xinput1_4.dll vise_xinput_proxy_marker" : "package " + rel;
            Put(Path.Combine("pkg", "runtime", rel.Replace('\\', '/')), text);
            sums.Append(Hash(text)).Append("  ").Append(rel).Append('\n');
        }
        Put("pkg/runtime/SHA256SUMS.txt", sums.ToString());
        Put("pkg/Install.ps1", "# the author's installer");
        Put("pkg/scripts/leonida_exchange.luau", "main");
        Put("pkg/scripts/leonida_exchange/icon.png", "icon");
        Put("pkg/scripts/lib/lx_market.luau", "market");
        Put("pkg/scripts/lib/lx_buy.wav", "buy");
        Put("pkg/scripts/lib/readme.txt", "not copied");
        return Path.Combine(_root, "pkg");
    }

    [Fact]
    public void Leonida_installs_keeps_vise_ini_and_delete_puts_back_what_it_replaced()
    {
        var package = Package();
        var runner = Path.Combine(_root, "runner");
        Put("runner/vise.ini", "mine");
        Put("runner/plugins/LeonidaExchange.asi", "older");
        Put("runner/scripts/leonida_exchange.luau", "older script");   // an earlier Leonida: its runtime may be replaced

        LeonidaPackage.Install(package, _runner, runner, "v1.1.1", _ => { });

        Assert.Equal("mine", File.ReadAllText(Path.Combine(runner, "vise.ini")));
        Assert.Equal("package vise-luau.asi", File.ReadAllText(Path.Combine(runner, "plugins", "vise-luau.asi")));
        Assert.Equal(@"package plugins\LeonidaExchange.asi", File.ReadAllText(Path.Combine(runner, "plugins", "LeonidaExchange.asi")));
        Assert.True(File.Exists(Path.Combine(runner, "LeonidaExchange", "lib", "lx_buy.wav")));
        Assert.False(File.Exists(Path.Combine(runner, "LeonidaExchange", "lib", "readme.txt")));
        Assert.True(File.Exists(Path.Combine(runner, "LeonidaExchange", "leonida_exchange.luau")));
        Assert.Equal("v1.1.1", LeonidaPackage.LoadManifest(_runner)!.Tag);

        // A second install (Update) changes nothing and keeps what was there before the first.
        LeonidaPackage.Install(package, _runner, runner, "v1.1.1", _ => { });
        Put("runner/LeonidaExchange.history", "trades");

        LeonidaPackage.Delete(_runner);
        Assert.Equal("older", File.ReadAllText(Path.Combine(runner, "plugins", "LeonidaExchange.asi")));
        Assert.Equal("mine", File.ReadAllText(Path.Combine(runner, "vise.ini")));
        Assert.True(File.Exists(Path.Combine(runner, "vise_core.dll")));   // VISE stays for the other mods
        Assert.False(File.Exists(Path.Combine(runner, "LeonidaExchange", "lib", "lx_market.luau")));
        Assert.True(File.Exists(Path.Combine(runner, "LeonidaExchange.history")));
        Assert.Null(LeonidaPackage.LoadManifest(_runner));
    }

    [Fact]
    public void Leonida_refuses_another_loader_or_vise_and_changes_nothing()
    {
        var package = Package();
        Put("loader/xinput1_4.dll", "someone else's loader");
        Assert.Throws<InvalidOperationException>(() => LeonidaPackage.Install(package, _runner, Path.Combine(_root, "loader"), "v1", _ => { }));
        Assert.Single(Directory.GetFileSystemEntries(Path.Combine(_root, "loader")));

        Put("vise/vise_core.dll", "another VISE");
        Assert.Throws<InvalidOperationException>(() => LeonidaPackage.Install(package, _runner, Path.Combine(_root, "vise"), "v1", _ => { }));

        Put("old/vise-bundle.json", "{\"version\":\"0.4.0\",\"target_build\":\"1.0.2.1\"}");
        Assert.Throws<InvalidOperationException>(() => LeonidaPackage.Install(package, _runner, Path.Combine(_root, "old"), "v1", _ => { }));
        Assert.Null(LeonidaPackage.LoadManifest(_runner));
    }

    [Fact]
    public void Leonida_on_a_newer_VISE_installs_only_its_own_files_and_delete_keeps_VISE()
    {
        var package = Package();
        var vodka = Path.Combine(_root, "vodka");
        // The official VISE 0.8.0, with Kerosene's ViceHook in mods (VISE leaves its bridge out then).
        Put("vodka/vise-bundle.json", "{\"version\":\"0.8.0\",\"target_build\":\"1.0.2.1\"}");
        Put("vodka/vise_core.dll", "vise 0.8");
        Put("vodka/xinput1_4.dll", "vise 0.8 loader vise_xinput_proxy_marker");
        Put("vodka/plugins/vise-luau.asi", "luau 0.8");
        Put("vodka/mods/ViceHook.dll", "kerosene vicehook");
        Assert.Equal(new Version(0, 8, 0), ViseBundle.InstalledVersion(vodka));

        LeonidaPackage.Install(package, _runner, vodka, "v1.1.1", _ => { });
        Assert.Equal("vise 0.8", File.ReadAllText(Path.Combine(vodka, "vise_core.dll")));
        Assert.Equal("vise 0.8 loader vise_xinput_proxy_marker", File.ReadAllText(Path.Combine(vodka, "xinput1_4.dll")));
        Assert.Equal("luau 0.8", File.ReadAllText(Path.Combine(vodka, "plugins", "vise-luau.asi")));
        Assert.True(File.Exists(Path.Combine(vodka, "plugins", "LeonidaExchange.asi")));
        Assert.True(File.Exists(Path.Combine(vodka, "LeonidaExchange", "lib", "lx_market.luau")));
        Assert.False(File.Exists(Path.Combine(vodka, "profiles", "1.0.2.1.json")));

        LeonidaPackage.Delete(_runner);
        Assert.False(File.Exists(Path.Combine(vodka, "plugins", "LeonidaExchange.asi")));
        Assert.False(File.Exists(Path.Combine(vodka, "LeonidaExchange", "leonida_exchange.luau")));
        Assert.True(File.Exists(Path.Combine(vodka, "vise_core.dll")));
        Assert.True(LeonidaPackage.HasViseLoader(vodka));
    }

    [Fact]
    public void Delete_of_an_older_full_install_keeps_the_shared_VISE_files()
    {
        var package = Package();
        var runner = Path.Combine(_root, "old");
        LeonidaPackage.Install(package, _runner, runner, "v1.1.1", _ => { });   // no VISE there: the package's own 0.6.0 runtime
        Assert.True(LeonidaPackage.HasViseLoader(runner));
        LeonidaPackage.Delete(_runner);
        Assert.False(File.Exists(Path.Combine(runner, "plugins", "LeonidaExchange.asi")));
        Assert.True(File.Exists(Path.Combine(runner, "vise_core.dll")));
    }

    [Fact]
    public void A_VISE_bundle_is_found_in_its_folder()
    {
        Put("bundle/VISE-Runner-Bundle-0.8.0-windows-x64/tools/vise-manage.py", "x");
        Assert.Equal(Path.Combine(_root, "bundle", "VISE-Runner-Bundle-0.8.0-windows-x64"), ViseBundle.BundleRoot(Path.Combine(_root, "bundle")));
        var psi = ViseBundle.InstallStartInfo("python3", "/b", "/runner", disableBundledViceHook: true);
        Assert.Equal(["-I", Path.Combine("/b", "tools", "vise-manage.py"), "install", "--target", "/runner", "--bundle", "/b", "--platform", "windows", "--disable-bundled-vicehook"], psi.ArgumentList);
        Assert.Null(ViseBundle.InstalledVersion(Path.Combine(_root, "nothing")));
    }

    [Fact]
    public void Leonida_refuses_a_package_that_does_not_match_its_sums()
    {
        var package = Package();
        File.WriteAllText(Path.Combine(package, "runtime", "vise_core.dll"), "changed");
        Assert.Throws<InvalidDataException>(() => LeonidaPackage.Install(package, _runner, Path.Combine(_root, "runner"), "v1", _ => { }));
        Assert.False(Directory.Exists(Path.Combine(_root, "runner")));
    }

    [Fact]
    public void Download_progress_shows_percentage_size_and_smoothed_speed()
    {
        const long MB = 1024 * 1024;
        Assert.Equal("0% (0 B / 800 MB)", DownloadProgress.Describe(0, 800 * MB, 0));
        Assert.Equal("(5 MB)", DownloadProgress.Describe(5 * MB, 0, 0));
        Assert.StartsWith("100% ", DownloadProgress.Describe(900 * MB, 800 * MB, 0));

        var now = TimeSpan.Zero;
        var shown = new List<string>();
        var progress = new DownloadProgress(shown.Add, () => now);
        progress.Report(0, 100 * MB);
        now = TimeSpan.FromMilliseconds(100);
        progress.Report(1 * MB, 100 * MB);
        Assert.Single(shown);
        now = TimeSpan.FromSeconds(1);
        progress.Report(10 * MB, 100 * MB);
        Assert.Equal("10% (10 MB / 100 MB, 10 MB/s)", shown[^1]);
    }

    [Fact]
    public void A_custom_runner_named_like_its_repository_is_found()
    {
        var repos = new Dictionary<string, string> { ["custom2"] = "https://github.com/recompdev/tequila.git/" };
        foreach (var name in new[] { "tequila.exe", "tequila-launcher.exe", "SDL3.dll" }) Put(Path.Combine("own", name), "x");
        var own = InstallFinder.Find("custom2", Path.Combine(_root, "own"), repos);
        Assert.Equal(Path.Combine(_root, "own", "tequila.exe"), own?.Exe);
        Assert.Null(InstallFinder.Find("custom", Path.Combine(_root, "own"), repos));
        Assert.Equal(["tequila.exe"], InstallFinder.Programs(Path.Combine(_root, "own")).Select(Path.GetFileName));
        Put("other/setup.exe", "x");
        Assert.Empty(InstallFinder.Programs(Path.Combine(_root, "other")));
    }
}
