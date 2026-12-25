# v1.0.0 verification

- The input tests cover taps, holds, overlapping releases, wheel routing and emergency recovery.
- The live [dashboard retention test](docs/PERFORMANCE.md) used the updated helper and keyboard-hold driver on one PC.
- Installer lifecycle tests use simulated SteamVR registration. The beta installed through its Windows setup screen on an existing development PC. Windows search did not consistently show its uninstall entry. Keep setup available as a fallback.

Before publishing, try the exact v1.0.0 ZIP on a clean Windows account, check physical keyboard dragging and dashboard smoothness in the headset, and verify repair and uninstall through Windows Settings. Check that unrelated drivers and saved preferences survive.
