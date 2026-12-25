# Changelog

## Unreleased

- Keyboard Backup now holds a SteamVR click until the key is released. If the assigned mouse button and key overlap, the last release ends the drag. Short taps still last at least 50 ms. Wheel distance still requires the assigned mouse button.
- The original beta 5 installer and its Repair action restore the earlier tap-only keyboard behavior.

## 0.4.0-beta.5

- Added per-user uninstall through Windows Installed apps and refreshed the headset and desktop guides. The driver and helper are unchanged.

## 0.4.0-beta.4

- Reworked the dashboard into VR clicks and Desktop clicks with a black theme and persistent DirectX rendering.
- Added the Keyboard Backup switch and a 25-key picker. Desktop settings and headset controls share preferences.
- Deferred Windows press and release delivery to fix reassigned clicks. Kept the emergency shortcut and automatic conflict handling.
- Added an embedded setup README, editable offline preview and browser mouse check.

