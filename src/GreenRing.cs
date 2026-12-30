using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Valve.VR;

partial class VRMouse {
    // Eight consecutive RGBA frames share an inflater. A jump reads at most
    // seven preceding frames, while normal playback needs just one pixel buffer.
    sealed class RingArtwork : IDisposable {
        public const int Side=296,Last=78;
        const int GroupSize=8, Groups=Last/GroupSize+1;
        public readonly byte[] Pixels=new byte[Side*Side*4];
        readonly long[] offsets=new long[Groups+1];
        readonly Stream stream;
        DeflateStream data;
        int next;
        public RingArtwork(){
            stream=typeof(VRMouse).Assembly.GetManifestResourceStream("RecenterRing");
            if(stream==null)throw new InvalidDataException("Countdown resource missing");
            try{
                using(var reader=new BinaryReader(stream,System.Text.Encoding.UTF8,true)){
                    offsets[0]=Groups*4;
                    for(int i=0;i<Groups;i++)offsets[i+1]=offsets[i]+reader.ReadUInt32();
                }
                if(offsets[Groups]!=stream.Length)throw new InvalidDataException("Countdown frame table");
            }catch{stream.Dispose();throw;}
        }
        public void CloseGroup(){
            if(data!=null){data.Dispose();data=null;}
        }
        public void Decode(int index){
            if(index<0||index>Last)throw new ArgumentOutOfRangeException("index");
            int group=index/GroupSize;
            int start=group*GroupSize;
            if(data==null || next<start || next>index){
                CloseGroup();
                stream.Position=offsets[group];
                data=new DeflateStream(stream,CompressionMode.Decompress,true);
                next=start;
            }
            while(next<=index){
                int offset=0;
                while(offset<Pixels.Length){
                    int count=data.Read(Pixels,offset,Pixels.Length-offset);
                    if(count==0)throw new EndOfStreamException();
                    offset+=count;
                }
                next++;
            }
            if(next%GroupSize==0 || index==Last)CloseGroup();
        }
        public void Dispose(){CloseGroup();stream.Dispose();}
    }
    const string ringKey="org.vrmouse.recenter.green";
    static ulong ringHandle;
    static RingArtwork art;
    static bool ringShown;
#if !MOUSE_TESTS
    static bool ringRaw;
#endif
    static int ringFrame=-1;
#if MOUSE_TESTS
    static bool testVisible=true;
    static float testAlpha;
#endif
    static HmdMatrix34_t RingTransform() {
        return new HmdMatrix34_t {m0=1,m5=1,m10=1,m7=.018f,m11=-.80f};
    }
    static void PrepareRing(){
#if !MOUSE_TESTS
        if(ringHandle!=0)return;
        if(art==null)art=new RingArtwork();
        Check(o.CreateOverlay(ringKey,"VR Mouse Recenter",ref ringHandle));
        try{
            Check(o.SetOverlayFlag(ringHandle,VROverlayFlags.VisibleInDashboard,true));
            Check(o.SetOverlayInputMethod(ringHandle,VROverlayInputMethod.None));
            Check(o.SetOverlaySortOrder(ringHandle,1000));
            Check(o.SetOverlayWidthInMeters(ringHandle,.29f));
            Check(o.SetOverlayTextureColorSpace(ringHandle,EColorSpace.Gamma));
            var t=RingTransform();
            Check(o.SetOverlayTransformTrackedDeviceRelative(ringHandle,OpenVR.k_unTrackedDeviceIndex_Hmd,ref t));
        }catch{DisposeRing();throw;}
#endif
    }
    static unsafe void RenderRing(int index,float opacity){
        if(index<0){HideRing();return;}
#if MOUSE_TESTS
        testAlpha=opacity;
#else
        PrepareRing();
        if(index!=ringFrame){
            art.Decode(index);
            fixed(byte* bytes=art.Pixels){
                if(!fallback&&!ringRaw){
                    try{
                        if(gpu==null){int adapter=0;sys.GetDXGIOutputInfo(ref adapter);gpu=new PanelTexture(adapter);}
                        Texture_t texture=gpu.CopyRing((IntPtr)bytes);
                        Check(o.SetOverlayTexture(ringHandle,ref texture));
                    }catch(Exception ex){
                        ringRaw=true;
                        Log("Countdown raw texture fallback: "+ex.Message);
                    }
                }
                if(fallback||ringRaw)
                    Check(o.SetOverlayRaw(ringHandle,(IntPtr)bytes,RingArtwork.Side,RingArtwork.Side,4));
            }
        }
        if(!ringShown || index==RingArtwork.Last)Check(o.SetOverlayAlpha(ringHandle,opacity));
        if(!ringShown)Check(o.ShowOverlay(ringHandle));
#endif
        ringShown=true;ringFrame=index;
    }
    static bool RingVisible(){
#if MOUSE_TESTS
        return ringShown && testVisible;
#else
        return ringShown && ringHandle!=0 && o.IsOverlayVisible(ringHandle);
#endif
    }
    static void HideRing(){
#if !MOUSE_TESTS
        if(ringShown && ringHandle!=0 && o!=null){
            if((int)o.HideOverlay(ringHandle)!=0){DisposeRing();return;}
        }
#endif
        if(ringShown && art!=null)art.CloseGroup();
        ringShown=false;ringFrame=-1;
    }
    static void DisposeRing(){
        try{
            if(ringHandle!=0 && o!=null){
                o.HideOverlay(ringHandle);
                o.ClearOverlayTexture(ringHandle);
                o.DestroyOverlay(ringHandle);
            }
        }finally{
            ringShown=false;ringFrame=-1;ringHandle=0;
            if(art!=null){art.Dispose();art=null;}
        }
    }
}
