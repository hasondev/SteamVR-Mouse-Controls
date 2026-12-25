# VR Mouse Controls

Use a mouse to operate the SteamVR dashboard while wearing a headset. Look at a control and click. Hold the button to drag a floating window, then scroll while holding to bring it closer or move it away.

**0.4.0-beta.4 · Pre-release · Windows x64 · Unsigned**  
[Quick start](INSTALL.md) · [Troubleshooting](TROUBLESHOOTING.md) · [Performance](PERFORMANCE.md) · [Changes](CHANGELOG.md) · [Dashboard tour](demo.gif)

This project started on a sim racing rig with a Bigscreen Beyond 2. With both hands near the wheel, reaching for a VR controller just to reposition a window was inconvenient. The default mapping uses the rear thumb button and scroll wheel.

**Private beta** · The release is staged for testing. The archives are in the GitHub release draft. The full source tree, tests and dependency notices are in the source ZIP.

**For testers** extract VR-Mouse-Controls-0.4.0-beta.4-windows-x64.zip and read START-HERE.md before running VRMouseControls-Setup.exe. Use a separate test PC if you already have a development installation. The packaged driver still needs clean-machine validation.

**For developers** extract VR-Mouse-Controls-0.4.0-beta.4-source.zip. Preview.html works offline and does not install anything.

![VR Mouse Controls showing the VR clicks tab and sensitivity setting](dashboard.png)

## Try the preview

Download or extract the source folder and open [Preview.html](Preview.html) locally. The preview includes a setup walkthrough, button check, README and editable developer panel. All installation steps are simulated. The browser does not read your SteamVR configuration. The native Windows setup project is separate.

## Which mouse buttons work?

The driver listens for standard Windows inputs without a manufacturer or model list. Both wired and wireless devices can work. The same mapping applies to all connected mice. Physical position varies by model.

![Typical thumb buttons with the front as Mouse 5 and rear as Mouse 4](mouse.png)

| Physical control | Windows input | Suggested use |
| --- | --- | --- |
| Rear thumb | Back, XBUTTON1, Mouse 4 | Default VR click |
| Front thumb | Forward, XBUTTON2, Mouse 5 | Alternative VR click |
| Wheel press | Middle click | Useful on three-button mice |
| Left or right | Standard primary or secondary click | Keep another way to operate Windows |
| Wheel rotation | Vertical scroll | Adjust distance while holding the VR button |

- **No side buttons?** Choose Middle or use Keyboard Backup. A two-button mouse can use Left or Right, but that button will be reserved for VR. A physical scroll wheel or equivalent wheel input is needed for distance.
- **Extra or programmable buttons?** In the mouse utility, map one to Back or Forward using a hardware profile if possible. Test it in SteamVR. If that fails, map it to an unused supported key such as F13 and select the same key under Keyboard Backup. This fallback provides a click. Use a standard mouse button for hold, drag and wheel distance.
- **Reversed buttons?** Choose the input the device sends. The diagram shows a common physical arrangement. Some drivers swap these positions or translate buttons to gestures.
- **No event detected?** Check the active profile and test outside SteamVR. This helper intentionally ignores software-injected mouse clicks. Some macros, raw-input apps, touchpads and Bluetooth profiles behave differently. Browser events alone cannot guarantee headset behavior.

Development testing used a Bigscreen Beyond 2 and two five-button mice. Cross-brand and other headset testing is still needed. This is an independent community project.

## Setup for testers

1. Use Windows x64 with .NET Framework 4.8 and a working SteamVR installation. Launch SteamVR once and exit it. Close any running VR Mouse helper.
2. Use the Windows setup package or build from source using [BUILD.md](BUILD.md). Review the source and test in a separate account first. The real setup executable is unsigned. Do not run it on top of an existing development installation.
3. Run VRMouseControls-Setup.exe and select Install. The per-user target is %LOCALAPPDATA%\\Programs\\VRMouse. Setup registers an external driver with SteamVR. No separate Windows startup task is needed.
4. Start SteamVR. Open Settings → VR Mouse Controls. If disabled, check Startup / Shutdown → Manage Add-ons. The dashboard helper starts when the headset driver activates.

Setup checks for a conflicting external VR Mouse or KeyboardNav driver. Use its original removal method before proceeding. Do not delete unrelated driver folders. The driver uses SteamVR internal behavior that may change in future versions.

## Controls and recovery

- **VR clicks** selects Rear, Front, Middle, Left, Right or Off. By default both side buttons are reserved while mapping is active. Only the selected button clicks in VR. Scroll sensitivity ranges from 25% to 200% in 5% steps.
- **Desktop clicks** starts with blocking off. Enabling it reserves one button for Windows left-clicks and blocks other desktop clicks and scrolling. Movement remains available. A conflict selects Left for Windows unless VR uses Left, then Right. Elevated apps may reject remapped clicks.
- **Keyboard Backup** defaults to Right Ctrl. Click the displayed key to choose from 25 options or use the switch at bottom right. Keys are also configurable from desktop SteamVR Settings. The assigned key can still affect other applications.
- **Ctrl + Alt + M** releases captured desktop controls and turns mouse mapping Off. Select your VR button again to resume. If the shortcut is unavailable, primary button capture and full blocking remain inactive. Set up a keyboard backup before trying a primary mouse button.

![Desktop clicks and reserved button](windows.png)

![Keyboard Backup picker](keys.png)

## Removal and privacy

Exit SteamVR and run the same native setup again to repair or remove this installation. Saved SteamVR preferences remain. The helper uses a Windows mouse hook and the driver checks the selected key. Input and settings stay local. The helper logs status changes to bin\\win64\\VRMouse.log. Review logs and remove personal paths before sharing. Do not post private SteamVR configuration files.

## Developers

See [BUILD.md](BUILD.md), [CONTRIBUTING.md](CONTRIBUTING.md) and the [release checklist](RELEASE.md). The mockup is editable in Preview.html. Tests use simulated registration. An end-to-end clean-install test remains outstanding.

Derived from Matthieu Bucchianeri's [SteamVR Dashboard KeyboardNav 0.4](https://github.com/mbucchia/SteamVR-Dashboard-KeyboardNav/tree/0.4). No separate KeyboardNav installation is required. See the [MIT license](LICENSE) and third-party notices in the source ZIP for OpenVR, Microsoft Detours and WIL. SteamVR and headset names belong to their respective owners.



