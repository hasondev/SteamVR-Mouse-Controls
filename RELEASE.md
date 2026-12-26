# v1.0.1 verification

This patch refreshes the installer and documentation. The driver and helper source files are unchanged from v1.0.0.

## Windows x64 checks

The local build passed the input, keyboard, wheel, desktop controls, dashboard and setup tests. The offline preview also passed its controls and export tests.

The upgrade test used a temporary installation with the released v1.0.0 payload and a simulated SteamVR registration. Repair replaced the cached setup, updated the Windows version entry and preserved the driver registrations. All 20 files matched the new embedded payload. The tests also covered failure rollback, conflicts, uninstall and preservation of unrelated files.

## Manual checks still pending

The automated tests do not operate a live headset. On a test PC, confirm that Installed Apps shows 1.0.1, SteamVR loads the driver, existing preferences survive the update, and clicking, dragging, scrolling and Ctrl + Alt + M work as expected. Check uninstall through Windows Settings on a fresh account before claiming that configuration is verified.
