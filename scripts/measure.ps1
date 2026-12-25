param([ValidateRange(2,3600)][int]$Seconds=30)
$ErrorActionPreference='Stop'
$items=@(Get-Process -Name VRMouse)
if($items.Count -ne 1){throw 'Expected one running VR Mouse helper.'}
$p=$items[0]
$start=$p.CPU
$clock=[Diagnostics.Stopwatch]::StartNew()
$rows=1..$Seconds|ForEach-Object {
    Start-Sleep -Seconds 1
    $p.Refresh()
    if($p.HasExited){throw 'The helper closed during sampling.'}
    [pscustomobject]@{Resident=$p.WorkingSet64/1MB;Private=$p.PrivateMemorySize64/1MB;Handles=$p.HandleCount}
}
[pscustomobject]@{
    ElapsedSeconds=$clock.Elapsed.TotalSeconds
    MeanResidentMiB=($rows.Resident|Measure-Object -Average).Average
    PeakResidentMiB=($rows.Resident|Measure-Object -Maximum).Maximum
    MeanPrivateMiB=($rows.Private|Measure-Object -Average).Average
    TotalCPUPercent=100*($p.CPU-$start)/$clock.Elapsed.TotalSeconds/[Environment]::ProcessorCount
    LastHandleCount=$rows[-1].Handles
}
