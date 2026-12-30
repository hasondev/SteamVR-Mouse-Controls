using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
class StressEntry {
    static int Main(string[] args) {
        try { VRMouse.Stress(args.Length>0 && args[0]=="raw"); return 0; }
        catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
partial class VRMouse {
    [DllImport("user32.dll")] static extern uint GetGuiResources(IntPtr h, uint type);
    static void Sample(Process p,int cycles) {
        long preGC=GC.GetTotalMemory(false);
        GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
        p.Refresh();
        Console.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13}",
            cycles,o.dx+o.raw,preGC,GC.GetTotalMemory(false),p.PrivateMemorySize64,p.WorkingSet64,
            p.HandleCount,GetGuiResources(p.Handle,0),GetGuiResources(p.Handle,1),GC.CollectionCount(0),
            AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize,p.TotalProcessorTime.TotalMilliseconds,
            o.shows,o.hides);
    }
    internal static void Stress(bool raw) {
        AppDomain.MonitoringIsEnabled=true;
        using(var p=Process.GetCurrentProcess()){
            p.PriorityClass=ProcessPriorityClass.BelowNormal;
            fallback=raw;
            Console.WriteLine("Cycles,Frames,ManagedBeforeGC,Managed,Private,WorkingSet,Handles,GDI,User,Gen0,Allocated,CpuMs,Shows,Hides");
            try {
                PrepareRing();
                var buffer=art.Pixels;
                for(int n=1;n<=440;n++){
                    int last=(n%2==1)?78:38;
                    for(int j=0;j<=last;j++)RenderRing(j,1);
                    if(last==78)for(int i=1;i<=20;i++)RenderRing(78,1-i/20f);
                    Verify(RingVisible() && Object.ReferenceEquals(buffer,art.Pixels),"pixel buffer reuse");
                    HideRing();
                    Verify(!RingVisible() && o.shows==n && o.hides==n,"hide and rearm");
                    if(n%40==0)Sample(p,n);
                }
                Verify((raw?o.raw:o.dx)==440/2*(79+39),"unexpected transport or upload count");
                System.Threading.Thread.Sleep(8000);
                Sample(p,-1); // Idle with the shared dashboard device still alive.
            } finally { DisposeRing();DropTexture(); }
            System.Threading.Thread.Sleep(1000);
            Sample(p,-2); // Shutdown before recreation tests.
            Verify(ringHandle==0 && art==null && gpu==null && o.destroyed,"overlay cleanup");
            for (int n=0;n<12;n++){
                o.dx=0;o.destroyed=false;RenderRing(n,1);DisposeRing();DropTexture();
                Verify(ringHandle==0 && art==null && gpu==null && o.destroyed,"recreated overlay cleanup");
            }
        }
    }
}
