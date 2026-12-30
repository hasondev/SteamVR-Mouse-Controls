using System;
using System.Windows.Forms;
using Valve.VR;
partial class VRMouse {
    // Timer events, input routing and OpenVR callbacks share the helper's UI thread.
    // The hook does no rendering or SteamVR calls. The timer is idle between gestures.
    static readonly Timer quickTimer=new Timer { Interval=12 };
    const long RingMs=1000, ResetMs=2300;
    static int quickOwner;
    static long quickStart,quickLast,checkStart;
    static bool quickSampled,quickOpen,quickInvalid,quickDone,quickReleased,showCheck;
#if MOUSE_TESTS
    static long testClock;
#endif
    static long QuickTime(){
#if MOUSE_TESTS
        return testClock;
#else
        return time.ElapsedMilliseconds;
#endif
    }
    static void StartQuickTimer(){
#if !MOUSE_TESTS
        if(!quickTimer.Enabled)quickTimer.Start();
#endif
    }
    static void StopQuick(){
        quickOwner=0;
        if(!ringShown && !showCheck)quickTimer.Stop();
    }
    static void CancelQuick(){
        if(quickOwner!=0)quickInvalid=true;
        showCheck=false;
        if(ringShown)StartQuickTimer();
        if(quickReleased)StopQuick();
    }
    static void BeginQuick(int button){
        // A new press is the only way to rearm. No time-based lockout.
        quickOwner=button;
        quickStart=quickLast=QuickTime();
        quickSampled=quickOpen=quickInvalid=quickDone=quickReleased=showCheck=false;
        StartQuickTimer();
    }
    static bool QuickValid(){
        return !quickInvalid && Ready() && DashboardAllowed() && dashboardButton==quickOwner;
    }
    static void ReleaseQuick(){
        if(quickDone || !QuickValid()){StopQuick();return;}
        long elapsed=QuickTime()-quickStart;
        if(elapsed<RingMs || (quickSampled && !quickOpen)){
            StopQuick();DashboardToggle.Request();
        }else if(elapsed<ResetMs){
            // 1.000 through 2.299 s is cancel only, including between render ticks.
            CancelQuick();StopQuick();
        }else{
            // Button-up can precede the timer tick at 2.300 s.
            quickReleased=true;
        }
    }
    static void Feedback(long now,bool visible){
        long age=now-checkStart;
        if(!showCheck || !visible || age>=400 || emergency || !Ready()){
            showCheck=false;HideRing();quickTimer.Stop();return;
        }
        double p=Math.Max(0,(age-200)/200.0);
        RenderRing(RingArtwork.Last,(float)(1-p*p*(3-2*p)));
    }
    static bool CanSubmit(){
        if(!QuickValid() || link.ReadInt32(28)!=1 ||
           unchecked((uint)(Environment.TickCount-link.ReadInt32(0)))>100 || !RingVisible())return false;
#if !MOUSE_TESTS
        if(!o.IsDashboardVisible() || !DrainEvents() || quickInvalid)return false;
#endif
        return true;
    }
    static void SampleQuick(bool visible){
        long now=QuickTime();
        if(quickOwner==0 || quickDone){Feedback(now,visible);return;}
        if(!QuickValid() || now-quickLast>150 || (quickSampled && quickOpen!=visible)){
            CancelQuick();HideRing();quickTimer.Stop();return;
        }
        quickLast=now;quickSampled=true;quickOpen=visible;
        long elapsed=now-quickStart;
        if(!visible || elapsed<RingMs){
            HideRing();
            if(visible && elapsed>=800)PrepareRing();
            return;
        }
        if(link.ReadInt32(28)!=1){CancelQuick();HideRing();quickTimer.Stop();return;}
        if(elapsed<ResetMs){
            int index=(int)((elapsed-RingMs)*RingArtwork.Last/(ResetMs-RingMs));
            if(index!=ringFrame || !ringShown)RenderRing(index,1);
            return;
        }
        quickDone=true;
        if(CanSubmit()){
            // One timestamp, consumed atomically by the already tested QuickLab pulse.
            // Never use the desktop menu, delayed native countdown or a second reset.
            int stamp=Environment.TickCount;
            // A zero stamp means idle. Skip that single tick on clock wrap.
            if(stamp!=0)link.Write(32,stamp);
            else { HideRing(); if(quickReleased)StopQuick(); return; }
            showCheck=true;checkStart=now;
        }
        if(quickReleased)StopQuick();
        Feedback(now,visible);
    }
    static void QuickTick(object sender,EventArgs args){
        try{
            if(!DrainEvents())return;
            SampleQuick(o.IsDashboardVisible());
        }catch(Exception ex){
            CancelQuick();quickTimer.Stop();
            try{DisposeRing();}catch{}
            Log("Green countdown canceled: "+ex.Message);
        }
    }
    static void DashboardTransition(float age){
        if(showCheck || (quickOwner!=0 && age*1000<=QuickTime()-quickStart+2))
            CancelQuick();
    }
    static bool DrainEvents(){
        VREvent_t e=new VREvent_t();
        while(sys.PollNextEvent(ref e,size)){
            if(e.eventType==700){CancelQuick();sys.AcknowledgeQuit_Exiting();Application.ExitThread();return false;}
            if(e.eventType==502 || e.eventType==503)DashboardTransition(e.eventAgeSeconds);
        }
        return true;
    }
}
