using System;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Globalization;

partial class VRMouse {
    [DllImport("QuickMock.dll",ExactSpelling=true)]
    static extern int SimStep(IntPtr map,int now,int error);
    static int qToggles,qPulses,gestures;
    static IntPtr mapping;
    static long testDown;
    static readonly int[] msgs={0,523,523,519,513,516};
    static void RouteQuick(int b,bool down){
        CheckTest(Route(msgs[b]+(down?0:1),b<=2?b<<16:0),"button capture "+b);
    }
    static void Press(int b){
        link.Write(0,Environment.TickCount);
        testDown=testClock;
        RouteQuick(b,true);
        gestures++;
    }
    static void At(int t,bool visible=true){
        testClock=testDown+t;SampleQuick(visible);
    }
    static void RunTo(int t,bool visible=true){
        for(int n=20;n<t;n+=20)At(n,visible);
        At(t,visible);
    }
    static void Finish(int b,int taps,int pulses){
        if(quickOwner!=0)RouteQuick(b,false);
        SampleQuick(true);
        CheckTest(quickOwner==0 && captured==0 && qToggles==taps && qPulses==pulses,"gesture end "+gestures);
        CheckTest(link.ReadInt32(12)==0 && link.ReadInt32(20)==0 && link.ReadInt32(32)==0,"unexpected output "+gestures);
        if(pulses==0)CheckTest(!ringShown,"stale ring "+gestures);
        qToggles=qPulses=0;
    }
    static void Consume(){
        int tick=link.ReadInt32(32);
        CheckTest(tick!=0 && SimStep(mapping,tick+5,0)==1,"native press");
        CheckTest(SimStep(mapping,tick+69,0)==0 && SimStep(mapping,tick+70,0)==-1,"native release");
        CheckTest(SimStep(mapping,tick+120,0)==0,"no native repeat");
        qPulses++;
    }
    public static void TestQuick(){
        var transform=RingTransform();
        CheckTest(transform.m0==1 && transform.m5==1 && transform.m10==1 && transform.m11<0,"head-relative plane");
        using(var frames=new RingArtwork()){
            var watch=Stopwatch.StartNew();
            using(var raw=File.Create("build/decoded.rgba")){
                for(int i=0;i<=78;i++){
                    frames.Decode(i);raw.Write(frames.Pixels,0,frames.Pixels.Length);
                    CheckTest(frames.Pixels[3]==0 && frames.Pixels[(148*296+148)*4+3]>200,"artwork alpha");
                }
            }
            using(var raw=File.OpenRead("build/decoded.rgba")){
                var expected=new byte[frames.Pixels.Length];
                foreach(int i in new[]{0,7,8,8,9,15,76,78,2,1,17,22,23,24,48,42,0,0,78}){
                    frames.Decode(i);raw.Position=i*expected.Length;
                    CheckTest(raw.Read(expected,0,expected.Length)==expected.Length && System.Linq.Enumerable.SequenceEqual(frames.Pixels,expected),"seek "+i);
                }
            }
            Console.WriteLine("PASS frame seeking, cancellation and restart across compressed groups");
            Console.WriteLine("PASS 79 RGBA frames decoded and exported for comparison in "+watch.ElapsedMilliseconds+" ms");
        }
        using(var file=MemoryMappedFile.CreateNew(null,36))
        using(link=file.CreateViewAccessor()){
            mapping=link.SafeMemoryMappedViewHandle.DangerousGetHandle();
            vr=Process.GetCurrentProcess();link.Write(4,vr.Id);link.Write(8,0x564D0004);
            link.Write(24,1);link.Write(28,1);
            DashboardToggle.TestRequest=delegate{qToggles++;};
            mode=0;canEscape=true;exclusive=false;emergency=false;captured=0;
            for(int b=1;b<=5;b++){
                dashboardButton=b;
                Press(b);RunTo(999);CheckTest(!ringShown && qToggles==0,"pre-ring");Finish(b,1,0);
                Press(b);RunTo(1000);CheckTest(ringShown && ringFrame==0,"ring start");Finish(b,0,0);
                Press(b);RunTo(1650);CheckTest(ringFrame==39,"half full");Finish(b,0,0);
                Press(b);RunTo(2299);CheckTest(ringFrame==77 && link.ReadInt32(32)==0,"early");Finish(b,0,0);
                Press(b);RunTo(2300);Consume();
                CheckTest(ringFrame==78 && testAlpha==1,"checkmark");
                At(2600);CheckTest(Math.Abs(testAlpha-.5)<.001,"fade");
                At(2700);CheckTest(!ringShown,"dismiss checkmark");
                RouteQuick(b,true);At(9900);Finish(b,0,1);
                Press(b);RunTo(2290);testClock=testDown+2300;RouteQuick(b,false);At(2305);Consume();Finish(b,0,1);
                // Press again immediately while the previous confirmation is visible.
                Press(b);At(10);CheckTest(!ringShown,"fresh press");RunTo(2301);Consume();Finish(b,0,1);
                Press(b);RunTo(2700,false);CheckTest(!ringShown,"closed");Finish(b,1,0);
                Press(b);RunTo(1650);At(1660,false);At(2300,true);Finish(b,0,0);
                Press(b);At(20,false);At(40,true);At(2300,true);Finish(b,0,0);
                Press(b);RunTo(2250);DashboardTransition(.01f);At(2300);Finish(b,0,0);
                Press(b);RunTo(2250);emergency=true;At(2300);emergency=false;Finish(b,0,0);
                Press(b);RunTo(2250);link.Write(0,Environment.TickCount-5000);At(2300);Finish(b,0,0);
                Press(b);RunTo(2250);link.Write(28,0);At(2300);link.Write(28,1);Finish(b,0,0);
                Press(b);RunTo(2250);dashboardButton=0;At(2300);dashboardButton=b;Finish(b,0,0);
                Press(b);At(2400);Finish(b,0,0);
                Press(b);RunTo(2250);link.Write(0,Environment.TickCount-200);At(2300);Finish(b,0,0);
                Press(b);RunTo(2280);testVisible=false;At(2300);testVisible=true;Finish(b,0,0);
                Press(b);RunTo(1010);DashboardTransition(2.0f);At(1020);CheckTest(ringShown,"old dashboard event");Finish(b,0,0);
                Press(b);RunTo(990);testClock=testDown+1001;Finish(b,0,0);
            }
            Console.WriteLine("PASS "+gestures+" gestures on all five assignments, exact boundaries, visibility, rearm, button repeats and cancellation");
            dashboardButton=2;
            for(int i=0;i<100;i++){
                Press(2);RunTo(2300);Consume();Finish(2,0,1);
                Press(2);RunTo(1200+i*10);Finish(2,0,0);
            }
            Console.WriteLine("PASS 100 repeated reset/cancel pairs without restarting");
            testClock+=1000;
            using(var csv=new StreamWriter("build/trace.csv")){
                csv.WriteLine("frame,ring,alpha,resetCount");
                int count=0;
                for(int i=0;i<816;i++){
                    testClock=1000000+(i*1000+59)/60;
                    if(i==36||i==240||i==567)Press(2);
                    if(i==135||i==465||i==732)RouteQuick(2,false);
                    SampleQuick(true);
                    if(link.ReadInt32(32)!=0){Consume();count++;}
                    CheckTest(count==((i>=378?1:0)+(i>=705?1:0)),"trace timing "+i);
                    csv.WriteLine(String.Format(CultureInfo.InvariantCulture,"{0},{1},{2:F6},{3}",i,ringFrame,ringShown?testAlpha:0,count));
                }
                CheckTest(count==2 && qToggles==0 && !ringShown,"Visionboard replay");
            }
            Console.WriteLine("PASS Visionboard replay, cancel at 1.65 seconds and two resets at 2.30 seconds");
            link.Write(32,100);
            CheckTest(SimStep(mapping,161,0)==0,"expired request");
            link.Write(32,-20);
            CheckTest(SimStep(mapping,10,0)==1 && SimStep(mapping,75,0)==-1,"clock rollover");
            link.Write(32,200);
            CheckTest(SimStep(mapping,201,0)==1,"new pulse");
            link.Write(32,215);CheckTest(SimStep(mapping,216,0)==0 && link.ReadInt32(32)==0,"drop while busy");
            for(int i=0;i<3;i++)CheckTest(SimStep(mapping,270+i*5,1)==-1,"neutral retries");
            CheckTest(SimStep(mapping,300,1)==0,"bounded retries");
            Console.WriteLine("PASS native mock, stale requests, clock wrap, duplicate suppression, failure recovery");
        }
    }
}
