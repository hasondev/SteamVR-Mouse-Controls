using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Valve.VR;

partial class VRMouse {
    static string dashboardBackupKey;
    static bool DashboardKeyConflict {
        get { return !String.IsNullOrEmpty(dashboardBackupKey) && dashboardBackupKey==backupKey; }
    }

    // Sample only the configured shortcut. Do not intercept typing or reserve
    // the key system-wide. Require a release after a rebind or driver outage.
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);
    static bool DownNow(int key) { return GetAsyncKeyState(key)<0; }
    static readonly Timer dashboardTimer = new Timer { Interval=15 };
    static int dashboardVK=-1;
    static bool dashboardArmed;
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
    static void PollDashboardKey(object sender,EventArgs args) {
        int vk=dashboardVK;
        if(vk<0)return;
        bool down=vk==0 ? DownNow(91)||DownNow(92) : DownNow(vk);
        if(!down && dashboardArmed)return;
        SampleDashboardKey(Ready(),down,down && vk==162 && DownNow(165));
    }
    static void SyncDashboardKeyboard() {
        EVRSettingsError err=0;
        bool enabled=OpenVR.Settings.GetBool(section,"dashboard_keyboard_enabled",ref err);
        if(err==EVRSettingsError.UnsetSettingHasNoDefault){enabled=true;err=0;}
        string next=null;
        int vk=-1;
        if(err==0 && enabled){
            vk=OpenVR.Settings.GetInt32(section,"dashboard_keyboard_key",ref err);
            if(err==EVRSettingsError.UnsetSettingHasNoDefault){vk=36;err=0;}
            if(err==0)next=KeyLabel(vk);
        }else if(err==0)next="";
        if(next!=dashboardBackupKey){
            dashboardBackupKey=next;
            if(page==2 && !KeyOn)picking=false;
            dirty=true;
        }
        if(String.IsNullOrEmpty(next)||DashboardKeyConflict)vk=-1;
        if(vk!=dashboardVK){
            dashboardArmed=false;
            dashboardVK=vk;
            dashboardTimer.Enabled=vk>=0;
        }
    }
}
