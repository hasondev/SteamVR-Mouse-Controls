# v1.0.2 verification

## Headset and simulator

I tested the refactored Windows x64 build with SteamVR and iRacing on my own setup. I opened and closed the dashboard while in the simulator and confirmed the build was stable for my use. I also tested Home and Block All during development.

During an earlier local upgrade, all 20 installed payload files matched the tested package. The saved SteamVR settings and driver registration were unchanged. This was an upgrade on an existing account. I verified live icon hiding and restoration in VR and checked the three section headings in SteamVR desktop settings.

## Windows installer

I tested the new installer workflow locally. The automated tests use a simulated SteamVR registration and temporary settings to check the four setup states, preference preservation, selective reset, repair and uninstall rollback.

## Automated coverage

The local build passed mouse routing, hold and drag, keyboard, wheel, desktop blocking, render-state and command tests. The tests exercise 155 button combinations, queue overflow and cancellation, and 10,000 mock rejected headset registrations. Setup tests simulate registration, upgrade, repair, rollback and uninstall.

## Measurement methods

The development benchmarks compared the same v1.0.2 workloads on either side of the memory refactor. Each workload ran in six alternating pairs of fresh processes. The later icon visibility and desktop heading changes were outside this comparison.

### Native registration

A test host rejected every registration without activating a physical headset. After 1,000 warm-up failures, the harness measured the change in process private bytes across 100,000 further failures. Median growth was 11.39 MiB before the fix. All six runs after the fix showed zero additional private bytes. Production rejection frequency is unknown.

### Windows helper

Each trial warmed up for five batches and measured 40 batches. The harness used fixed settings, simulated input delivery and CPU bitmap rendering without GPU submission. CPU figures are median process CPU time per complete workload. Allocations count managed bytes on the calling thread per operation, rounded to the nearest byte.

| Workload | CPU before | CPU after | Bytes before | Bytes after |
| --- | ---: | ---: | ---: | ---: |
| 20,000 status updates | 851.6 ms | 546.9 ms | 1,696 | 240 |
| 240 changing panel draws | 742.2 ms | 703.1 ms | 8,453 | 7,597 |
| 8,000 remapped clicks | 406.3 ms | 414.1 ms | 3,104 | 2,928 |
| 2,000,000 unchanged panel checks | 1,039.1 ms | 101.6 ms | 864 | 0 |

The click workload delivered all 16,000 transitions in order. CPU was lower in three of six click trials. These workloads exercise individual code paths at artificial rates. They do not measure input latency, GPU time or in-game frame rate.

### Launch and active use

The walkthrough includes an iRacing session launch and loading, menu adjustments and switching back to the simulator. The performance samples were recorded separately. The refactored helper sample spanned about 92 seconds, including first DirectX activation. The 71-second portion after activation averaged 98.58 MiB of private memory, 102.84 MiB of resident working set and 0.21% of total system CPU. Private memory and working set overlap and should not be added together.

The earlier live run had different dashboard activity. Neither sample isolates driver cost inside the shared SteamVR server process. No controlled launch-time or idle comparison was performed.

## Scope

Fresh-account installation and removal, repeated physical headset reconnects, shutdown under simultaneous callbacks and other headset and simulator combinations remain unverified.

[Source guide](docs/SOURCE-CHANGES.md) · [Build instructions](BUILD.md) · [Report a problem](https://github.com/hasondev/SteamVR-Mouse-Controls/issues/new/choose)
