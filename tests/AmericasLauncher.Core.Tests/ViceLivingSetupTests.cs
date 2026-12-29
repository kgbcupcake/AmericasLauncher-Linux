// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class ViceLivingSetupTests
{
    [Fact]
    public void Existing_creator_release_extracts_with_the_expected_layout()
    {
        var archive = Environment.GetEnvironmentVariable("VICE_LIVING_ZIP") ?? "/tmp/ViceLiving.zip";
        if (!File.Exists(archive)) return;
        var folder = Directory.CreateTempSubdirectory("al-vl-release-test-").FullName;
        try
        {
            using var source = File.OpenRead(archive);
            var names = ViceLivingSetup.Extract(source, folder, CancellationToken.None);
            Assert.Contains("mods/ViceLiving.asi", names);
            Assert.Contains("scripts/vice_living_phone.luau", names);
            Assert.Contains("mods/ViceLiving/phone/app/index.html", names);
            Assert.True(names.Count > 9_000);
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [Fact]
    public void Official_layout_extracts_the_creator_installer_and_phone_script()
    {
        using var bytes = new MemoryStream();
        using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in new[] { "install.ps1", "mods/ViceLiving.asi", "plugins/ViceLivingLink.asi",
                         "scripts/vice_living_phone.luau", "mods/ViceLiving/phone/app/index.html", "link/leonida_account_link.luau",
                         "README.md" })
                using (var writer = new StreamWriter(zip.CreateEntry(name).Open())) writer.Write("ok");
        bytes.Position = 0;
        var folder = Directory.CreateTempSubdirectory("al-vl-test-").FullName;
        try
        {
            var names = ViceLivingSetup.Extract(bytes, folder, CancellationToken.None);
            Assert.Contains("scripts/vice_living_phone.luau", names);
            Assert.DoesNotContain("README.md", names);
            Assert.Equal("ok", File.ReadAllText(Path.Combine(folder, "scripts", "vice_living_phone.luau")));
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [Fact]
    public void A_release_without_the_phone_script_is_refused()
    {
        using var bytes = new MemoryStream();
        using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in new[] { "install.ps1", "mods/ViceLiving.asi", "plugins/ViceLivingLink.asi" })
                using (var writer = new StreamWriter(zip.CreateEntry(name).Open())) writer.Write("ok");
        bytes.Position = 0;
        var folder = Directory.CreateTempSubdirectory("al-vl-test-").FullName;
        try { Assert.Throws<InvalidDataException>(() => ViceLivingSetup.Extract(bytes, folder, CancellationToken.None)); }
        finally { Directory.Delete(folder, recursive: true); }
    }

    private static MemoryStream Release(int extraFiles)
    {
        var bytes = new MemoryStream();
        using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var name in new[] { "install.ps1", "mods/ViceLiving.asi", "plugins/ViceLivingLink.asi", "scripts/vice_living_phone.luau" })
                using (var writer = new StreamWriter(zip.CreateEntry(name).Open())) writer.Write("ok");
            for (var i = 0; i < extraFiles; i++)
                zip.CreateEntry($"mods/ViceLiving/data/{i}.txt", CompressionLevel.NoCompression);
        }
        bytes.Position = 0;
        return bytes;
    }

    /// <summary>v1.25 has 18,300 files: more than the old limit of 16,384, which refused it.</summary>
    [Fact]
    public void A_release_as_big_as_v1_25_installs()
    {
        using var bytes = Release(18_300);
        var folder = Directory.CreateTempSubdirectory("al-vl-big-").FullName;
        try { Assert.True(ViceLivingSetup.Extract(bytes, folder, CancellationToken.None).Count >= 18_300); }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [Fact]
    public void A_release_with_too_many_files_is_still_refused()
    {
        using var bytes = Release(ViceLivingSetup.MaxEntries);
        var folder = Directory.CreateTempSubdirectory("al-vl-huge-").FullName;
        try
        {
            var error = Assert.Throws<InvalidDataException>(() => ViceLivingSetup.Extract(bytes, folder, CancellationToken.None));
            Assert.Contains("Too many files", error.Message);
        }
        finally { Directory.Delete(folder, recursive: true); }
    }
}
