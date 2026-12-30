$ErrorActionPreference='Stop';Set-Location $PSScriptRoot
if(!(Test-Path build)){New-Item build -ItemType Directory | Out-Null}
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /optimize /platform:x64 /unsafe /main:StressEntry /out:build\MemoryStress.exe src\openvr_api.cs src\Texture.cs src\GreenRing.cs /resource:assets\Ring.bin,RecenterRing tests\RingTransport.cs tests\MemoryStress.cs
if($LASTEXITCODE -ne 0){ throw "Compile failed" }
foreach($mode in 'dx','raw'){
 & ./build/MemoryStress.exe $mode | Tee-Object "build/stress-$mode.csv" | Select-Object -Last 2
 if($LASTEXITCODE -ne 0){ throw "Stress $mode failed" }
}
