# Steam VR Mouse Controls

Control the **SteamVR dashboard without VR controllers**. Look at a control to aim, click with your mouse, and hold to drag a floating window.

**[Download for Windows x64](https://github.com/hasondev/Steam-VR-Mouse-Controls/releases) · [Setup](docs/INSTALL.md) · [What’s new in v1.0.0](CHANGELOG.md)**

**Tips & sponsorships** · GitHub Sponsors setup is pending. In the meantime, a star or a [quick report from your rig](https://github.com/hasondev/Steam-VR-Mouse-Controls/issues/new?template=session.md) helps me improve the controls.

I built this for my Bigscreen Beyond 2. Once I’m strapped into my sim racing rig, my mouse is right beside the wheel. I wanted to move a dashboard window without reaching for a controller.

## Get started

1. Launch SteamVR once, then exit it. Extract the Windows ZIP and run **VRMouseControls-Setup.exe**. The installer is unsigned. [Check the download](docs/INSTALL.md) before running it.
2. Start SteamVR and open **Settings → VR Mouse Controls**. The default is the rear thumb button (Mouse 4).
3. Look at a dashboard control and tap to click. To move a floating window, hold its grab handle and turn your head. Scroll while holding the mouse button to change its distance. Release to drop it.

![Mouse showing the rear and front thumb buttons](docs/mouse.png)

**Keyboard Backup** defaults to Right Ctrl. Tap to click or hold to drag. When both inputs are held, release both to drop the window. Wheel distance still requires the mouse button.

**Desktop recovery** · Both thumb buttons are reserved while mapping is active. A selected primary button is also captured. Keep desktop blocking off until you’ve tried the controls. **Ctrl + Alt + M** restores Windows input and switches the VR mouse binding off. Select it again to resume.

## In the headset

Choose your mouse button, adjust wheel sensitivity or change the backup key.

![VR Mouse Controls dashboard with the rear button and Right Ctrl selected](docs/dashboard.png)

## On the monitor

Turn on desktop blocking to choose which button still left-clicks in Windows.

![SteamVR desktop settings with desktop blocking off and on](docs/desktop.png)

## Compatibility and help

Windows x64, .NET Framework 4.8 and SteamVR are required. The driver recognizes standard left, right, middle, Back and Forward buttons across connected mice. For extra buttons, try mapping one to Back or Forward in your mouse’s hardware profile. Vendor macros may not work. This controls dashboard interactions, not in-game hand tracking.

[Update or remove](docs/UPGRADES.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Performance tests](docs/PERFORMANCE.md) · [Build](BUILD.md) · [Privacy](PRIVACY.md) · [Security](SECURITY.md)

Based on Matthieu Bucchianeri’s [SteamVR Dashboard KeyboardNav 0.4](https://github.com/mbucchia/SteamVR-Dashboard-KeyboardNav/tree/0.4). No separate KeyboardNav installation is required. [MIT license](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md)

Independent community project. SteamVR and headset names belong to their respective owners.
