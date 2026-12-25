# VR Mouse Controls 0.4.0-beta.5

Private release candidate for evaluation. No upload, public release or performance claim is intended.

## Changes

- Black DirectX dashboard with VR clicks, Desktop clicks and the optional Keyboard Backup picker.
- Select one of five standard mouse buttons, adjust scroll sensitivity and reserve a desktop left-click while blocking other clicks.
- Deferred press and release delivery for reassigned Windows clicks, including drag.
- Desktop settings hide the monitor assignment unless blocking is enabled.
- Offline setup simulation, README, mouse check and developer controls.

## What has passed

- [x] Compile x64 helper, native driver and unsigned setup.
- [x] Test 36 sensitivity positions, wheel steps, reversal, tap, hold, release, stale heartbeat, remap conflicts and deferred mouse clicks.
- [x] Test key picker targets and backup switch in the isolated input tests.
- [x] Exercise installation, repair, removal, rollback and file preservation with a simulated registrar in a temporary directory.

### Isolated installer check

In a separate isolated test on Windows 11 Pro, the checksummed beta 5 installer logic used Valve's registration tool with a temporary paths file and Windows registry area. Installation registered one test driver. Repair restored a missing helper byte for byte. Removal using the cached setup cleared the registration, app entry and program folder after the test download was moved away. An unrelated test registration and all 17 monitored live files were unchanged. This test exercised the installer logic directly. A clean desktop install, packaged headset session and uninstall through Windows Settings still need verification.

### Live test on an existing Windows account

The original beta 5 setup completed through the installer window after the development driver was unregistered. SteamVR loaded the packaged driver, started one helper and opened the dashboard. The log recorded Ctrl + Alt + M releasing desktop capture. The cached uninstaller and registration existed, but the entry did not appear in the initial Installed apps search. Verify removal through Windows Settings before claiming that path works. Confirm mouse drag and wheel distance in the headset. Clean-machine validation remains open.

The separate setup launcher passed checks for a matching executable, a missing file and a mismatched file.

## Unreleased keyboard hold fix

The shared input tests passed a simulated 15-second key hold, quick taps, both input release orders and loss of mouse heartbeat. SteamVR loaded the patched driver with Right Ctrl selected. Verify a physical keyboard grab, sustained drag and release in the headset before packaging.

## Before releasing

- [ ] Use a clean Windows x64 account and the exact packaged binaries. Confirm real registration, cold startup, one helper, stable and beta SteamVR channels, repair, rollback and uninstall. Check that preferences and unrelated drivers survive.
- [ ] Test a Beyond and a second headset. Include mixed GPUs, headset reconnect, display sleep, dashboard open/close cycles, driver restarts and switching between desktop and VR.
- [ ] Test two-button and three-button mice, standard five-button hardware, wireless reconnect, two simultaneous mice, high polling rates and remapped vendor buttons. Record the actual Windows input for each.
- [ ] Verify Ctrl + Alt + M while dragging and with both primary clicks reserved. Test a busy shortcut, disconnected mouse, helper crash, locked desktop and no keyboard. Check that no stuck click remains.
- [ ] Compare CPU, resident memory, GPU memory and frame timing with and without the packaged driver in the same replay. Repeat after 30 dashboard open/close cycles. Record the hidden baseline after 10 seconds.
- [ ] Review dependency provenance, licenses, log retention, image rights and signing. Scan the exact archive for private data. Recalculate checksums after signing or any change to the candidate files.

## Limits

The packaged driver launches a sibling helper. Development installations may use a separate dashboard registration. Setup refuses a conflicting registration. Neither an in-place migration nor a clean installation has been validated on this PC. Mouse controls are shared across devices. Vendor-only commands and injected macros may be unavailable. F13 is a click-only fallback in the beta 5 download. A working development setup should stay on its current build until packaged hardware tests pass.


