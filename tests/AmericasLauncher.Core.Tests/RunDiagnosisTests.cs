// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A run that ends with a DXGI device error is reported as a driver reset.</summary>
public sealed class RunDiagnosisTests
{
    private static RunProblem? Run(int exitCode, params string[] lines)
    {
        var diagnosis = new RunDiagnosis("GTA6.exe");
        foreach (var line in lines) diagnosis.Watch(line);
        return diagnosis.Finish(exitCode);
    }

    [Theory]
    [InlineData(-2005270523)]   // 0x887A0005 DXGI_ERROR_DEVICE_REMOVED
    [InlineData(-2005270522)]   // 0x887A0006 DXGI_ERROR_DEVICE_HUNG
    [InlineData(-2005270521)]   // 0x887A0007 DXGI_ERROR_DEVICE_RESET
    public void A_device_error_exit_code_is_a_driver_reset(int exitCode) =>
        Assert.Contains("driver reset", Run(exitCode)?.Title);

    [Fact]
    public void A_device_reset_in_the_log_is_a_driver_reset() =>
        Assert.Contains("driver reset", Run(1, "host GPU device reset 0x887A0007")?.Title);
}
