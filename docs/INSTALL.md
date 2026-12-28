# Start here — SteamVR Mouse Controls 1.0.2

This unsigned Windows x64 build registers a SteamVR driver for the current user. Only run builds you trust. Use a test machine first. The older offline preview covers earlier controls. See the README for the current screens.

## Install

1. Confirm .NET Framework 4.8 and SteamVR are installed. Launch SteamVR once, then exit it. Close any old VR Mouse helper.
2. Existing versions offer maintenance options. See [updating](UPGRADES.md) before choosing Clean install. A separate development driver or KeyboardNav registration can conflict. Use its original uninstaller before changing installations.
3. Extract the whole ZIP. Compare the setup file with SHA256.txt inside the extracted ZIP. In PowerShell, run the following from the extracted folder.

       Get-FileHash .\VRMouseControls-Setup.exe -Algorithm SHA256

   Compare the ZIP hash with the separate SHA-256 list for the same release. Run this in the download folder.

       Get-FileHash .\SteamVR-Mouse-Controls-1.0.2-windows-x64.zip -Algorithm SHA256

4. Run **VRMouseControls-Setup.exe**. Choose **Install** for defaults or **Reinstall** to reuse saved preferences. **Repair** restores a current installation. **Clean install** resets only VR Mouse Controls preferences after confirmation. The per-user target is %LOCALAPPDATA%\Programs\VRMouse. The driver starts the helper on headset activation. It does not require Windows sign-in startup.
5. Start SteamVR. On the monitor open Settings → VR Mouse Controls. Check Dashboard (Mouse 5 and Home), VR clicks (Mouse 4 and Right Ctrl), sensitivity 100% and blocking Off. Existing preferences can override defaults.
6. In the headset, look at a button and click. Hold the assigned button on a floating window handle to drag. Scroll while holding to change distance.

## Keep a way back

Both side buttons are reserved when mapping is active. If you choose a primary mouse button it will be captured too. Keep the keyboard nearby. Test the backup before enabling desktop blocking.

**Ctrl + Alt + M** restores desktop mouse controls and switches VR mouse mapping Off. Reassign both mouse actions in SteamVR Settings afterward. The shortcut leaves the keyboard backups unchanged. Exit SteamVR to stop the helper entirely.

## Repair or uninstall

Exit SteamVR. In Windows Settings → Apps → Installed apps, find **SteamVR Mouse Controls**, choose **Uninstall** and confirm. If the entry is missing, exit SteamVR, reopen the verified setup and choose **Uninstall**. Keep the setup file until you have confirmed that Windows lists the app. Leave **Also remove saved preferences** unchecked to keep your controls. Close the confirmation window to let Windows PowerShell clean up the temporary uninstaller. If your PC blocks PowerShell, use **Uninstall** from the extracted installer instead. Select **Repair** to restore the same version or **Reinstall** to update while keeping preferences.
