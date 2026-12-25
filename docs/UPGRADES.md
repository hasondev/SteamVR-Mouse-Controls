# Updating VR Mouse Controls

Check [Releases](https://github.com/jiposada/Steam-VR-Mouse-Controls/releases) for the version you want and read its compatibility notes. Updates are manual. Keep a verified copy of your last installer.

## Before changing versions

1. In Windows Settings → Apps → Installed apps, find Steam VR Mouse Controls (VR Mouse Controls in the beta) and note your current version. Keep its original Windows ZIP available for recovery.
2. Note your VR button, sensitivity, Windows button and Keyboard Backup choices. Confirm you can release desktop control with Ctrl + Alt + M. Exit SteamVR.
3. Download the Windows x64 ZIP and the SHA-256 file for the **same release**. Extract the ZIP to its own folder. Compare the ZIP and setup hashes with that release’s manifest using [the setup guide](INSTALL.md) with the filename for your version. Stop if they differ. Review any unsigned-app warnings.

## Install the update

Use these steps only for a prior **per-user installer** release that the new release supports. Development builds and separate KeyboardNav installations use different registration paths. If setup reports a conflict, stop and consult [troubleshooting](TROUBLESHOOTING.md).

1. Open the **new** VRMouseControls-Setup.exe and select **Repair / update**. If you expected an existing installation and only see Install, check which Windows account and installer version you are using.
2. Confirm the version in Installed apps. Launch SteamVR and open VR Mouse Controls. Check your choices before enabling desktop blocking.
3. Try a click and a short drag, then exit SteamVR and confirm normal desktop clicks. Report any unexpected reset, duplicate helper or launch problem.

## Recovery

Press Ctrl + Alt + M if needed. Exit SteamVR. Use Settings → Apps → Installed apps → Steam VR Mouse Controls → Uninstall. Preferences may remain in SteamVR. Reinstall your previous verified package if its release notes support it. A downgrade may not understand newer preferences. Avoid deleting SteamVR configuration or unrelated drivers.

## Help choose the next fix

[Send a session or upgrade report](https://github.com/jiposada/Steam-VR-Mouse-Controls/issues/new?template=session.md) even if everything worked. Choose [another report type](https://github.com/jiposada/Steam-VR-Mouse-Controls/issues/new/choose) for bugs, compatibility or feature ideas. The form is manual and sends nothing until you submit. You can report without attaching logs. Use [private reporting instructions](../SECURITY.md) for security issues.
