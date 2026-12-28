using System;
using Valve.VR;

partial class VRMouse {
    public static void TestIcon() {
        const EVRSettingsError ok = EVRSettingsError.None;
        const EVRSettingsError missing = EVRSettingsError.UnsetSettingHasNoDefault;
        ulong expectedPanel = 101;
        int writes = 0;
        bool lastHide = false;
        EVROverlayError result = EVROverlayError.None;
        Func<ulong,VROverlayFlags,bool,EVROverlayError> apply = delegate(ulong handle, VROverlayFlags flag, bool hide) {
            CheckTest(handle == expectedPanel, "icon targets current panel only");
            CheckTest(flag == VROverlayFlags.NoDashboardTab, "icon changes only NoDashboardTab");
            writes++;
            lastHide = hide;
            return result;
        };

        var icon = new IconVisibility();
        icon.Sync(101, false, ok, 0, apply);
        icon.Sync(101, true, missing, 100, apply);
        icon.Sync(101, true, EVRSettingsError.ReadFailed, 200, apply);
        CheckTest(writes == 0, "visible default ignores missing or unreadable values");

        icon.Sync(101, true, ok, 300, apply);
        CheckTest(writes == 1 && lastHide, "hide panel tab");
        icon.Sync(101, false, EVRSettingsError.IPCFailed, 400, apply);
        icon.Sync(101, true, ok, 6000, apply);
        CheckTest(writes == 1, "read failure preserves hidden state without repeated writes");

        expectedPanel = 202;
        icon.Sync(202, true, ok, 6100, apply);
        CheckTest(writes == 2 && lastHide, "reapply hidden setting on replacement panel");
        icon.Sync(202, false, ok, 6200, apply);
        CheckTest(writes == 3 && !lastHide, "restore panel tab");
        icon.Sync(202, false, ok, 6300, apply);
        CheckTest(writes == 3, "visible state stays idle");
        icon.Sync(202, true, ok, 6400, apply);
        CheckTest(writes == 4 && lastHide, "hide again");
        icon.Sync(202, true, missing, 6500, apply);
        CheckTest(writes == 5 && !lastHide, "removed setting restores visible default");

        icon = new IconVisibility();
        writes = 0;
        result = EVROverlayError.PermissionDenied;
        icon.Sync(202, true, ok, 250, apply);
        CheckTest(writes == 1 && lastHide, "initial hide attempted");
        result = EVROverlayError.None;
        icon.Sync(202, true, ok, 5249, apply);
        CheckTest(writes == 1, "failed hide waits full retry interval");
        icon.Sync(202, true, ok, 5250, apply);
        CheckTest(writes == 2 && lastHide, "retry at exactly 5000 ms after failure");
        icon.Sync(202, true, ok, 10250, apply);
        CheckTest(writes == 2, "successful retry ends polling writes");
        Console.WriteLine("PASS dashboard icon defaults, transitions, read errors, replacement and retry");
    }
}
