# Privacy and input handling

VR Mouse Controls runs on your Windows account alongside SteamVR. The v1.0.3 driver, helper and installer have no project analytics, account sign-in or automatic log upload in the reviewed code. SteamVR, Windows, GitHub and mouse utilities have their own data practices. Building from source retrieves dependencies from NuGet and GitHub.

## What is active while you use VR?

- **Mouse.** The helper uses a Windows low-level mouse hook across the desktop while a mapping is active. Closing the dashboard alone does not turn it off. The hook skips mouse movement and injected clicks. Standard physical button events and wheel deltas drive clicks, dragging and distance. Both thumb buttons are normally reserved, even when only one selects in VR. All mice share the mapping.
- **Desktop blocking.** This starts off. If enabled, the helper can suppress desktop clicks and scrolling. A reassigned monitor button generates Windows left-button events. Elevated applications can reject these events.
- **Keyboard.** The driver polls the selected backup key, with extra modifier checks for the Windows key and AltGr. The VR click default is Right Ctrl. The helper checks the configured dashboard key (Home by default) separately while enabled. It does not suppress the keyboard input. This can trigger VR clicks while another application has focus. The helper registers Ctrl + Alt + M separately. The reviewed code does not construct a typing history.
- **SteamVR.** The helper checks the session, path and process identity of vrserver. The driver and helper exchange a click counter, hold state, wheel total, readiness, a single-use recenter request, process ID and timing through session-local shared memory. These checks help detect stale state. Other programs running as the same user are part of the trust boundary.

- **Dashboard command.** The helper starts SteamVR’s local vrcmd.exe with a fixed dashboard toggle command when requested.

## What stays on disk?

| Location | Contents and retention |
| --- | --- |
| SteamVR settings under driver_vrmouse | Mapping, wheel sensitivity, blocking, icon visibility and backup preferences remain after uninstall unless you select **Also remove saved preferences**. A confirmed clean install resets these preferences. |
| %LOCALAPPDATA%\Programs\VRMouse\bin\win64\VRMouse.log | Timestamps, startup and shutdown, process ID, chosen controls including the backup key name, panel changes, errors and possible file paths. The helper appends without an automatic size limit. Exit SteamVR before clearing this file. |
| SteamVR diagnostics | Driver startup, readiness, wheel settings and errors. SteamVR controls its own retention. |
| Windows account | Setup registers a driver and a per-user Installed apps entry. Removal clears that entry and removes managed files. Windows PowerShell removes the temporary worker after it exits. A blocked cleanup process or persistent file lock can leave that copy in Temp. |

The offline preview simulates setup. Its mouse check handles browser events. Files are exported when you choose to save them.

## Stop capture or share a report

Press **Ctrl + Alt + M** to release desktop controls and turn mouse mapping off. Your keyboard choices are preserved. Turn off the VR click and dashboard backups separately. Exit SteamVR to stop both. If the shortcut cannot be registered, primary-button capture and full desktop blocking stay unavailable.

Share only the few relevant diagnostic lines. Remove names, paths, device identifiers and unrelated information first. Never attach your entire SteamVR configuration. See [security reporting](SECURITY.md) for sensitive problems.
