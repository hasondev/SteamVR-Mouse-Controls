# Security reporting

The current review target is **0.4.0-beta.5** for Windows x64. There is no separate maintenance branch for earlier prototypes.

If you find unexpected input capture, a failure to release controls, an installer writing outside its folder or unintended data disclosure, **avoid posting sensitive details in Issues, Discussions or Discord**.

- While the repository is private, use the private channel through which the maintainer invited you. Ask for a confidential reporting route before sending any evidence.
- When available, use **Security → Advisories → Report a vulnerability** on GitHub. If the button is absent, request a private contact from the maintainer without disclosing the problem publicly.

Include the build and file hash, Windows version, SteamVR channel, impact, relevant settings and minimal safe reproduction steps. Redact account names, device IDs, local paths and tokens. Do not send entire logs or personal configurations.

For immediate recovery, press **Ctrl + Alt + M**, turn Keyboard Backup off if needed and exit SteamVR. If the helper has stopped responding, exit SteamVR before further testing.

## Installation boundaries

Run only a trusted package in a standard Windows account. Beta 5 is unsigned. Compare its SHA-256 with a trusted copy of the manifest. A checksum alone cannot prove who published a file. The installer reads the current user's SteamVR paths and relies on the local SteamVR registration tool. Review [privacy](PRIVACY.md) and [the release checklist](RELEASE.md) before testing.
