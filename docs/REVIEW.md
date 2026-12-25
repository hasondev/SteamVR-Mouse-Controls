# Beta 5 source review

This is a maintainer review of the Windows source and release packaging. It does not certify runtime behavior or audit the internals of SteamVR, Windows or third-party binaries.

## Findings

| Area | Evidence | Action |
| --- | --- | --- |
| Input | VRMouse.cs handles global mouse clicks and wheel events. HmdShimDriver.cpp polls the configured backup key and checks modifiers. | Explain desktop effects, the default reservation of both thumb buttons and recovery before testing. |
| Diagnostics | VRMouse.log appends settings, process ID, timestamps and exceptions. Driver messages enter SteamVR diagnostics. No automatic log rotation was found. | Limit retention in a future build. Clear the helper log with SteamVR closed and redact reports. |
| Data flow | Reviewed runtime and installer code contains no project analytics or automatic log submission. The browser preview exports local files on request. | Keep changes to networking and diagnostics visible in reviews. No packet capture was performed. |
| Driver | SteamVR loads the native driver. It hooks headset registration in the SteamVR process using Detours and starts the sibling helper. Shared memory checks session, PID, protocol and freshness. | Use a trusted account and runtime. Treat same-user processes as trusted. Recheck after SteamVR updates. |
| Setup | Setup runs as the current user and uses the locally registered SteamVR tool. Removal starts a temporary setup copy. The package is unsigned. | Test a clean account, cancelled removal, interrupted setup and uninstall after discarding the download. Check temporary-file cleanup and signing. |
| Build | Dependencies are downloaded by build.ps1. Main adds SHA-256 checks for both NuGet archives alongside the existing OpenVR check. | Build from a fresh checkout. Already extracted dependency folders are trusted. The source archive includes these checks. The unchanged Windows installer was built before the documentation refresh. |
| Community | The workflow uses a pinned checkout with a read-only token and no retained credentials. | Review workflow changes carefully. Keep publication manual and do not add secrets to PR builds. |

See [privacy](../PRIVACY.md), [reporting](../SECURITY.md) and [hardware tests](../RELEASE.md).
