# v1.0.3 source guide

[Full diff from v1.0.2](https://github.com/hasondev/SteamVR-Mouse-Controls/compare/v1.0.2...v1.0.3) · [Tagged source](https://github.com/hasondev/SteamVR-Mouse-Controls/tree/v1.0.3) · [Test coverage](../RELEASE.md)

## From a mouse press to a reset

[VRMouse.cs](../src/VRMouse.cs#L218-L241) captures the assigned dashboard mouse button once per press. [QuickGate.cs](../src/QuickGate.cs#L7-L8) uses elapsed milliseconds for both thresholds.

```csharp
    static readonly Timer quickTimer=new Timer { Interval=12 };
    const long RingMs=1000, ResetMs=2300;
```

| Dashboard state | Mouse gesture | Result |
| --- | --- | --- |
| Closed throughout the hold | Press and release | Opens the dashboard on release, regardless of duration. |
| Open | Release before 1 second | Closes the dashboard. |
| Open | Hold for 1 second | Starts the green ring in the headset. |
| Open | Release during the next 1.3 seconds | Hides the ring and leaves the view alone. |
| Open | Reach 2.3 seconds | Sends one Quick Recenter request and shows a checkmark. |
| Open | Keep holding after the reset | Sends no further requests until a fresh press. |

The [release handler](../src/QuickGate.cs#L47-L59) handles button-up between timer ticks. The [timer callback](../src/QuickGate.cs#L77-L105) cancels a pending request when the dashboard changes state, input becomes unavailable, or the interval between samples exceeds 150 ms. The [keyboard backup](../src/DashboardKey.cs) uses the existing dashboard toggle path.

## Sending one request to SteamVR

The helper checks the driver heartbeat, ring visibility and dashboard state before submitting the request. The [shared mapping](../src/SharedMemory.h) carries the request to the [existing headset driver](../src/HmdShimDriver.cpp#L206). The driver consumes the timestamp once. [QuickPulse.h](../src/QuickPulse.h) controls the press and release edges and rejects stale requests.

The [headset profile](../assets/resources/input/vrmouse_hmd_profile.json) adds a dedicated button. The [compositor binding](../assets/resources/input/vrcompositor_bindings_vrmouse_hmd.json) connects it to `/actions/quickrecenter/in/Recenter`. The helper draws the green countdown. SteamVR performs the reset. No extra virtual controller or desktop menu is required.

## Drawing the ring

[GreenRing.cs](../src/GreenRing.cs) presents a head-relative overlay that accepts no input. Its 79 transparent frames share a pixel buffer. Groups of up to eight frames share a decompression stream. A seek can skip to a new group, and cancellation closes the current stream. [Texture.cs](../src/Texture.cs) uses the dashboard’s Direct3D 11 device with a separate texture for the ring. Raw RGBA is the fallback.

## Reproducing the checks

- [QuickTests.cs](../tests/QuickTests.cs) covers assignment choices, time boundaries, early release, repeat holds and stale requests.
- [RingTransport.cs](../tests/RingTransport.cs) checks overlay placement, texture reuse and cleanup using a simulated SteamVR endpoint.
- [MemoryStress.cs](../tests/MemoryStress.cs) records memory, handle counts and CPU samples for both rendering paths.
- [SetupTests.cs](../tests/SetupTests.cs) exercises the update from v1.0.2 and verifies preference retention and recovery.

[Build instructions](../BUILD.md) · [Previous source guide](https://github.com/hasondev/SteamVR-Mouse-Controls/blob/v1.0.2/docs/SOURCE-CHANGES.md)
