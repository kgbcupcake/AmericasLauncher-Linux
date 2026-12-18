# SPDX-License-Identifier: GPL-2.0-only
# Get-CimInstance for PowerShell 7 under Wine. PowerShell's own (CimCmdlets) goes through Microsoft's MI client,
# which Wine does not have, and every query fails with "FAILED". This answers the same queries through Wine's own
# WMI (WbemScripting.SWbemLocator, Wine's wbemprox) and returns objects with the class's properties, so scripts that
# read Win32_Process.ParentProcessId or ExecutablePath work. Put first in PSModulePath (Americas Launcher's
# powershell.exe does that), it is the CimCmdlets PowerShell loads.

function Get-CimInstance {
    [CmdletBinding(DefaultParameterSetName = 'ClassName')]
    param(
        [Parameter(ParameterSetName = 'ClassName', Mandatory = $true, Position = 0)]
        [string]$ClassName,
        [Parameter(ParameterSetName = 'ClassName')]
        [string]$Filter,
        [Parameter(ParameterSetName = 'Query', Mandatory = $true)]
        [string]$Query,
        [string]$Namespace = 'root\cimv2',
        [string[]]$Property,
        [string]$ComputerName,
        [object]$CimSession,
        [string]$QueryDialect,
        [uint32]$OperationTimeoutSec,
        [switch]$Shallow,
        [switch]$KeyOnly
    )
    if ($PSCmdlet.ParameterSetName -eq 'ClassName') {
        $select = if ($Property) { $Property -join ',' } else { '*' }
        $Query = "SELECT $select FROM $ClassName"
        if ($Filter) { $Query += " WHERE $Filter" }
    }
    try {
        $service = (New-Object -ComObject WbemScripting.SWbemLocator).ConnectServer('.', $Namespace)
        foreach ($item in $service.ExecQuery($Query)) {
            $out = [ordered]@{}
            foreach ($p in $item.Properties_) { $out[$p.Name] = $p.Value }
            $obj = [pscustomobject]$out
            $obj.PSObject.TypeNames.Insert(0, "Microsoft.Management.Infrastructure.CimInstance#$Namespace/$($item.Path_.Class)")
            $obj
        }
    } catch {
        Write-Error -Message "Get-CimInstance (Wine WMI): $($_.Exception.Message)" -Category InvalidOperation
    }
}

Export-ModuleMember -Function Get-CimInstance
