using System;
using Valve.VR;

partial class VRMouse {
    // Only the main dashboard overlay owns the tab. Keep its thumbnail,
    // renderer and input paths alive so the user can restore it from desktop.
    sealed class IconVisibility {
        ulong handle;
        bool hidden;
        long retryAt;
        EVROverlayError lastFailure;

        internal void Sync(ulong panelHandle, bool hide, EVRSettingsError readError,
                           long nowMs, Func<ulong,VROverlayFlags,bool,EVROverlayError> apply) {
            if (panelHandle==0) return;
            if (handle!=panelHandle) {
                handle=panelHandle;
                hidden=false;
                retryAt=0;
                lastFailure=0;
            }
            if (readError==EVRSettingsError.UnsetSettingHasNoDefault) hide=false;
            else if (readError!=EVRSettingsError.None) return;

            if (hide==hidden) {
                retryAt=0;
                lastFailure=0;
                return;
            }
            if (nowMs<retryAt) return;
            var error=apply(handle,VROverlayFlags.NoDashboardTab,hide);
            if (error!=EVROverlayError.None) {
                retryAt=nowMs+5000;
                if (lastFailure!=error) Log("Dashboard icon change failed: "+error);
                lastFailure=error;
                return;
            }
            hidden=hide;
            retryAt=0;
            lastFailure=0;
            Log("Dashboard tab hidden="+hide);
        }
    }

    static readonly IconVisibility dashboardIcon=new IconVisibility();
    static readonly Func<ulong,VROverlayFlags,bool,EVROverlayError> setTabFlag=
        delegate(ulong handle,VROverlayFlags flag,bool value) {
            return o.SetOverlayFlag(handle,flag,value);
        };

    static void SyncDashboardIcon() {
        EVRSettingsError error=0;
        bool hide=OpenVR.Settings.GetBool(section,"hide_dashboard_icon",ref error);
        dashboardIcon.Sync(panel,hide,error,time.ElapsedMilliseconds,setTabFlag);
    }
}
