# Changelog

## v1.0.1

- Updated project links for the move to **hasondev** and removed personal payment links from setup and documentation.
- Verified the update from v1.0.0 in the headset. Mouse, keyboard and driver behavior are unchanged.

## v1.0.0

- Windows uninstall now cleans up its temporary executable when you finish or cancel.

- Hold your Keyboard Backup key to drag SteamVR dashboard windows. Short taps still click. When you use both the mouse and keyboard, the last release ends the drag.
- Reuse one DirectX device and texture when reopening the dashboard. After eight seconds hidden, the helper releases its drawing bitmap and fonts. This fixes the repeated resource buildup seen in the beta. [See the test results](docs/PERFORMANCE.md).
- Updated the Windows installer and optional setup verifier for SteamVR Mouse Controls. The SteamVR settings tab is still called **VR Mouse Controls**.

## Beta · Initial release

- Added head aiming, five mouse button choices, dragging, wheel distance and adjustable sensitivity.
- Added the in-headset dashboard, desktop settings, keyboard clicks, Windows click reassignment and Ctrl + Alt + M recovery.
- Added per-user setup, repair and removal.
