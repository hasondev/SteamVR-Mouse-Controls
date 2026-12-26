# SteamVR Mouse Controls

I built SteamVR Mouse Controls for my Bigscreen Beyond 2 so I could use the **SteamVR dashboard with just my head and mouse**. When I’m strapped into my sim rig, my mouse is right beside the wheel. Why reach for a controller just to move a window?

**41-second VR dashboard walkthrough** · See how I adjust scroll sensitivity and move a floating window in my Bigscreen Beyond 2.

https://github.com/user-attachments/assets/a8158dd6-653f-40e3-a257-77ff05b3f307

**[Download for Windows x64](https://github.com/hasondev/SteamVR-Mouse-Controls/releases) · [Setup](docs/INSTALL.md) · [What’s new in v1.0.1](CHANGELOG.md)**

**[Buy me a coffee](https://venmo.com/u/jiposada)**

With what Index controllers cost these days, I figured I’d share this with anyone else who plays seated. It’s been a huge quality-of-life improvement for me when I sim race. It’s free and open source, and I’d love to hear your feedback and tips for improvement!

## Get started

1. Launch SteamVR once, then exit it. Extract the Windows ZIP and run **VRMouseControls-Setup.exe**. If you have v1.0.0 installed, choose **Repair / update**. The installer is unsigned. [Check the download](docs/INSTALL.md) before running it.
2. Start SteamVR and open **Settings → VR Mouse Controls**. The default is the rear thumb button (Mouse 4).
3. Look at a dashboard control and tap to click. To move a floating window, hold its grab handle and turn your head. Scroll while holding the mouse button to change its distance. Release to drop it.

![Mouse showing the rear and front thumb buttons](docs/mouse.png)

## Where do my clicks go?

When SteamVR activates your headset, VR Mouse Controls starts automatically. Once the driver connects, your chosen button sends clicks to SteamVR.

![Windows receives clicks from the assigned mouse button when SteamVR is closed or the binding is off. When the binding is active, SteamVR receives those clicks.](docs/mouse-routing.png)

**Hiding the dashboard keeps VR clicks active.** The assigned button still goes to SteamVR, and the side buttons won’t go Back or Forward in your browser.

To use the mouse normally, exit SteamVR or set **Mouse Button for VR Clicks** to **Off**. For a quick reset, press **Ctrl + Alt + M**. This also turns off desktop blocking. Select your VR button again to resume.

**Keyboard Backup** defaults to Right Ctrl. Tap to click or hold to drag. When both inputs are held, release both to drop the window. Wheel distance still requires the mouse button.

## In the headset

Choose your mouse button, adjust wheel sensitivity or change the backup key.

![VR Mouse Controls dashboard with the rear button and Right Ctrl selected](docs/dashboard.png)

## On the monitor

**Block other desktop clicks and scrolling**

I leave this off. I added it for anyone who wants to dedicate their mouse to VR and keep one button for left-clicking in Windows.

- **No** — Leave this off for everyday use. With a thumb button assigned to VR, you can still left-click, right-click and scroll on your PC. Hold the VR button to use the wheel in VR.
- **Yes** — For mostly VR use, pick one other button under **Windows Left Click (Monitor)**. For example, the rear thumb button clicks in VR and the front one left-clicks on your PC. Windows ignores other clicks and scrolling.

![SteamVR desktop settings with desktop blocking off and on](docs/desktop.png)

## Compatibility and help

Windows x64, .NET Framework 4.8 and SteamVR are required. The driver recognizes standard left, right, middle, Back and Forward buttons across connected mice. For extra buttons, try mapping one to Back or Forward in your mouse’s hardware profile. Vendor macros may not work. This controls dashboard interactions, not in-game hand tracking.

[Update or remove](docs/UPGRADES.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Performance tests](docs/PERFORMANCE.md) · [Build](BUILD.md) · [Privacy](PRIVACY.md) · [Security](SECURITY.md)

SteamVR Mouse Controls is based on [KeyboardNav 0.4](https://github.com/mbucchia/SteamVR-Dashboard-KeyboardNav/tree/0.4). You don’t need to install KeyboardNav separately.

## Special Thanks

Thank you, **Matthieu Bucchianeri**, for creating [SteamVR Dashboard KeyboardNav](https://github.com/mbucchia/SteamVR-Dashboard-KeyboardNav) and sharing the source code. Being able to use the dashboard from my sim rig without reaching for a controller made a huge difference for me. Your work gave me the starting point for SteamVR Mouse Controls, my first open-source release.

---

[MIT license](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md)

Independent community project. SteamVR and headset names belong to their respective owners.
