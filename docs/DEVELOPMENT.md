# Development notes

A headset system-click binding routes dashboard clicks through SteamVR. The driver starts a sibling helper when the headset activates. The helper uses a Windows mouse hook and a shared input mapping with a driver heartbeat. Keyboard Backup follows the configured key independently. The DirectX overlay reuses a texture across hover changes.

The developer installation uses a separate helper location. Installing this build over it is unsupported. This repository packages the helper beside the native driver. See [build steps](../BUILD.md), [source map](../CONTRIBUTING.md) and [test gates](../RELEASE.md).
