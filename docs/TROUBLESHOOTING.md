# Troubleshooting

| Symptom | What to try |
| --- | --- |
| No dashboard panel | In SteamVR desktop settings, open **VR Mouse Controls → Dashboard Appearance** and set **Hide icon from VR dashboard** to **No**. Confirm the headset is active and check SteamVR Settings → Startup / Shutdown → Manage Add-ons. Restart SteamVR after enabling the driver. Check that exactly one VRMouse.exe is running. |
| Dashboard does not toggle | Check Dashboard in VR Mouse Controls. Choose a button different from VR click, release it and try again after the first command finishes. Check the local helper log for a missing or failed SteamVR command. |
| Recenter ring missing | Open the dashboard first and hold the assigned mouse button for one second. Home only toggles the dashboard. Check the headset directly. If the ring does not appear, verify the helper, driver and bindings came from the same package. |
| Recenter worked once | Release fully before holding again. The ring must remain visible until 2.3 seconds. Closing the dashboard or losing the connection cancels the hold. |
| Home triggers a game action | Choose another dashboard backup key or turn that backup off. VR clicks take priority if both backups share a key. |
| Side buttons do nothing | Disable mapping before testing in the browser. Check the actual Back and Forward inputs. A vendor utility may send an injected click or keyboard shortcut. Prefer a hardware profile. |
| No side buttons | Choose Middle, Left or Right, keeping a usable backup. A two-button mouse needs a wheel equivalent for distance. Hold the backup key to drag. If a remapped button releases immediately, check whether its software sends only a tap. |
| Wrong desktop button | In Desktop clicks, check which button is reserved. If it matches either mouse assignment, the helper picks a free button. Elevated apps may reject remapped clicks. |
| Lost Windows clicks | Press Ctrl + Alt + M. If needed, exit SteamVR using the keyboard. The shortcut normally sets mouse mapping Off. If another app owns the shortcut, primary and middle capture and full blocking remain unavailable. |
| Drag works but distance does not | Use the actual VR mouse button on a movable window handle, keep it pressed and turn the vertical wheel. Confirm that the window supports changing distance. |
| Flashing or blank panel | Restart SteamVR and check the local log for DirectX fallback. Include your GPU and SteamVR channel in the report. |
| Registration conflict | Keep the existing installation intact. Use a clean test machine or the original uninstaller. Never remove unrelated driver folders. |

The helper log is in %LOCALAPPDATA%\Programs\VRMouse\bin\win64\VRMouse.log. Share only the relevant lines after checking for private data.
