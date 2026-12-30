// Compile with the real renderer and DXGI implementation, substituting just the
// VR endpoints. No VR_Init, overlay registration, device input or installed files.
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Valve.VR;

partial class VRMouse {
    static bool panelOpen=false;
    static readonly FakeOverlay o=new FakeOverlay();
    static readonly FakeSystem sys=new FakeSystem();
    static void Log(string message){Console.WriteLine(message);}
    static void Push(Bitmap b,ulong handle){throw new Exception("unexpected panel upload");}
    static void Verify(bool condition,string label){if(!condition)throw new Exception(label);}
    static void Check(EVROverlayError e){Verify((int)e==0,"API call");}
    static ulong panel=123;
    class FakeSystem { public void GetDXGIOutputInfo(ref int index){index=0;} }
    class FakeOverlay {
        internal bool visible,head,noninteractive,dashboard,depth,destroyed;
        internal int dx,raw,shows,hides;
        internal IntPtr texture;
        internal float alpha;
        public EVROverlayError CreateOverlay(string key,string name,ref ulong handle){
            Verify(key==ringKey&&handle==0,"overlay key");handle=456;return 0;
        }
        public EVROverlayError SetOverlayFlag(ulong h,VROverlayFlags f,bool state){dashboard=f==VROverlayFlags.VisibleInDashboard&&state;return 0;}
        public EVROverlayError SetOverlayInputMethod(ulong h,VROverlayInputMethod method){noninteractive=method==VROverlayInputMethod.None;return 0;}
        public EVROverlayError SetOverlaySortOrder(ulong h,uint order){Verify(order>0,"order");return 0;}
        public EVROverlayError SetOverlayWidthInMeters(ulong h,float width){depth=width==.29f;return 0;}
        public EVROverlayError SetOverlayTextureColorSpace(ulong h,EColorSpace color){Verify(color==EColorSpace.Gamma,"color");return 0;}
        public EVROverlayError SetOverlayTransformTrackedDeviceRelative(ulong h,uint device,ref HmdMatrix34_t t){
            head=device==0 && t.m0==1 && t.m5==1 && t.m10==1 && t.m11==-.8f;return 0;
        }
        public EVROverlayError SetOverlayRaw(ulong h,IntPtr ptr,uint w,uint height,uint bytes){
            Verify(h==456 && w==296 && height==296 && bytes==4,"raw size");
            // Sample the live RGBA buffer without allocating a frame per test upload.
            int p=(47*296+148)*4;
            Verify(Marshal.ReadByte(ptr,3)==0 && Marshal.ReadByte(ptr,p+1)>230 && Marshal.ReadByte(ptr,p)<110 && Marshal.ReadByte(ptr,p+2)>120,"green RGBA");
            raw++;return 0;
        }
        public EVROverlayError SetOverlayTexture(ulong h,ref Texture_t t){
            Verify(h==456 && t.eType==ETextureType.DirectX && t.handle!=IntPtr.Zero,"DX texture");
            if(dx>0)Verify(texture==t.handle,"reused texture");
            texture=t.handle;dx++;return 0;
        }
        public EVROverlayError SetOverlayAlpha(ulong h,float a){alpha=a;return 0;}
        public EVROverlayError ShowOverlay(ulong h){
            Verify(!visible && dashboard && head && noninteractive && depth,"dashboard overlay");
            visible=true;shows++;return 0;
        }
        public bool IsOverlayVisible(ulong h){return visible;}
        public EVROverlayError HideOverlay(ulong h){if(visible)hides++;visible=false;return 0;}
        public EVROverlayError ClearOverlayTexture(ulong h){return 0;}
        public EVROverlayError DestroyOverlay(ulong h){destroyed=true;return 0;}
    }
    static int Main(){
        try{
            PrepareRing();Verify(!RingVisible(),"no premature ring");
            for(int i=0;i<=78;i++)RenderRing(i,1);
            Verify(RingVisible()&&o.shows==1,"shown");
            RenderRing(78,.5f);Verify(o.alpha==.5f,"opacity");
            int first=o.dx+o.raw;
            Verify(first==79,"complete animation");
            if(o.dx==79) {
                using(var b=new Bitmap(1200,780))Verify(gpu.Copy(b).handle!=o.texture,"distinct settings texture");
                Console.WriteLine("PASS D3D11 upload on adapter 0, 79 frames, separate dashboard and countdown textures");
            }else Console.WriteLine("SKIP hardware texture test, using raw path");
            HideRing();Verify(!RingVisible(),"early release hides");
            fallback=true;
            for(int i=0;i<=78;i++)RenderRing(i,1);
            Verify(o.raw>=79 && o.shows==2 && o.alpha==1,"rearmed raw");
            DisposeRing();
            Verify(o.hides==2&&o.destroyed&&ringHandle==0&&art==null,"cleanup");
            Console.WriteLine("PASS RGBA fallback, dashboard flag, transform, visibility, fade, rearm and cleanup via fake VR endpoint");
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
        finally{DropTexture();}
    }
}
