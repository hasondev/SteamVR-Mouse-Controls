# Start here — SteamVR Mouse Controls 1.0.1

This unsigned Windows x64 build registers a SteamVR driver for the current user. Only run builds you trust. Use a test machine first. To explore without installing, open Preview.html from the source ZIP.

## Install

1. Confirm .NET Framework 4.8 and SteamVR are installed. Launch SteamVR once, then exit it. Close any old VR Mouse helper.
2. If you already installed v1.0.0 or the packaged beta, use **Repair / update**. You can keep your existing settings. A separate development driver or KeyboardNav registration can conflict. Use its original uninstaller before changing installations.
3. Extract the whole ZIP. Compare the setup file with the supplied checksums. In PowerShell, run the following from the extracted folder.

       Get-FileHash .\VRMouseControls-Setup.exe -Algorithm SHA256

   To check the ZIP as well, run this in the folder containing the download.

       Get-FileHash .\SteamVR-Mouse-Controls-1.0.1-windows-x64.zip -Algorithm SHA256

4. Run **VRMouseControls-Setup.exe**. Choose **Install** for a new installation or **Repair / update** for an existing one. The per-user target is %LOCALAPPDATA%\Programs\VRMouse. The driver starts the helper on headset activation. It does not require Windows sign-in startup.
5. Start SteamVR. On the monitor open Settings → VR Mouse Controls. Start with Rear (Mouse 4), sensitivity 100%, blocking No and Keyboard Backup Right Ctrl. Existing preferences can override defaults.
6. In the headset, look at a button and click. Hold the assigned button on a floating window handle to drag. Scroll while holding to change distance.

## Keep a way back

Both side buttons are reserved when mapping is active. If you choose a primary mouse button it will be captured too. Keep the keyboard nearby. Test the backup before enabling desktop blocking.

**Ctrl + Alt + M** restores desktop mouse controls and switches VR mouse mapping Off. Reassign the VR button in SteamVR Settings afterward. The shortcut does not disable Keyboard Backup. Exit SteamVR to stop the helper entirely.

## Repair or remove

Exit SteamVR. In Windows Settings → Apps → Installed apps, find **SteamVR Mouse Controls**, choose **Uninstall** and confirm. If the entry is missing, exit SteamVR, reopen the verified setup and choose **Remove**. Keep the setup file until you have confirmed that Windows lists the app. SteamVR preferences stay saved. Close the confirmation window to let Windows PowerShell clean up the temporary uninstaller. If your PC blocks PowerShell, use **Remove** from the extracted installer instead. To repair or update, run setup again and select **Repair / update**.

## Optional setup launcher

The **v1.0.1 Windows ZIP** includes the optional VRMouse-Setup.bat next to VRMouseControls-Setup.exe. You can still run setup directly.

Double-click the batch file to check the setup SHA-256 and open the usual Install, Repair / update or Remove window. You choose the action. Exit SteamVR before changing the installation. The check only confirms a match with the expected file. The installer is unsigned.

To verify without opening setup, run **.\VRMouse-Setup.bat --check** from the extracted folder. Exit codes are 0 for a match, 2 for a missing file and 3 for a mismatch or verification error. Other builds, including local rebuilds, require their own checksums.
