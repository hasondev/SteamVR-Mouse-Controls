# Changelog

## v1.0.1

I changed my GitHub username to **hasondev** for privacy. This update brings the downloadable files in line with the current project page.

- Removed personal payment links from the setup guide, offline preview and source files.
- Updated project links and clarified the README section “Where do my clicks go?”
- Updated setup and Windows Installed Apps to show 1.0.1. Mouse mapping, sensitivity, keyboard controls and driver behavior are unchanged.

If v1.0.0 is working for you, updating is optional. Use **Repair / update** to refresh the installed setup and documentation.

## v1.0.0

- Windows uninstall now cleans up its temporary executable when you finish or cancel.

- Hold your Keyboard Backup key to drag SteamVR dashboard windows. Short taps still click. When you use both the mouse and keyboard, the last release ends the drag.
- Reuse one DirectX device and texture when reopening the dashboard. After eight seconds hidden, the helper releases its drawing bitmap and fonts. This fixes the repeated resource buildup seen in the beta. [See the test results](docs/PERFORMANCE.md).
- Updated the Windows installer and optional setup verifier for SteamVR Mouse Controls. The SteamVR settings tab is still called **VR Mouse Controls**.

## Beta · Initial release

- Added head aiming, five mouse button choices, dragging, wheel distance and adjustable sensitivity.
- Added the in-headset dashboard, desktop settings, keyboard clicks, Windows click reassignment and Ctrl + Alt + M recovery.
- Added per-user setup, repair and removal.
