# VR Mouse Controls

**Private beta · 0.4.0-beta.5 · Windows x64 · Unsigned**

[Install](docs/INSTALL.md) · [Update or roll back](docs/UPGRADES.md) · [Report a session](https://github.com/hasondev/VR-Mouse-Controls/issues/new?template=session.md) · [Privacy](PRIVACY.md) · [Security](SECURITY.md) · [Roadmap](ROADMAP.md) · [Contribute](CONTRIBUTING.md) · [Community guidelines](CODE_OF_CONDUCT.md)


I built this for my Bigscreen Beyond 2 because reaching for a VR controller is a hassle once I’m settled into my sim racing rig. My mouse is already beside the wheel, so why not control the SteamVR dashboard with just my head and mouse?

## How to use it

1. **Look and click.** Aim at a SteamVR dashboard control with your head. Tap the rear thumb button (Mouse 4) or whichever mouse button you assigned for VR clicks.
2. **Hold and drag.** Look at a floating window’s grab handle. Hold that same button and move your head to reposition the window.
3. **Scroll to adjust distance.** Keep holding the button and turn the scroll wheel to bring the window closer or push it farther away. Release the button to leave it in place.

## What you’ll see

**In the headset** · Open VR Mouse Controls in the SteamVR dashboard. Choose your click button, adjust scroll sensitivity or change Keyboard Backup. This preview uses the dashboard renderer with sample settings.

![VR dashboard with Rear selected, 100% sensitivity and Right Ctrl backup](docs/dashboard.png)

**On your monitor** · Open SteamVR Settings → VR Mouse Controls. These previews show the same settings with desktop blocking off (default) and on. The Windows left-click selector appears only when blocking is on.

![SteamVR desktop settings preview with blocking off and on](docs/desktop.png)


[Quick start](docs/INSTALL.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Performance](docs/PERFORMANCE.md) · [Changes](CHANGELOG.md) · [Dashboard tour](docs/demo.gif)


**For testers** extract VR-Mouse-Controls-0.4.0-beta.5-windows-x64.zip and read START-HERE.md before running VRMouseControls-Setup.exe. Use a separate test PC if you already have a development installation. The packaged driver still needs clean-machine validation.

[Optional setup launcher](VRMouse-Setup.bat) · [How to verify beta 5](docs/INSTALL.md#optional-setup-launcher)

**For developers** browse the [source](src), [installer](installer) and [tests](tests). See the [source review](docs/REVIEW.md) for limitations. Preview.html works offline and does not install anything.


## Try the preview

Download or extract the source folder and open [Preview.html](Preview.html) locally. The preview includes a setup walkthrough, button check, README and editable developer panel. All installation steps are simulated. The browser does not read your SteamVR configuration. The native Windows setup project is separate.

## Which mouse buttons work?

The driver listens for standard Windows inputs without a manufacturer or model list. Both wired and wireless devices can work. The same mapping applies to all connected mice. Physical position varies by model.

![Typical thumb buttons with the front as Mouse 5 and rear as Mouse 4](docs/mouse.png)

| Physical control | Windows input | Suggested use |
| --- | --- | --- |
| Rear thumb | Back, XBUTTON1, Mouse 4 | Default VR click |
| Front thumb | Forward, XBUTTON2, Mouse 5 | Alternative VR click |
| Wheel press | Middle click | Useful on three-button mice |
| Left or right | Standard primary or secondary click | Keep another way to operate Windows |
| Wheel rotation | Vertical scroll | Adjust distance while holding the VR button |

- **No side buttons?** Choose Middle or use Keyboard Backup. A two-button mouse can use Left or Right, but that button will be reserved for VR. A physical scroll wheel or equivalent wheel input is needed for distance.
- **Extra or programmable buttons?** In the mouse utility, map one to Back or Forward using a hardware profile if possible. Test it in SteamVR. If that fails, map it to an unused supported key such as F13 and select the same key under Keyboard Backup. The beta 5 download supports keyboard taps. The unreleased source also supports dragging if the device holds the key down until release. Use the assigned mouse button for wheel distance.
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

![Desktop clicks and reserved button](docs/windows.png)

![Keyboard Backup picker](docs/keys.png)

## Removal and privacy

Exit SteamVR. In Windows Settings → Apps → Installed apps, find **VR Mouse Controls**, choose **Uninstall** and confirm. If the entry is missing, exit SteamVR, reopen the verified setup and choose **Remove**. Keep the setup file until you have confirmed that Windows lists the app. SteamVR preferences stay saved. To repair or update, run setup again and select **Repair / update**. The helper uses a Windows mouse hook and the driver checks the selected key. Input and settings stay local. The helper logs status changes to bin\\win64\\VRMouse.log. Review logs and remove personal paths before sharing. Do not post private SteamVR configuration files.

## Developers

See [BUILD.md](BUILD.md), [CONTRIBUTING.md](CONTRIBUTING.md) and the [release checklist](RELEASE.md). The mockup is editable in Preview.html. Tests use simulated registration. An end-to-end clean-install test remains outstanding.

Derived from Matthieu Bucchianeri's [SteamVR Dashboard KeyboardNav 0.4](https://github.com/mbucchia/SteamVR-Dashboard-KeyboardNav/tree/0.4). No separate KeyboardNav installation is required. See the [MIT license](LICENSE) and [third-party notices](licenses) for OpenVR, Microsoft Detours and WIL. SteamVR and headset names belong to their respective owners.

## Support the project

Thanks for trying this in your rig. If it makes your time in VR easier, a star or a [short test report](https://github.com/hasondev/VR-Mouse-Controls/issues/new?template=session.md) helps me decide what to improve next. Tips are never required.
