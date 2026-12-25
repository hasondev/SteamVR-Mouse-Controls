# SteamVR Mouse Controls

Control the **SteamVR dashboard without VR controllers**. Look at a control to aim, click with your mouse, and hold to drag a floating window.

**[Download for Windows x64](https://github.com/jiposada/Steam-VR-Mouse-Controls/releases) · [Setup](docs/INSTALL.md) · [What’s new in v1.0.0](CHANGELOG.md)**

**[Buy me a coffee](https://venmo.com/u/jiposada)** · Venmo @jiposada

I built this for my Bigscreen Beyond 2. Once I’m strapped into my sim racing rig, my mouse is right beside the wheel. I wanted to move a dashboard window without reaching for a controller.

## Get started

1. Launch SteamVR once, then exit it. Extract the Windows ZIP and run **VRMouseControls-Setup.exe**. The installer is unsigned. [Check the download](docs/INSTALL.md) before running it.
2. Start SteamVR and open **Settings → VR Mouse Controls**. The default is the rear thumb button (Mouse 4).
3. Look at a dashboard control and tap to click. To move a floating window, hold its grab handle and turn your head. Scroll while holding the mouse button to change its distance. Release to drop it.

![Mouse showing the rear and front thumb buttons](docs/mouse.png)

## Where does my mouse click go?

When SteamVR activates your headset, VR Mouse Controls starts automatically. Once the driver connects, your chosen button sends clicks to SteamVR. Here’s how the default rear button works.

![With SteamVR closed or the VR mouse button set to Off, Mouse 4 works normally in Windows. With the driver connected and Mouse 4 selected, it controls SteamVR.](docs/mouse-routing.png)

**Hiding the dashboard keeps the mapping active.** Both thumb buttons stay reserved, so pressing Back or Forward won’t navigate a browser on your monitor. If you assign a different button to VR, that button is reserved too.

To use the mouse normally, exit SteamVR or set **Mouse Button for VR Clicks** to **Off**. For a quick reset, press **Ctrl + Alt + M**. This also turns off desktop blocking. Select your VR button again to resume.

**Keyboard Backup** defaults to Right Ctrl. Tap to click or hold to drag. When both inputs are held, release both to drop the window. Wheel distance still requires the mouse button.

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
