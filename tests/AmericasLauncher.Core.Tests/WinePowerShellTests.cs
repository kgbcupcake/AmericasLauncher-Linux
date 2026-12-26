// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The launcher's PowerShell files go where Windows PowerShell and PowerShell 7's CimCmdlets are.</summary>
public sealed class WinePowerShellTests
{
    [Fact]
    public void Files_are_put_in_place_and_the_original_manifest_is_kept()
    {
        var prefix = Directory.CreateTempSubdirectory("wine-ps-").FullName;
        try
        {
            Assert.False(WinePowerShell.Ready(prefix));
            // PowerShell 7 as its MSI leaves it: pwsh.exe and its own CimCmdlets manifest.
            Directory.CreateDirectory(Path.GetDirectoryName(WinePowerShell.PwshExe(prefix))!);
            File.WriteAllText(WinePowerShell.PwshExe(prefix), "");
            Directory.CreateDirectory(WinePowerShell.CimModuleDir(prefix));
            var manifest = Path.Combine(WinePowerShell.CimModuleDir(prefix), "CimCmdlets.psd1");
            File.WriteAllText(manifest, "@{ RootModule=\"Microsoft.Management.Infrastructure.CimCmdlets\" }");
            Assert.False(WinePowerShell.Ready(prefix));

            WinePowerShell.InstallFiles(prefix);

            Assert.True(WinePowerShell.Ready(prefix));
            Assert.True(File.Exists(WinePowerShell.ShimPath(prefix)));
            Assert.StartsWith("MZ", File.ReadAllText(WinePowerShell.ShimPath(prefix))[..2]);
            Assert.Contains("WineWmi.psm1", File.ReadAllText(manifest));
            Assert.Contains("Microsoft.Management.Infrastructure.CimCmdlets", File.ReadAllText(manifest + ".orig"));
            Assert.Contains("WbemScripting.SWbemLocator", File.ReadAllText(Path.Combine(WinePowerShell.CimModuleDir(prefix), "WineWmi.psm1")));

            // A second run keeps the first original.
            WinePowerShell.InstallFiles(prefix);
            Assert.DoesNotContain("WineWmi.psm1", File.ReadAllText(manifest + ".orig"));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }
}
