using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using Valve.VR;
partial class VRMouse {
 sealed class PanelTexture:IDisposable {
   IntPtr device,context,texture,ringTexture;
   [StructLayout(LayoutKind.Sequential)]
   struct Desc {public uint width,height,levels,array,format,count,quality,usage,bind,cpu,misc;}
   [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(ref Guid iid,out IntPtr factory);
   [DllImport("d3d11.dll")] static extern int D3D11CreateDevice(IntPtr adapter,int type,IntPtr software,uint flags,IntPtr levels,uint count,uint sdk,out IntPtr device,out uint level,out IntPtr context);
   [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate int EnumAdapter(IntPtr factory,uint index,out IntPtr adapter);
   [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate int CreateTexture(IntPtr dev,ref Desc desc,IntPtr data,out IntPtr tex);
   [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate void Upload(IntPtr ctx,IntPtr tex,uint index,IntPtr box,IntPtr data,uint stride,uint depth);
   [UnmanagedFunctionPointer(CallingConvention.StdCall)]delegate void Flush(IntPtr ctx);
   static T Method<T>(IntPtr obj,int slot) where T:class {
      return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj),slot*IntPtr.Size),typeof(T));
   }
   Upload upload;
   Flush flush;
   public PanelTexture(int adapterIndex){
      IntPtr factory=IntPtr.Zero,adapter=IntPtr.Zero;
      try{
         Guid id=new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
         Marshal.ThrowExceptionForHR(CreateDXGIFactory1(ref id,out factory));
         Marshal.ThrowExceptionForHR(Method<EnumAdapter>(factory,7)(factory,(uint)Math.Max(0,adapterIndex),out adapter));
         uint level;
         Marshal.ThrowExceptionForHR(D3D11CreateDevice(adapter,0,IntPtr.Zero,32,IntPtr.Zero,0,7,out device,out level,out context));
         Desc desc=new Desc{width=1200,height=780,levels=1,array=1,format=87,count=1,bind=8};
         Marshal.ThrowExceptionForHR(Method<CreateTexture>(device,5)(device,ref desc,IntPtr.Zero,out texture));
         upload=Method<Upload>(context,48);flush=Method<Flush>(context,111);
      }catch{Dispose();throw;}
      finally{if(adapter!=IntPtr.Zero)Marshal.Release(adapter);if(factory!=IntPtr.Zero)Marshal.Release(factory);}
   }
   public Texture_t Copy(Bitmap b){
      if(b.Width!=1200||b.Height!=780)throw new ArgumentException("Panel dimensions");
      var d=b.LockBits(new Rectangle(0,0,1200,780),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
      try{if(d.Stride<4800)throw new ArgumentException("Panel stride");upload(context,texture,0,IntPtr.Zero,d.Scan0,(uint)d.Stride,0);}
      finally{b.UnlockBits(d);}
      flush(context);
      return new Texture_t{handle=texture,eType=ETextureType.DirectX,eColorSpace=EColorSpace.Gamma};
   }
   public Texture_t CopyRing(IntPtr rgba){
      if(ringTexture==IntPtr.Zero){
        Desc desc=new Desc{width=RingArtwork.Side,height=RingArtwork.Side,levels=1,array=1,format=28,count=1,bind=8};
        Marshal.ThrowExceptionForHR(Method<CreateTexture>(device,5)(device,ref desc,IntPtr.Zero,out ringTexture));
      }
      upload(context,ringTexture,0,IntPtr.Zero,rgba,RingArtwork.Side*4,0);
      flush(context);
      return new Texture_t{handle=ringTexture,eType=ETextureType.DirectX,eColorSpace=EColorSpace.Gamma};
   }
   public void Dispose(){Release(ref ringTexture);Release(ref texture);Release(ref context);Release(ref device);}
   static void Release(ref IntPtr p){if(p!=IntPtr.Zero){Marshal.Release(p);p=IntPtr.Zero;}}
 }
 static PanelTexture gpu;
 static bool fallback;
 static void Present(Bitmap b){
   if(!fallback&&panelOpen){
      try{
         bool first=gpu==null;
         if(first){int index=0;sys.GetDXGIOutputInfo(ref index);gpu=new PanelTexture(index);}
         Texture_t t=gpu.Copy(b);
         Check(o.SetOverlayTexture(panel,ref t));
         if(first)Log("Dashboard DirectX texture active");
         return;
      }catch(Exception e){Log("Texture fallback: "+e.Message);fallback=true;DropTexture();}
   }
   Push(b,panel);
 }
 static void DropTexture(){if(gpu!=null){gpu.Dispose();gpu=null;}}
}
