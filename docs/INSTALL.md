# Start here — VR Mouse Controls 0.4.0-beta.5

This unsigned Windows x64 beta registers a SteamVR driver for the current user. Only run builds you trust. Use a test machine first. To explore without installing, open Preview.html from the source ZIP.

## Install

1. Confirm .NET Framework 4.8 and SteamVR are installed. Launch SteamVR once, then exit it. Close any old VR Mouse helper.
2. If another VR Mouse or KeyboardNav registration exists, keep this installation separate. Do not remove your working development setup to try this beta.
3. Extract the whole ZIP. Compare the setup file with the supplied checksums. In PowerShell, run the following from the extracted folder.

       Get-FileHash .\VRMouseControls-Setup.exe -Algorithm SHA256

   To check the ZIP as well, run this in the folder containing the download.

       Get-FileHash .\VR-Mouse-Controls-0.4.0-beta.5-windows-x64.zip -Algorithm SHA256

4. Run VRMouseControls-Setup.exe and choose Install. The per-user target is %LOCALAPPDATA%\Programs\VRMouse. The driver starts the helper on headset activation. It does not require Windows sign-in startup.
5. Start SteamVR. On the monitor open Settings → VR Mouse Controls. Start with Rear (Mouse 4), sensitivity 100%, blocking No and Keyboard Backup Right Ctrl. Existing preferences can override defaults.
6. In the headset, look at a button and click. Hold the assigned button on a floating window handle to drag. Scroll while holding to change distance.

## Keep a way back

Both side buttons are reserved when mapping is active. If you choose a primary mouse button it will be captured too. Keep the keyboard nearby. Test the backup before enabling desktop blocking.

**Ctrl + Alt + M** restores desktop mouse controls and switches VR mouse mapping Off. Reassign the VR button in SteamVR Settings afterward. The shortcut does not disable Keyboard Backup. Exit SteamVR to stop the helper entirely.

## Repair or remove

Exit SteamVR. In Windows Settings → Apps → Installed apps, find **VR Mouse Controls**, choose **Uninstall** and confirm. You can discard the downloaded installer after installation. SteamVR preferences stay saved. To repair or update, run setup again and select **Repair / update**.


