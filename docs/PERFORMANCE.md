# Dashboard memory test

I measured the Windows helper on my Bigscreen Beyond 2 setup. The original helper created new graphics resources after a long hide. Version 1.0.0 keeps one DirectX device and texture until shutdown or renderer failure. It still releases the bitmap and fonts after eight seconds hidden.

| Helper measurement | Original | With reuse |
| --- | ---: | ---: |
| Resident RAM after first long hide | 80.6 MiB | 81.5 MiB |
| Resident RAM after tenth long hide | 147.2 MiB | 82.0 MiB |
| Resident RAM after 45 more seconds hidden | 147.7 MiB | 82.0 MiB |
| Private commit after that wait | 297.8 MiB | 97.7 MiB |
| Handles after that wait | 1,199 | 511 |
| Threads after that wait | 99 | 14 |

Both tests used one SteamVR session. Each long hide lasted about 11 seconds. Short switches were checked separately. Early automation attempts stalled during tab selection, so the final repeat used a fresh temporary tab process for each hide while the helper stayed running. Its log confirmed ten texture reuses. An accelerated test also used one texture across 600 redraws.

These are measurements from one PC. Resident memory and private commit overlap. The test does not measure GPU memory, race FPS or perceived flicker. The helper was warm when the comparison started.

To repeat the check, open the panel, switch away for 11 seconds, record the helper’s memory, handle count and threads, then return. Repeat ten times and check again after another 45 seconds hidden. The optional scripts/measure.ps1 script samples a running helper.
