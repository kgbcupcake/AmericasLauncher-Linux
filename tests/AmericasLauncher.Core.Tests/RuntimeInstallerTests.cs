using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

public sealed class RuntimeInstallerTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("runtime-test-").FullName;
    public void Dispose() { try { Directory.Delete(_dir, true); } catch (IOException) { } }

    private static string Hex(byte[] data) => Convert.ToHexString(SHA256.HashData(data));

    private const string Script = """
        $dlss = 'https://example.test/dlss'
        $runtimes = @{
            D3D12 = @{
                Label = 'Agility SDK'
                Folder = 'D3D12'
                Archive = 'https://example.test/a.nupkg'
                ArchiveSha256 = 'AAAA'
                Files = @(
                    (New-RuntimeFile 'D3D12Core.dll' '70A6D47D335B4A15180544C01A35B84474522A369DC582D85FE057313A3AEAA0' 'build/native/bin/x64/D3D12Core.dll')
                    (New-RuntimeFile 'LICENSE.txt' 'C30B054818F141F016901BBB6260069BED3BDB0EE30BBAD52F389258EC1A50AF')
                )
            }
            DLSS = @{
                Label = 'DLSS'
                Folder = 'dlss'
                Base = $dlss
                Files = @(
                    (New-RuntimeFile 'nvngx_dlss.dll' 'D00B5B0AB29C3CA101B70C3A5ECB3A01B7EF33766A3383A28A18623083E6123E' 'lib/rel/nvngx_dlss.dll')
                )
            }
            DLSSRR = @{
                Label = 'RR'
                Folder = 'dlss'
                Base = "$dlss/lib/rel"
                Files = @(
                    (New-RuntimeFile 'nvngx_dlssd.dll' 'b49435ae346f227feafe7bbe937d88277ea0ee7323975ec06488f377fdb46cee')
                )
            }
        }
        """;

    [Fact]
    public void The_table_of_the_script_is_read()
    {
        var list = RuntimeManifest.Parse(Script);
        Assert.Equal(["D3D12", "DLSS", "DLSSRR"], list.Select(c => c.Key));
        var d3d = list[0];
        Assert.Equal("D3D12", d3d.Folder);
        Assert.Equal("https://example.test/a.nupkg", d3d.Archive);
        Assert.Equal("build/native/bin/x64/D3D12Core.dll", d3d.Files[0].Source);
        Assert.Equal("LICENSE.txt", d3d.Files[1].Source);   // no source: the name
        Assert.Equal("https://example.test/dlss", list[1].Base);
        Assert.Equal("https://example.test/dlss/lib/rel", list[2].Base);
        Assert.Empty(RuntimeManifest.Parse("nothing here"));
    }

    [Fact]
    public async Task An_archive_component_is_checked_and_put_in_place()
    {
        var dll = Encoding.UTF8.GetBytes("core");
        var zipPath = Path.Combine(_dir, "a.zip");
        using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            using (var s = zip.CreateEntry("bin/x64/D3D12Core.dll").Open()) s.Write(dll);
        var c = new RuntimeComponent("D3D12", "Agility", "D3D12", "https://example.test/a.zip", Hex(File.ReadAllBytes(zipPath)), null,
            [new RuntimeFile("D3D12Core.dll", Hex(dll), "bin/x64/D3D12Core.dll")]);
        var dest = Path.Combine(_dir, "runner");
        Assert.True(await RuntimeInstaller.InstallAsync(c, dest, (_, path, _) => { File.Copy(zipPath, path, true); return Task.CompletedTask; }, _ => { }));
        Assert.Equal("core", File.ReadAllText(Path.Combine(dest, "D3D12", "D3D12Core.dll")));
        Assert.Empty(RuntimeInstaller.Missing(c, dest));
        // Verified already: nothing is downloaded again.
        Assert.False(await RuntimeInstaller.InstallAsync(c, dest, (_, _, _) => throw new InvalidOperationException("downloaded again"), _ => { }));
    }

    [Fact]
    public async Task A_file_that_fails_its_hash_installs_nothing()
    {
        var c = new RuntimeComponent("DLSS", "DLSS", "dlss", null, null, "https://example.test/base",
            [new RuntimeFile("a.dll", Hex(Encoding.UTF8.GetBytes("right")), "a.dll")]);
        var dest = Path.Combine(_dir, "runner2");
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            RuntimeInstaller.InstallAsync(c, dest, (_, path, _) => { File.WriteAllText(path, "wrong"); return Task.CompletedTask; }, _ => { }));
        Assert.False(File.Exists(Path.Combine(dest, "dlss", "a.dll")));
    }

    [Fact]
    public void The_picture_size_becomes_the_launch_environment()
    {
        var env = new Dictionary<string, string?>();
        CnfService.ApplyResolution(env, "default");
        Assert.Empty(env);
        CnfService.ApplyResolution(env, "2560x1440");
        Assert.Equal("2560x1440", env["LARP_RESOLUTION"]);
        var wide = new Dictionary<string, string?>();
        CnfService.ApplyResolution(wide, "ultrawide");
        Assert.Equal("1", wide["LARP_ULTRAWIDE"]);
    }
}

public sealed class UpscalerProblemTests
{
    private static Dictionary<string, string> Ini(params (string K, string V)[] v) => v.ToDictionary(x => x.K, x => x.V);

    [Fact]
    public void An_upscaler_without_its_files_is_a_problem()
    {
        var ini = Ini(("upscaler", "dlss"), ("upscaler_mode", "quality"), ("frame_generation", "2x"));
        Assert.Contains("DLSS upscaler", CnfService.UpscalerProblem(ini, _ => false));
        Assert.Contains("Streamline", CnfService.UpscalerProblem(ini, f => f.StartsWith("dlss", StringComparison.Ordinal)));
        Assert.Null(CnfService.UpscalerProblem(ini, _ => true));
    }

    [Fact]
    public void Defaults_and_off_are_fine_without_runtime_files()
    {
        Assert.Null(CnfService.UpscalerProblem(Ini(), _ => false));
        Assert.Null(CnfService.UpscalerProblem(Ini(("upscaler", "off"), ("frame_generation", "off")), _ => false));
        Assert.Contains("FSR", CnfService.UpscalerProblem(Ini(("upscaler", "FSR")), _ => false));
    }
}

public sealed class HardwareFactsTests
{
    [Fact]
    public void Display_adapters_are_read_from_lspci()
    {
        var text = "00:02.0 \"VGA compatible controller\" \"Intel Corporation\" \"Raptor Lake-S GT1\" -r04 \"ASRock\" \"x\"\n" +
                   "01:00.0 \"VGA compatible controller\" \"NVIDIA Corporation\" \"GA102 [GeForce RTX 3080]\" -ra1 \"x\" \"y\"\n" +
                   "00:1f.3 \"Audio device\" \"Intel Corporation\" \"Raptor Lake High Definition Audio\" -r11 \"x\" \"y\"\n";
        Assert.Equal(["Intel Corporation Raptor Lake-S GT1", "NVIDIA Corporation GA102 [GeForce RTX 3080]"], ProblemReport.GpuNames(text));
        Assert.Empty(ProblemReport.GpuNames(""));
    }

    [Fact]
    public void The_nvidia_driver_version_and_vulkan_summary_are_read()
    {
        Assert.Equal("595.45.04", ProblemReport.NvidiaDriver("NVRM version: NVIDIA UNIX Open Kernel Module for x86_64  595.45.04  Release Build"));
        Assert.Equal("550.54.14", ProblemReport.NvidiaDriver("NVRM version: NVIDIA UNIX x86_64 Kernel Module  550.54.14  Thu Feb 1 2024"));
        Assert.Null(ProblemReport.NvidiaDriver("nothing"));
        var summary = "GPU0:\n\tapiVersion         = 1.4.312 (4210872)\n\tdeviceName         = NVIDIA GeForce RTX 3080\n\tdriverName         = NVIDIA\n\tdriverInfo         = 595.45.04\n" +
                      "GPU1:\n\tapiVersion         = 1.4.305\n\tdeviceName         = llvmpipe\n\tdriverName         = llvmpipe\n";
        Assert.Equal(["NVIDIA GeForce RTX 3080: NVIDIA 595.45.04, Vulkan 1.4.312", "llvmpipe: llvmpipe, Vulkan 1.4.305"], ProblemReport.VulkanSummary(summary));
    }

    [Fact]
    public void A_report_has_the_extra_sections_and_hides_the_home_folder()
    {
        var text = ProblemReport.Compose(new DateTime(2026, 1, 2), null, [], [], ["line /home/someone/x"], "/home/someone",
            [("Runner", ["folder /home/someone/runner"])]);
        Assert.Contains("== Runner ==", text);
        Assert.Contains("folder ~/runner", text);
        Assert.DoesNotContain("someone", text);
    }
}
