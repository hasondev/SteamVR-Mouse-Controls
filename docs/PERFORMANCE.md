# Performance

These measurements describe the development rig. The packaged driver has not been benchmarked in a race.

| Sample | Result |
| --- | --- |
| Black dashboard build, before first open, 30.38 seconds | 65.18 MiB mean resident, 30.81 MiB private committed, 65.25 MiB peak resident |
| Same sample, 16 logical processors | 15.625 ms process CPU time, about 0.003% of total CPU capacity |
| Prior DirectX build, opening and switching panels | 123.6 MiB peak resident in the recorded sample |
| Isolated 600 redraws including DirectX upload | 1.95 ms per draw with font reuse, 2.00 ms before |

Working set and private committed bytes overlap and should not be added. The idle sample excludes the native driver inside vrserver, SteamVR, graphics memory and the game. CPU granularity is coarse at this level. The timing difference may be noise. Redraw time excludes compositor presentation.

The helper reuses the dashboard image and fonts, skips identical frames and requests release of the DirectX texture after eight seconds hidden. Graphics runtime allocations can remain. Check repeated open and close cycles before drawing conclusions about long-term memory use.

## Repeat the test

Run scripts/measure.ps1 with the panel hidden, then with it open, then after hiding it for ten seconds. Save separate outputs. Compare the same replay and OBS settings with the driver disabled and enabled. Track missed frames and compositor timing, including a 30-cycle dashboard open and close test.
