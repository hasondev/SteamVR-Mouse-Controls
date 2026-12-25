# v1.0.0 verification

- The input tests cover taps, holds, overlapping releases, wheel routing and emergency recovery.
- The live [dashboard retention test](docs/PERFORMANCE.md) used the updated helper and keyboard-hold driver on one PC.
- The automated installer tests cover simulated registration, a locked temporary executable and protection of neighboring files.
- On one existing Windows 11 account, I ran the installer before the final spelling change from Explorer, repaired the installation, then canceled and completed removal through Windows Installed apps. The temporary executable disappeared automatically both times. Removal cleared the listing, program folder and driver registration. SteamVR preferences and unrelated driver registrations stayed intact.
- After reinstalling, Windows listed one copy. All 19 packaged files and the cached installer matched. SteamVR loaded the driver and dashboard with all six control preferences preserved.

The renamed setup passed automated tests with the same embedded driver package. The Windows walkthrough used the earlier spelling.

Still to verify on a fresh Windows account or PC are setup and removal. Physical keyboard dragging, emergency recovery and dashboard smoothness in the headset also need a hands-on check with this package.
