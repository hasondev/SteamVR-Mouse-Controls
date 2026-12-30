# Run in a Windows x64 VS 2022 Developer PowerShell using PowerShell 7.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
function Assert-Result {if($LASTEXITCODE -ne 0){throw "Tool failed ($LASTEXITCODE)"}}
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$dir=New-Item -ItemType Directory -Path "$PSScriptRoot\build" -Force
$expected=@{
 'detours'='178848D6D13AD1A83CED5A3AA24E73D76A5F113644E151B9C43BA132999F9118'
 'microsoft.windows.implementationlibrary'='B3E3AC9077C4F5F96BD8F90785BCAE47BAC6BA9688D896CD04422C8972EC5B2B'
}
foreach($dep in 'detours/4.0.1','microsoft.windows.implementationlibrary/1.0.250325.1'){
    $n,$v=$dep.Split('/')
    if(!(Test-Path "$dir\$n")){
        $file="$n.$v.nupkg"
        Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/$dep/$file" -OutFile "$dir\$file"
        if((Get-FileHash "$dir\$file").Hash -ne $expected[$n]){throw "Unexpected dependency archive for $n"}
        [IO.Compression.ZipFile]::ExtractToDirectory("$dir\$file","$dir\$n")
    }
}
$api="$dir\openvr_api.dll"
if(!(Test-Path $api)){
    Invoke-WebRequest 'https://raw.githubusercontent.com/ValveSoftware/openvr/89a78f2224fae83a99334ee87609be92daed17f1/bin/win64/openvr_api.dll' -OutFile $api
}
if((Get-FileHash $api).Hash -ne '5D2AB20DB40A68D5042AE52B1CAAEABE55E9DF09FFE9445AE07E1A3969EF7135'){throw 'Unexpected OpenVR library'}
$cl=(Get-Command cl.exe).Source
$bundle=New-Item -ItemType Directory "$dir\payload-$([guid]::NewGuid().ToString('N'))"
$bin=New-Item -ItemType Directory "$bundle\bin\win64"
Copy-Item assets\driver.vrdrivermanifest,assets\resources,LICENSE,licenses $bundle -Recurse
Copy-Item $api $bin
New-Item -ItemType File "$bin\VRMouse.log"|Out-Null
$inc="/I$PSScriptRoot\src"
Push-Location $dir
try{
    & $cl /nologo /std:c++17 /utf-8 /O2 /MT /EHsc /LD /DNDEBUG /D_WINDOWS /D_USRDLL /DUNICODE /D_UNICODE $inc /Idetours\lib\native\include /Imicrosoft.windows.implementationlibrary\include ..\src\Driver.cpp ..\src\HmdShimDriver.cpp ..\src\ShimDriverManager.cpp ..\src\dllmain.cpp ..\src\driverlog.cpp /link "/out:$bin\driver_vrmouse.dll" detours\lib\native\libs\x64\detours.lib user32.lib advapi32.lib ole32.lib shell32.lib
    Assert-Result
    & $cl /nologo /std:c++17 /MT /EHsc /LD $inc ..\tests\QuickMock.cpp /link /out:QuickMock.dll
    Assert-Result
    foreach($name in 'DepthTests','HoldTests','OwnerTests'){
        & $cl /nologo /std:c++17 /utf-8 /MT /EHsc $inc "..\tests\$name.cpp"
        Assert-Result
        & ".\$name.exe";Assert-Result
    }
}finally{Pop-Location}
& $csc /nologo /optimize /platform:x64 /unsafe /target:winexe "/out:$bin\VRMouse.exe" src\openvr_api.cs src\VRMouse.cs src\QuickGate.cs src\GreenRing.cs /resource:assets\Ring.bin,RecenterRing src\IconVisibility.cs src\DashboardKey.cs src\DashboardToggle.cs src\Panel.cs src\Texture.cs
Assert-Result
& $csc /nologo /platform:x64 /unsafe /define:MOUSE_TESTS /main:TestEntry /out:build\MouseTests.exe src\openvr_api.cs src\VRMouse.cs src\QuickGate.cs src\GreenRing.cs /resource:assets\Ring.bin,RecenterRing src\IconVisibility.cs src\DashboardKey.cs src\DashboardToggle.cs src\Panel.cs src\Texture.cs tests\MouseTests.cs tests\QuickTests.cs tests\DashboardKeyTests.cs tests\IconTests.cs
Assert-Result
.\build\MouseTests.exe;Assert-Result
if((Get-FileHash build\decoded.rgba).Hash -ne '19A707BCCB9CCCF5FD2ADD6E901A44C53E5BB8E7AF09058FA5165FC566FCF740'){throw "Recenter artwork mismatch"}
& $csc /nologo /platform:x64 /unsafe /define:MOUSE_TESTS /out:build\CommandTests.exe src\openvr_api.cs src\DashboardToggle.cs tests\CommandTests.cs
Assert-Result
.\build\CommandTests.exe;Assert-Result
& $csc /nologo /platform:x64 /unsafe /out:build\RingTransport.exe src\openvr_api.cs src\Texture.cs src\GreenRing.cs /resource:assets\Ring.bin,RecenterRing tests\RingTransport.cs
Assert-Result
.\build\RingTransport.exe;Assert-Result
$zip="$dir\$($bundle.Name).zip"
[IO.Compression.ZipFile]::CreateFromDirectory($bundle.FullName,$zip)
Write-Output $zip

$flags=@('/nologo','/platform:x64','/optimize','/win32icon:assets\Setup.ico','/r:System.Web.Extensions.dll','/r:System.IO.Compression.dll',"/resource:$zip,bundle","/resource:README.md,readme","/resource:assets\setup-tile.png,mouseicon")
& $csc @flags /main:SetupTests /out:build\SetupTests.exe installer\Setup.cs installer\Preferences.cs installer\Window.cs tests\SetupTests.cs
Assert-Result
.\build\SetupTests.exe;Assert-Result
& $csc @flags /target:winexe /win32manifest:installer\app.manifest /out:build\VRMouseControls-Setup.exe installer\Setup.cs installer\Preferences.cs installer\Window.cs
Assert-Result
Get-FileHash build\VRMouseControls-Setup.exe
