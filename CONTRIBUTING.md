# Contributing to VR Mouse Controls

## Prototype a change

Open Preview.html in a desktop browser. Use Developer to edit the welcome copy, accent, VR click and sensitivity. Apply to preview updates the walkthrough. Export mockup saves a self-contained copy. Export JSON contains two proposed settings for manual review. Neither action edits the driver or SteamVR.

Edit installer/Preview.template.html for layout changes. Run the following from the source root in PowerShell 7 after changing the template, README or illustrations.

    ./installer/BuildPreview.ps1

The generated HTML embeds local images and a limited Markdown reader. Native setup uses the embedded README.md as plain text. The interactive HTML design is a separate concept and does not launch native setup.

## Code map

| Area | Edit here |
| --- | --- |
| Dashboard layout, button targets and key choices | src/Panel.cs |
| DirectX upload and fallback | src/Texture.cs |
| Windows hook, emergency release and settings sync | src/VRMouse.cs |
| SteamVR headset integration and keyboard input | src/HmdShimDriver.cpp |
| Driver heartbeat and wheel logic | src/SharedMemory.h and src/DepthWheel.h |
| SteamVR settings | assets/resources/settings |
| Native per-user setup and removal | installer/Setup.cs |
| Input and setup regression tests | tests |

Keep mouse IDs consistent across the helper, settings schema, documentation and preview. Off is 0. Rear and Front are 1 and 2. Middle, Left and Right are 3, 4 and 5. Browser button numbers have a different order. Do not pass browser IDs straight to the driver.

## Review

Build using BUILD.md. Exercise both successful and failed recovery, a held button during disconnect and a blocked desktop. Review RELEASE.md before sharing a binary. Include the Windows and SteamVR versions, headset, actual button signals and reproducible steps in bug reports. Remove usernames, computer paths and private logs. Never attach a whole SteamVR config.
