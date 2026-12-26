// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>AmericasM's setup comes only from the project's own release (git.gtahub.st by default), signed or with its SHA256SUMS.txt.</summary>
[Collection("MultiplayerRepo")]
public sealed class AmericasMPackageTests
{
    private const string Dl = "https://git.gtahub.st/Vonsek/AmericasM/releases/download/";

    private static string Asset(string name, string url, long size = 1000) => $$"""{"name":"{{name}}","size":{{size}},"browser_download_url":"{{url}}"}""";

    private static JsonElement Release(string tag, params string[] assets) =>
        JsonDocument.Parse($$"""{"tag_name":"{{tag}}","assets":[{{string.Join(",", assets)}}]}""").RootElement;

    [Fact]
    public void The_setup_and_the_sums_are_picked()
    {
        // As v3.6.0 lists them: the server archives and the plugin beside the setup.
        var r = AmericasMPackage.FromLatest(Release("v3.6.0",
            Asset("americasm-linux-x86_64.tar.gz", Dl + "v3.6.0/americasm-linux-x86_64.tar.gz"),
            Asset("AmericasM-Setup.exe", Dl + "v3.6.0/AmericasM-Setup.exe", 5685760),
            Asset("AmericasM-Setup.exe.sig.json", Dl + "v3.6.0/AmericasM-Setup.exe.sig.json"),
            Asset("americasm.asi", Dl + "v3.6.0/americasm.asi"),
            Asset("SHA256SUMS-servers.txt", Dl + "v3.6.0/SHA256SUMS-servers.txt"),
            Asset("SHA256SUMS.txt", Dl + "v3.6.0/SHA256SUMS.txt")));

        Assert.NotNull(r);
        Assert.Equal("v3.6.0", r!.Tag);
        Assert.Equal(5685760, r.Size);
        Assert.Equal(Dl + "v3.6.0/AmericasM-Setup.exe", r.SetupUrl);
        Assert.Equal(Dl + "v3.6.0/SHA256SUMS.txt", r.SumsUrl);
    }

    [Fact]
    public void A_signed_setup_without_sums_is_picked()
    {
        // git.gtahub.st/Vonsek/AmericasM v5.1.1: SHA256SUMS.txt lists only the server zip; the setup is signed instead.
        var r = AmericasMPackage.FromLatest(Release("v5.1.1",
            Asset("AmericasM-Setup.exe", Dl + "v5.1.1/AmericasM-Setup.exe", 9671168),
            Asset("AmericasM-Setup.exe.sig.json", Dl + "v5.1.1/AmericasM-Setup.exe.sig.json")));
        Assert.NotNull(r);
        Assert.Null(r!.SumsUrl);
        Assert.Equal(Dl + "v5.1.1/AmericasM-Setup.exe.sig.json", r.SigUrl);
    }

    [Fact]
    public void A_signature_from_elsewhere_is_refused() =>
        Assert.Null(AmericasMPackage.FromLatest(Release("v1",
            Asset("AmericasM-Setup.exe", Dl + "v1/AmericasM-Setup.exe"),
            Asset("AmericasM-Setup.exe.sig.json", "https://example.com/AmericasM-Setup.exe.sig.json"))));

    [Fact]
    public void A_setup_without_sums_or_from_elsewhere_is_refused()
    {
        Assert.Null(AmericasMPackage.FromLatest(Release("v1", Asset("AmericasM-Setup.exe", Dl + "v1/AmericasM-Setup.exe"))));
        Assert.Null(AmericasMPackage.FromLatest(Release("v1",
            Asset("AmericasM-Setup.exe", "https://example.com/AmericasM-Setup.exe"),
            Asset("SHA256SUMS.txt", Dl + "v1/SHA256SUMS.txt"))));
    }

    [Fact]
    public void The_install_is_found_in_the_prefix_users_local_appdata()
    {
        var prefix = Directory.CreateTempSubdirectory("americasm-prefix-").FullName;
        try
        {
            Assert.Null(AmericasMPackage.InstalledExe(prefix));
            var dir = Path.Combine(prefix, "drive_c", "users", "steamuser", "AppData", "Local", "AmericasM", "AmericasM.app");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "AmericasM.exe"), "");
            Assert.Equal(Path.Combine(dir, "AmericasM.exe"), AmericasMPackage.InstalledExe(prefix));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }

    [Fact]
    public void The_install_is_found_where_install_path_txt_points()
    {
        // As AmericasM 3.6.2's setup left it on VODKA: AmericasM.exe in the runner's folder, AmericasM.app without it.
        var prefix = Directory.CreateTempSubdirectory("americasm-prefix-").FullName;
        try
        {
            var local = Path.Combine(prefix, "drive_c", "users", "steamuser", "AppData", "Local");
            Directory.CreateDirectory(Path.Combine(local, "AmericasM", "AmericasM.app"));
            File.WriteAllText(Path.Combine(local, "AmericasM", "install_path.txt"), "C:\\users\\steamuser\\AppData\\Local\\CNF-Vodka\r\n");
            Assert.Null(AmericasMPackage.InstalledExe(prefix));
            Directory.CreateDirectory(Path.Combine(local, "CNF-Vodka"));
            File.WriteAllText(Path.Combine(local, "CNF-Vodka", "AmericasM.exe"), "");

            Assert.Equal(Path.Combine(local, "CNF-Vodka", "AmericasM.exe"), AmericasMPackage.InstalledExe(prefix));
            Assert.Equal(Path.Combine(local, "AmericasM"), AmericasMPackage.DataFolder(prefix));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }

    [Fact]
    public void Windows_paths_are_read_inside_the_prefix()
    {
        Assert.Equal("/p/drive_c/users/x", AmericasMPackage.HostPath(@"C:\users\x", "/p"));
        Assert.Equal("/home/u/Games", AmericasMPackage.HostPath(@"Z:\home\u\Games", "/p"));
        Assert.Null(AmericasMPackage.HostPath(@"D:\Games", "/p"));
        Assert.Null(AmericasMPackage.HostPath(@"C:\users\..\..\etc", "/p"));
        Assert.Null(AmericasMPackage.HostPath("relative", "/p"));
    }
}
