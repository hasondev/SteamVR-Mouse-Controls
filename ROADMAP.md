# VR Mouse Controls roadmap

These are priorities for discussion. Timing depends on testing and community feedback.

## Current beta · 0.4.0-beta.5

Head-directed selection, hold and drag, wheel distance, desktop click controls, Keyboard Backup and per-user Windows removal. The development setup ran on a Bigscreen Beyond 2 with two five-button mice. The packaged build still needs a clean-machine test.

## From beta to 1.0

Timing starts with the first packaged test session. These are estimates for a solo maintainer. A failed recovery or uninstall check pauses promotion until the fix is retested.

| Window | Milestone | Decision |
| --- | --- | --- |
| Days 1–3 | Beta 5 and any corrective beta | Collect [session reports](https://github.com/jiposada/VR-Mouse-Controls/issues/new?template=session.md). Prioritize input recovery, startup and removal. |
| Days 4–7 | Release candidate if ready | Freeze features. Test an upgrade from the previous installer, preserved preferences, recovery and rollback. |
| Days 7–14 or later | Stable 1.0 decision | Review at least five sessions including a long session, ten SteamVR restarts and repeated dashboard use. Document the hardware tested. Resolve reproducible crashes, stuck inputs and unexplained memory growth before promotion. |
| After 1.0 | Maintenance | Patch regressions first. Group optional features into minor releases. Include upgrade notes, known issues and checksums with each release. |

[Update and recovery instructions](docs/UPGRADES.md) · [Share feedback](https://github.com/jiposada/VR-Mouse-Controls/issues/new/choose)

## Before public downloads

- [ ] Install on a clean Windows x64 account, verify one helper and test repair. Discard the original download, uninstall from Installed apps and verify unrelated drivers and preferences survive.
- [ ] Check recovery while holding a window, reconnecting a mouse, losing the headset and restarting SteamVR.
- [ ] Test standard three-button and five-button mice, remapped inputs and another headset. Record unsupported combinations.
- [ ] Compare idle memory, CPU and frame timing in the same replay. Publish conditions alongside the results.
- [ ] Review log size, temporary setup cleanup, dependency integrity, signing, notices and release hashes.

## Next candidates

- Decide whether users want to keep the unused thumb button available to Windows.
- Explore separate profiles for different mice and accessible controls for seated users.
- Improve recovery messages and diagnostics using feedback from compatibility reports.

See the [test checklist](RELEASE.md) and [contribution guide](CONTRIBUTING.md).
