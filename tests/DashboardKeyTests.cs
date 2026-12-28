using System;
partial class VRMouse {
    internal static void TestDashboardKeys() {
        int count=0;
        DashboardToggle.TestRequest=delegate{ count++; };
        dashboardBackupKey=KeyLabel(36);backupKey=KeyLabel(163);dashboardVK=36;
        CheckTest(dashboardBackupKey=="Home" && backupKey=="Right Ctrl","default labels");
        SampleDashboardKey(true,true,false);
        CheckTest(count==0,"held during activation");
        SampleDashboardKey(true,false,false);
        for(int i=0;i<10;i++)SampleDashboardKey(true,true,false);
        CheckTest(count==1,"Home one toggle per hold");
        SampleDashboardKey(true,false,false);
        SampleDashboardKey(true,true,false);
        CheckTest(count==2,"second press");
        backupKey="Home";
        SampleDashboardKey(true,false,false);SampleDashboardKey(true,true,false);
        CheckTest(DashboardKeyConflict&&count==2,"shared key pauses dashboard");
        backupKey="";SampleDashboardKey(true,false,false);
        SampleDashboardKey(false,true,false);SampleDashboardKey(true,true,false);
        CheckTest(count==2,"stale driver and held reconnect");
        SampleDashboardKey(true,false,false);SampleDashboardKey(true,true,false);
        CheckTest(count==3,"Click keyboard off");
        SampleDashboardKey(true,false,false);SampleDashboardKey(true,true,true);
        SampleDashboardKey(true,true,false);
        CheckTest(count==3,"suppressed chord");
        dashboardVK=-1;
        SampleDashboardKey(true,false,false);SampleDashboardKey(true,true,false);
        CheckTest(count==3,"Dashboard keyboard off");
        dashboardBackupKey=backupKey=null;
        Console.WriteLine("PASS Home, independent backups, rearm, stale driver, conflicts and repeats");
    }
}
