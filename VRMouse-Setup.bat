@echo off
setlocal EnableExtensions DisableDelayedExpansion
title SteamVR Mouse Controls - v1.0.1 setup
echo SteamVR Mouse Controls  ^|  Windows x64  ^|  1.0.1
echo.
echo This optional launcher checks the extracted setup file and opens
echo the same Install, Repair / update, or Remove window.
echo You choose the action. This launcher does not close SteamVR.
echo.
set "VMC_SETUP=%~dp0VRMouseControls-Setup.exe"
if not exist "%VMC_SETUP%" (
  echo Put this file beside VRMouseControls-Setup.exe in the extracted Windows folder.
  if /i not "%~1"=="--check" pause
  exit /b 2
)
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; if ([BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash([IO.File]::ReadAllBytes($env:VMC_SETUP))).Replace('-','') -ne '391DDFEB668BF813E2B0B04CD2F526B9712F032AE985B2EA2415FF0F24DF6098') { exit 3 }"
if errorlevel 1 (
  echo Verification failed. Do not run this setup. Check the v1.0.1 download and its checksum.
  if /i not "%~1"=="--check" pause
  exit /b 3
)
echo v1.0.1 setup matches the expected SHA-256. The installer is unsigned.
if /i "%~1"=="--check" exit /b 0
echo Exit SteamVR before making changes. Press Ctrl + Alt + M to restore Windows clicks.
echo Thanks for testing. Feedback is always welcome.
start "" "%VMC_SETUP%"
exit /b %errorlevel%
