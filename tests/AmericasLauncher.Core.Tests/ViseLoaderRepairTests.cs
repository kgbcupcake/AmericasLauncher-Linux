using System.Security.Cryptography;
using System.Text.Json;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

public sealed class ViseLoaderRepairTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "vise-repair-test-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public void RestoresVerifiedBackupAndPreservesReplacedLoader()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(Path.Combine(_dir, "vise_core.dll"), "core");
        var loader = Path.Combine(_dir, "xinput1_4.dll");
        var vise = "proxy vise_xinput_proxy_marker v0.9.5";
        File.WriteAllText(loader, "other loader");
        File.WriteAllText(loader + ".backup-one", vise);
        File.WriteAllText(Path.Combine(_dir, ".vise-manage-manifest.json"), JsonSerializer.Serialize(new
        {
            files = new[] { new { path = "xinput1_4.dll", sha256 = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(vise))) } }
        }));

        Assert.True(ViseBundle.RepairLoaderFromManifest(_dir));
        Assert.Equal(vise, File.ReadAllText(loader));
        Assert.Equal("other loader", File.ReadAllText(Directory.GetFiles(_dir, "xinput1_4.dll.pre-vise-repair-*").Single()));
        Assert.False(ViseBundle.RepairLoaderFromManifest(_dir));
    }

    [Fact]
    public void RefusesUnverifiedBackup()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(Path.Combine(_dir, "vise_core.dll"), "core");
        var loader = Path.Combine(_dir, "xinput1_4.dll");
        File.WriteAllText(loader, "other loader");
        File.WriteAllText(loader + ".backup-one", "wrong backup");
        File.WriteAllText(Path.Combine(_dir, ".vise-manage-manifest.json"), JsonSerializer.Serialize(new
        {
            files = new[] { new { path = "xinput1_4.dll", sha256 = new string('a', 64) } }
        }));

        Assert.Throws<IOException>(() => ViseBundle.RepairLoaderFromManifest(_dir));
        Assert.Equal("other loader", File.ReadAllText(loader));
    }

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }
}
