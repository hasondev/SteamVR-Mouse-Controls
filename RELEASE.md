# v1.0.1 verification

This patch refreshes the installer and documentation. The driver and helper source files are unchanged from v1.0.0.

## Windows x64 checks

The local build passed the input, keyboard, wheel, desktop controls, dashboard and setup tests. The offline preview also passed its controls and export tests.

The upgrade test used a temporary installation with the released v1.0.0 payload and a simulated SteamVR registration. Repair replaced the cached setup, updated the Windows version entry and preserved the driver registrations. All 20 files matched the new embedded payload. The tests also covered failure rollback, conflicts, uninstall and preservation of unrelated files.

## Headset test

I installed v1.0.1 over v1.0.0 and tested it in my headset. Everything worked as expected. Windows listed version 1.0.1, all 20 installed files matched the package, and the saved SteamVR preferences were unchanged.

Installation and removal on a fresh Windows account remain unverified.
