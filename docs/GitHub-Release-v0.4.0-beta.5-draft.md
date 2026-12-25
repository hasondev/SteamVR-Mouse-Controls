# VR Mouse Controls v0.4.0-beta.5

**Pre-release · Windows x64 · SteamVR · Unsigned**

I built this for my Bigscreen Beyond 2 because reaching for a VR controller is a hassle once I’m settled into my sim racing rig. My mouse is already beside the wheel, so why not control the SteamVR dashboard with just my head and mouse?

## How to use it

1. **Look and click.** Aim at a SteamVR dashboard control with your head. Tap the rear thumb button (Mouse 4) or whichever mouse button you assigned for VR clicks.
2. **Hold and drag.** Look at a floating window’s grab handle. Hold that same button and move your head to reposition the window.
3. **Scroll to adjust distance.** Keep holding the button and turn the scroll wheel to bring the window closer or push it farther away. Release the button to leave it in place.

## What you’ll see

**In the headset** · Open VR Mouse Controls in the SteamVR dashboard. Choose your click button, adjust scroll sensitivity or change Keyboard Backup. This preview uses the dashboard renderer with sample settings.

![VR dashboard with Rear selected, 100% sensitivity and Right Ctrl backup](dashboard.png)

**On your monitor** · Open SteamVR Settings → VR Mouse Controls. These previews show the same settings with desktop blocking off (default) and on. The Windows left-click selector appears only when blocking is on.

![SteamVR desktop settings preview with blocking off and on](desktop.png)


## What’s included

- **VR clicks** can use five standard Windows mouse buttons. Scroll sensitivity runs from 25% to 200%.
- **Desktop clicks** lets you reserve one Windows left-click button and optionally block other clicks and scrolling. Blocking starts off.
- **Keyboard Backup** offers 25 choices, including Right Ctrl by default. Change the key or switch it off in the headset or on the monitor.
- **Dashboard rendering** uses a persistent DirectX texture while the panel is open. This resolved flashing during hover on the development headset.
- **Recovery** with Ctrl + Alt + M releases Windows controls and sets mouse mapping to Off. Choose a mouse button again to resume.

## Which file should I use?

| File | Purpose |
| --- | --- |
| VR-Mouse-Controls-0.4.0-beta.5-windows-x64.zip | Windows setup, quick start, troubleshooting and notices |
| VR-Mouse-Controls-0.4.0-beta.5-source.zip | Source, tests, build instructions and editable offline preview |
| VR-Mouse-Controls-0.4.0-beta.5-SHA256.txt | SHA-256 hashes for both ZIPs and the extracted setup |

## Getting started

1. Use a Windows x64 test PC with .NET Framework 4.8 and working SteamVR. Run SteamVR once and exit it.
2. Extract the Windows ZIP and read START-HERE.md. Keep existing development installs separate. Setup checks for conflicting VR Mouse and KeyboardNav registrations.
3. Run VRMouseControls-Setup.exe and choose Install. Restart SteamVR and open Settings → VR Mouse Controls.
4. Test Rear (Mouse 4) and Right Ctrl with blocking off before trying other assignments. Both standard side buttons are reserved while mapping is active.

## Testing and limits

The installed development helper averaged 65.2 MiB of resident RAM over a 30-second idle sample before opening the panel. The active dashboard uses extra graphics resources. No in-race FPS benefit is claimed.

The x64 build and automated input and setup tests passed. The automated setup suite used simulated registration.

In a separate isolated test on Windows 11 Pro, the checksummed beta 5 installer logic used Valve's registration tool with a temporary paths file and Windows registry area. Installation registered one test driver. Repair restored a missing helper byte for byte. Removal using the cached setup cleared the registration, app entry and program folder after the test download was moved away. An unrelated test registration and all 17 monitored live files were unchanged. This test exercised the installer logic directly. A clean desktop install, packaged headset session and uninstall through Windows Settings still need verification. The packaged driver and OpenVR library differ from the development installation. Clean-machine installation, upgrade, removal and cross-headset testing remain open.

The same mapping applies to all mice. Try mapping vendor-specific buttons to hardware Back or Forward. F13 through Keyboard Backup is a click-only fallback. Software-generated clicks, elevated applications and raw input can behave differently.

Exit SteamVR and uninstall VR Mouse Controls through Windows Settings → Apps → Installed apps. You do not need to keep the installer. Saved SteamVR preferences remain. Include your headset, mouse, Windows version and SteamVR channel in feedback. Redact personal paths before sharing logs.
