# v1.0.2 source guide

[Full diff from v1.0.1](https://github.com/hasondev/SteamVR-Mouse-Controls/compare/v1.0.1...v1.0.2) · [Tagged source](https://github.com/hasondev/SteamVR-Mouse-Controls/tree/v1.0.2) · [Test coverage](../RELEASE.md)

## From a mouse press to the SteamVR dashboard

[VRMouse.cs](../src/VRMouse.cs#L234-L240) checks the assigned dashboard button before the VR click path. Its capture flag prevents a held button from repeatedly opening and closing the dashboard.

```csharp
if(button==dashboardButton&&DashboardAllowed()){
    if((captured&bit)==0){
        captured|=bit;
        DashboardToggle.Request();
    }
    return true;
}
```

[DashboardKey.cs](../src/DashboardKey.cs#L20-L29) uses a separate readiness check. The helper polls the configured key without intercepting it. If the same key is assigned to both active actions, VR click wins.

```csharp
static void SampleDashboardKey(bool ready, bool down, bool suppressed) {
    if(!ready || emergency || DashboardKeyConflict || dashboardVK<0) {
        dashboardArmed=false;
        return;
    }
    if(!down) { dashboardArmed=true; return; }
    bool fire=dashboardArmed && !suppressed;
    dashboardArmed=false;
    if(fire) DashboardToggle.Request();
}
```

Both inputs call [DashboardToggle.Request](../src/DashboardToggle.cs#L26-L44). A worker runs SteamVR’s local `vrcmd.exe --compositorcmd system_dashboard_toggle` outside the mouse callback. A request arriving while the worker is busy is ignored. This depends on SteamVR’s command support.

## Desktop input

[VRMouse.cs](../src/VRMouse.cs#L86-L90) keeps desktop blocking available when either mouse action is assigned. Keyboard shortcuts alone do not enable it.

```csharp
static bool BlockAvailable { get { return mode!=0||dashboardButton!=0; } }
static bool DesktopReserved(int button){
   return button>0&&(button==mode||button==dashboardButton);
}
```

The helper chooses a free Windows button if an assignment overlaps. It stores at most 64 pending Windows mouse transitions and posts one callback to drain them. If the queue fills, it enters emergency recovery to avoid a stuck click.

[Panel.cs](../src/Panel.cs) renders both shortcuts and the four-column Desktop clicks summary. The [desktop settings](../assets/resources/settings/settingsschema.vrsettings) share the [same defaults](../assets/resources/settings/default.vrsettings). The new dashboard labels are present in six localization files.

## Headset registration and cleanup

Previously, a new headset wrapper replaced a global pointer before the host confirmed registration. [DeviceOwners.h](../src/DeviceOwners.h#L30-L34) now keeps accepted devices alive and releases a rejected candidate’s slot.

```cpp
std::lock_guard<std::mutex> guard(lock);
if(accepted) latest=candidate;
else entries[slot].reset();
return accepted;
```

[ShimDriverManager.cpp](../src/ShimDriverManager.cpp) bounds ownership by OpenVR’s tracked-device limit. [Driver.cpp](../src/Driver.cpp) requests hook removal during cleanup. [HmdShimDriver.cpp](../src/HmdShimDriver.cpp) shares worker shutdown and mapped-memory cleanup between deactivation and destruction.

The panel compares values directly before redrawing. The helper formats its status only when it changes. The [installer](../installer/Setup.cs) disposes fonts and process objects more consistently.

## Dashboard appearance

[IconVisibility.cs](../src/IconVisibility.cs) changes the dashboard tab flag without disabling the overlay. The [desktop schema](../assets/resources/settings/settingsschema.vrsettings) groups mouse, keyboard and dashboard settings. The [defaults](../assets/resources/settings/default.vrsettings) keep the icon visible.

## Windows setup

[Window.cs](../installer/Window.cs) presents the actions available for the detected state. [Setup.cs](../installer/Setup.cs) checks the selected action again before changing files. Repair keeps an existing registration and restores a missing one. Reinstall and Clean install refresh registration. [Preferences.cs](../installer/Preferences.cs) limits resets to known settings and checks for concurrent changes before replacing the preferences file.

## Review the tests

- [Icon visibility and retries](../tests/IconTests.cs)

- [Mouse routing, blocking, rendered controls and queue limits](../tests/MouseTests.cs)
- [Keyboard conflicts and rearming](../tests/DashboardKeyTests.cs)
- [Dashboard command arguments](../tests/CommandTests.cs)
- [Rejected device registration and cleanup](../tests/OwnerTests.cpp)
- [Installer upgrade and rollback simulations](../tests/SetupTests.cs)
