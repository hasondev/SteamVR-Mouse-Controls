# SteamVR Mouse Controls

Look at a SteamVR dashboard control and click it with your mouse. Open and close the dashboard, drag floating windows, and adjust their distance without picking up a VR controller.

**[Download for Windows x64](https://github.com/hasondev/SteamVR-Mouse-Controls/releases/latest)** · [Installation](docs/INSTALL.md) · [What’s new in v1.0.2](CHANGELOG.md#v102)

## Using VR Mouse Controls in SteamVR

See how to adjust scroll sensitivity and move a floating window with your mouse.

https://github.com/user-attachments/assets/a8158dd6-653f-40e3-a257-77ff05b3f307

## New in v1.0.2

The dashboard shortcut works while a game is launching. Press **Mouse 5** or **Home** to open the SteamVR dashboard, then press it again to return to the game without clicking the background.

Watch how to navigate the desktop, adjust VR Mouse Controls and hide the dashboard icon while iRacing loads, then switch back to the track.

https://github.com/user-attachments/assets/9f044491-cc5c-4285-a468-fc1e122b1ca8

[Download the full-resolution demo](https://github.com/hasondev/SteamVR-Mouse-Controls/releases/download/v1.0.2/SteamVR-Desktop-Demo.mp4)

## Default controls

| Action | Mouse | Keyboard |
| --- | --- | --- |
| Open or close the dashboard | Forward (Mouse 5) | Home |
| Click where you’re looking | Rear (Mouse 4) | Right Ctrl |
| Drag a floating window | Hold Mouse 4 on the handle and turn your head | Hold Right Ctrl on the handle and turn your head |
| Move a window closer or farther away | Scroll while holding Mouse 4 on the handle | — |
| Restore Windows mouse controls | — | Ctrl + Alt + M |

Press **Mouse 5** again to return to your app, even when you’re looking away from the dashboard. Holding the button toggles once. It doesn’t trigger SteamVR Quick Recenter.

## Install or update

**Upgrading and want to keep your settings? Choose Reinstall.** For older versions, setup recommends **Clean install** for compatibility. It resets VR Mouse Controls settings only after you confirm.

1. On Windows x64, install .NET Framework 4.8 and start SteamVR at least once. Exit SteamVR before running setup.
2. Download and extract the Windows x64 ZIP. [Verify the unsigned installer](docs/INSTALL.md), then run **VRMouseControls-Setup.exe**.
3. Check the installed and available versions. Setup follows your Windows light or dark theme and selects an option based on what it finds.

| What setup finds | Default choice | What it does |
| --- | --- | --- |
| No installation or saved preferences | **Install** | Starts with the default controls. |
| An earlier version | **Clean install** | Replaces the app and asks before resetting its preferences. Choose **Reinstall** to keep them. |
| The current version | **Repair** | Restores application files and missing driver registration. Keeps preferences. |
| Saved preferences only | **Reinstall** | Restores the app with your saved controls. Choose **Install** to reset them after confirmation. |

After setup, start SteamVR and open **Settings → VR Mouse Controls** to check your bindings.

**Uninstall** keeps your preferences by default. Select **Also remove saved preferences** in the confirmation window to remove them. Other SteamVR settings stay intact.

[Update and recovery guide](docs/UPGRADES.md) · [Troubleshooting](docs/TROUBLESHOOTING.md)

## Customize your controls

![SteamVR desktop settings showing Mouse 5 and Home for the dashboard, Mouse 4 and Right Ctrl for VR clicks, and the option to hide the dashboard icon](docs/steamvr-settings.jpeg)

- **Mouse settings** — Choose separate buttons for VR clicks and the dashboard. Adjust scroll sensitivity for moving windows.
- **Keyboard settings** — Change or disable either backup key. If both use the same key, VR clicks take priority. Games and other apps can still receive these keystrokes.
- **Dashboard appearance** — Set **Hide icon from VR dashboard** to **Yes** to hide the icon immediately. Your bindings stay active. The icon is visible by default.

To restore the icon, open SteamVR’s desktop settings, go to **VR Mouse Controls → Dashboard Appearance**, and set **Hide icon from VR dashboard** to **No**.

You can also change mouse and keyboard assignments in the headset under **Dashboard** and **VR clicks**. Icon visibility is managed on the desktop.

### Keep a Windows click available

**Block All** is off by default. In **Desktop clicks**, choose one unassigned button for Windows left-click. With blocking enabled, other desktop clicks and scrolling are blocked. This works with either mouse action or both. Disabling both mouse actions turns blocking off.

**Press Ctrl + Alt + M to restore Windows mouse controls.** This clears both mouse assignments and turns off blocking. Your keyboard choices are preserved. Reassign the buttons when you’re ready to use them again.

Closing the dashboard leaves your mappings active across connected mice. Browser Back and Forward may be unavailable while the thumb buttons are reserved. Exit SteamVR to stop the helper.

## Source changes

<details>
<summary>How one mouse press sends one dashboard request</summary>

The [mouse handler](src/VRMouse.cs#L234-L240) tracks the button until release. The [command worker](src/DashboardToggle.cs) ignores additional requests while a toggle is running.

```csharp
if(button==dashboardButton&&DashboardAllowed()){
    if((captured&bit)==0){
        captured|=bit;
        DashboardToggle.Request();
    }
    return true;
}
```

[Installer workflow](installer/Window.cs) · [Keyboard backup](src/DashboardKey.cs) · [Icon visibility](src/IconVisibility.cs) · [Source guide](docs/SOURCE-CHANGES.md) · [Build and test](BUILD.md)

</details>

## Compatibility and support

I built this for my Bigscreen Beyond 2 and tested it in SteamVR and iRacing. It controls the SteamVR dashboard. Games that require tracked hand controllers still need them.

[Report an issue](https://github.com/hasondev/SteamVR-Mouse-Controls/issues/new/choose) · [Verification](RELEASE.md) · [Privacy](PRIVACY.md) · [Security](SECURITY.md)

## Thanks

Thank you to **Matthieu Bucchianeri** for sharing the source for [SteamVR Dashboard KeyboardNav 0.4](https://github.com/mbucchia/SteamVR-Dashboard-KeyboardNav/tree/0.4). It was the starting point for this project. You don’t need to install KeyboardNav separately.

[MIT license](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md)

Independent community project. SteamVR and headset names belong to their respective owners.
