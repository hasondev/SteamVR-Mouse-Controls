# VR Mouse Controls roadmap

These are priorities for discussion. Timing depends on testing and community feedback.

## Current beta · 0.4.0-beta.5

Head-directed selection, hold and drag, wheel distance, desktop click controls, Keyboard Backup and per-user Windows removal. The development setup ran on a Bigscreen Beyond 2 with two five-button mice. The packaged build still needs a clean-machine test.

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
