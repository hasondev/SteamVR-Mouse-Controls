# v1.0.3 verification

## Headset and simulator

The live headset check passed with SteamVR 2.19.7. The tester confirmed the dashboard stayed open, early release canceled the countdown, holding past the reset did not repeat it, and a fresh press rearmed it. SteamVR logged one driver request and a matching compositor reset in the observed window. Repeat behavior was also exercised in automated tests.

The ring is a headset overlay. Visibility in the desktop VR View mirror was not verified. The [countdown replay](docs/recenter.gif) uses simulated input to illustrate the timing. Its timer and reset count are annotations.

## Windows installer

A live **Reinstall** from a v1.0.2 installation with the earlier countdown build preserved preferences. One driver registration and one helper were active after restarting SteamVR. The public installer includes the updated README and the exact same application payload as the headset-tested build. The installer wrapper with the new README passed simulated setup tests.

The unsigned installer inside the Windows ZIP has this SHA-256 value.

    c8498828894f8482df927b99a431a0f324985dde03634d7f7e5b24b49d5daaa8  VRMouseControls-Setup.exe

Compare the ZIP itself with the separate [release checksums](https://github.com/hasondev/SteamVR-Mouse-Controls/releases/download/v1.0.3/SteamVR-Mouse-Controls-1.0.3-SHA256.txt). See [installation](docs/INSTALL.md) for the verification commands.

## Automated coverage

- Tested 100 timing and routing cases across five mouse assignments and 100 consecutive reset/cancel pairs without restarting.
- Checked missed frames, cancellation, stale requests, driver readiness, dashboard transitions, visibility and input recovery. All 79 decoded RGBA frames matched the approved artwork.
- Tested keyboard backup, mouse routing, drag and wheel input, desktop click blocking, emergency recovery, hidden-panel resources and headset registration ownership.
- Exercised simulated upgrades from v1.0.0, v1.0.1 and v1.0.2, plus current-version repair, prior preferences, installation conflicts, rollback and uninstall.

## Measurement methods

The optional [renderer test](Test-Memory.ps1) compares the initial green countdown implementation with the decoder in v1.0.3. Each build ran 440 Direct3D 11 cycles and 440 raw RGBA cycles against a simulated VR endpoint. Each path alternated 220 complete animations with 220 cancellations.

The comparison excludes warm-up and uses cycles 80 through 440. Snapshots every 40 cycles included forced garbage collection. Temporary allocation totals include the harness and count all managed allocations during the interval. They do not represent the amount of RAM in use at once.

| Isolated workload | First countdown build | v1.0.3 |
| --- | ---: | ---: |
| Direct3D managed allocation volume | 1,207.39 MiB | 353.25 MiB |
| Raw RGBA managed allocation volume | 1,207.37 MiB | 353.25 MiB |
| Direct3D private memory change | +1.555 MiB | +1.027 MiB |
| Raw RGBA private memory change | +0.004 MiB | +0.004 MiB |

The new decoder reduced temporary managed allocation volume by about 71% in this workload. After warm-up, managed memory after collection and process handle counts stayed stable. Direct3D private memory rose from 75.94 to 76.96 MiB and remained there for eight seconds idle. It fell to 42.34 MiB after device disposal.

## Scope

These results measure the isolated renderer. Long-session memory behavior in SteamVR and effects on game performance remain unverified. The original v1.0.2 release did not include the green countdown.

[Source guide](docs/SOURCE-CHANGES.md) · [Build instructions](BUILD.md) · [Report a problem](https://github.com/hasondev/SteamVR-Mouse-Controls/issues/new/choose)
