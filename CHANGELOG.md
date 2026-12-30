# Changelog

## v1.0.3

- With the SteamVR dashboard open, hold your dashboard button (Forward by default). A green ring appears after 1 second. Release during the countdown to cancel, or hold for 2.3 seconds total to recenter once. Release and hold again to repeat.
- A short tap now toggles the dashboard on release. Home still toggles the dashboard. A hold begun with the dashboard closed cannot reset the view.
- Reuse the countdown decoder across eight frames at a time. In repeated offline tests this reduced temporary managed allocations by 71% compared with the first countdown build.

[Source changes](docs/SOURCE-CHANGES.md) · [Verification](RELEASE.md)

## v1.0.2

- Setup follows the Windows app theme. Repair restores the current version. Reinstall keeps preferences. Clean install resets them after confirmation. Uninstall preserves preferences unless you choose to remove them.
- Toggle the SteamVR dashboard with Forward (Mouse 5) or Home. A hold sends one toggle and does not trigger Quick Recenter.
- Configure the dashboard and VR click keyboard backups separately in VR and on the desktop. Right Ctrl remains the default for VR clicks.
- Use Block All with either mouse action or both. The Desktop clicks page shows both assignments and keeps one Windows left-click button available.
- Hide or restore the dashboard icon live from SteamVR desktop settings. The icon is visible by default.
- Group desktop settings under Mouse Settings, Keyboard Settings and Dashboard Appearance.
- Limit pending Windows mouse events, release rejected headset registrations and reduce temporary allocations when the panel is unchanged.

[Source changes](docs/SOURCE-CHANGES.md) · [Verification](RELEASE.md)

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
