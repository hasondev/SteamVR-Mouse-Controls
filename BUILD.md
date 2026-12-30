# Build and test

Use Windows x64, Visual Studio 2022 C++ build tools with the Windows SDK, .NET Framework 4.8 and PowerShell 7. From an x64 Developer PowerShell with cl.exe on PATH, run the following from the root.

    pwsh -NoProfile -File .\build.ps1

The script fetches Detours 4.0.1 and Microsoft.Windows.ImplementationLibrary 1.0.250325.1 from NuGet and the pinned OpenVR x64 DLL from Valve. It checks the DLL hash before packaging. Source headers and bindings ship with this project. Build output stays under build/. Release assets can be copied from build/VRMouseControls-Setup.exe. Do not include build/ in the source archive.

The driver receives button state and signed wheel events from the helper via a session-local named memory mapping. The driver heartbeat and PID gate mouse capture. The helper checks the current OpenVR runtime path. Keyboard clicks are independent of mouse state. The dashboard and desktop use the driver_vrmouse section of SteamVR settings.

The installer unpacks an embedded ZIP for the current account. It checks the SteamVR path registry, refuses an existing unmanaged target or conflicting navigation driver, and attempts rollback if registration fails. Setup tests use a temporary directory and simulated registration. They do not exercise a live SteamVR runtime.

The tests cover five mouse buttons, wheel routing, desktop click reservation, unavailable recovery shortcut, stale driver, dashboard hit targets, slider values, hold logic and installation lifecycle. Hardware validation is separate. The image under docs/dashboard.png is rendered by the test harness with sample settings.

Upstream sources include KeyboardNav tag 0.4, OpenVR native headers and driverlog at ae46a8dd0172580648c8922658a100439115d3eb, and the OpenVR C# interface and runtime library at 89a78f2224fae83a99334ee87609be92daed17f1.


Run node tests/preview.cjs with Node 20 or newer for an offline smoke test of the preview controls and exported settings. It uses a simulated document and requires no npm packages. Rebuild Preview.html separately with ./installer/BuildPreview.ps1.

Setup caches a copy in the per-user install folder. Windows Installed apps runs that copy with /uninstall. A temporary worker asks for confirmation outside the install folder so Windows can release the cached executable. A short-lived Windows PowerShell process waits for the worker to exit after completion or cancellation. It removes only the exact temporary copy for that run and retries transient file locks for up to ten seconds. No script file or scheduled task is created. Tests use a unique disposable HKCU key and a simulated SteamVR registry.

## Green countdown

The 79 RGBA frames ship in assets/Ring.bin. The PowerShell build verifies their decoded SHA-256 against the headset-tested artwork. Python and Pillow are needed only to regenerate the artwork with MakeRing.py. Use the supplied asset for a normal build.

For the optional memory comparison, run ./Test-Memory.ps1 on Windows x64 with a Direct3D 11 device. The test substitutes an overlay endpoint, alternates 220 full animations with 220 cancellations per rendering path and writes build/stress-dx.csv and build/stress-raw.csv. Measurements after cycles 40, 80 and so on include forced garbage collection. Rows -1 and -2 show the idle state and disposal.

The release installer bundles the tested application ZIP with the published README. Rebuilding creates a new installer with a different hash. The optional batch launcher verifies the official release installer.
