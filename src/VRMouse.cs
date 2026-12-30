using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO.MemoryMappedFiles;using Valve.VR;using System.Drawing;using System.Drawing.Drawing2D;using System.Drawing.Imaging;partial class VRMouse {
 static string VR { get { return Path.Combine(OpenVR.RuntimePath(),@"bin\win64\vrserver.exe"); } }
 static string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"VRMouse.");
 static Process vr;
 static int CurrentSession(){using(var self=Process.GetCurrentProcess())return self.SessionId;}
 static int session=CurrentSession();
 static Stopwatch time=Stopwatch.StartNew();
 static IntPtr hook;
 static bool held,paired;
 static int lastError;
 static long previousStatus=-1;
 delegate IntPtr Callback(int code,IntPtr msg,IntPtr data);
 static Callback cb=OnMouse;
 [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SetWindowsHookEx(int id,Callback f,IntPtr mod,uint thread);
 [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
 [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h,int c,IntPtr m,IntPtr d);
 [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string s);
 static bool Live(Process p){try{return p!=null&&!p.HasExited;}catch{return false;}}
 static void Find(ref Process current,string file){
 if(Live(current))return;
 if(current!=null)current.Dispose();
 current=null;
 foreach(Process p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(file))){
 try{if(current==null&&p.SessionId==session&&String.Equals(p.MainModule.FileName,file,StringComparison.OrdinalIgnoreCase)){current=p;continue;}}catch{}
 p.Dispose();
 }}
 // The helper is the sole writer of mouse state. The driver polls it every 5 ms.

 static MemoryMappedViewAccessor link;
 static int sequence, pending=-1, armed=-1;
 static long pressedAt; static bool panelOpen; static int localPress=-1;
 static bool Ready(){
 return link!=null&&Live(vr)&&link.ReadInt32(8)==0x564D0004&&link.ReadInt32(4)==vr.Id&&unchecked((uint)(Environment.TickCount-link.ReadInt32(0)))<2200u;
 }
 static void Connect(){
 if(link!=null)return;
 try{
 using(var f=MemoryMappedFile.OpenExisting("VRMouse.QuickLab.v4",MemoryMappedFileRights.ReadWrite)){
 var a=f.CreateViewAccessor(0,36,MemoryMappedFileAccess.ReadWrite);
 try{
 if(a.ReadInt32(8)!=0x564D0004||a.ReadInt32(4)!=vr.Id)return;
 sequence=a.ReadInt32(12)&~1;
 a.Write(32,0);a.Write(12,sequence);link=a;a=null;Log("VR Mouse 1.0.3 v4 connected to SteamVR PID "+vr.Id);
 }finally{if(a!=null)a.Dispose();}
 }}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static bool Key(bool down){
 if(link==null)return false;
 if(down){sequence=unchecked(sequence+2);pressedAt=time.ElapsedMilliseconds;}
 link.Write(16,Environment.TickCount);
 link.Write(12,sequence|(down?1:0));
 held=down;
 return true;
 }
 static long nextPanelAction; static void ApplyPending(){
 if(pending<0||paired||held||captured!=0||emergency)return;
 int choice=pending;pending=-1;if(time.ElapsedMilliseconds<nextPanelAction)return;if(choice>=10){if(choice>=40)nextPanelAction=time.ElapsedMilliseconds+220;SelectPanel(choice);return;}if(page!=0)return;if(choice==mode&&!saveError)return;
 EVRSettingsError err=0;OpenVR.Settings.SetInt32(section,setting,choice,ref err);
 saveError=err!=0;
 if(!saveError){mode=choice;ResolveDesktop();}
 Log("Panel selection "+choice+" result="+err);
 dirty=true;nextUpdate=0;
 }
 static bool RouteWheel(int delta){
 if(delta==0||!held||!paired||mode==0||!Ready()||link.ReadInt32(24)!=1)return false;
 link.Write(16,Environment.TickCount);
 link.Write(20,unchecked(link.ReadInt32(20)+delta));
 return true;
 }
 // The default selection captures XBUTTON1 and XBUTTON2 only.
 static int captured;
 const string desktopSetting="desktop_left_button";
 static int desktopButton=4;
 const string dashboardSetting="dashboard_button";
 // Stay unbound until the first settings read.
 static int dashboardButton;
 static int DashboardSelection(int value,EVRSettingsError error){
    if(error==EVRSettingsError.UnsetSettingHasNoDefault)return 2;
    return error==0&&value>=0&&value<=5?value:0;
 }
 static bool BlockAvailable { get { return mode!=0||dashboardButton!=0; } }
 static bool DesktopReserved(int button){
    return button>0&&(button==mode||button==dashboardButton);
 }
 static bool Blocking { get { return exclusive&&BlockAvailable&&canEscape&&!emergency; } }
 static bool DashboardConflict(){
    return dashboardButton!=0 && (dashboardButton==mode ||
        (exclusive && dashboardButton==desktopButton));
 }
 static bool DashboardAllowed(){
    return !emergency && !DashboardConflict() && Allowed(dashboardButton,exclusive,canEscape);
 }
 static void SetDashboardButton(int value){
    if(emergency||value<0||value>5)return;
    EVRSettingsError err=0;
    OpenVR.Settings.SetInt32(section,dashboardSetting,value,ref err);
    saveError=err!=0;
    if(!saveError){
       dashboardButton=value;ResolveDesktop();
       DashboardToggle.Cancel();
    }
    dirty=true;nextUpdate=0;
 }
 static bool leftSent;
 static long sentAt;
 [StructLayout(LayoutKind.Explicit,Size=40)]
 struct MouseInput {
    [FieldOffset(0)] public uint type;
    [FieldOffset(20)] public uint flags;
 }
 [DllImport("user32.dll",SetLastError=true)]
 static extern uint SendInput(uint count,ref MouseInput input,int size);
 static bool WindowsLeft(bool down){
    MouseInput input=new MouseInput{type=0,flags=down?2u:4u};
    return SendInput(1,ref input,40)==1;
 }
 static Control dispatcher;

 static bool deliveredLeft;
 static Func<bool,bool> emitLeft=WindowsLeft;
 // Hook and dispatcher run on the same UI thread. Keep one posted drain
 // and bounded storage even when the message loop falls behind.
 const int MaxEdges=64;
 static readonly bool[] edgesPending=new bool[MaxEdges];
 static int firstEdge,edgeCount;
 static bool posted;
 static readonly Action drain=DrainEdges;
 static void DrainEdges(){
    try{
       while(edgeCount>0){
          bool down=edgesPending[firstEdge];
          firstEdge=(firstEdge+1)%MaxEdges;
          edgeCount--;
          if(emergency||(down&&(!Blocking||!Ready()))){ReleaseDesktop();return;}
          if(!down&&!deliveredLeft)continue;
          if(!emitLeft(down)){Log("Windows click failed; restoring desktop");ReleaseDesktop();return;}
          deliveredLeft=down;
       }
    }finally{posted=false;}
 }
 static bool QueueLeft(bool down){
    if(dispatcher==null||dispatcher.IsDisposed)return false;
    // Let the existing emergency path release any delivered down event.
    if(edgeCount==MaxEdges){emergency=true;return false;}
    edgesPending[(firstEdge+edgeCount)%MaxEdges]=down;
    edgeCount++;
    if(posted)return true;
    try{posted=true;dispatcher.BeginInvoke(drain);return true;}
    catch(InvalidOperationException){posted=false;edgeCount=0;emergency=true;return false;}
 }
 static void CancelLeft(){
    edgeCount=0;
    leftSent=false;
    if(deliveredLeft){if(!emitLeft(false))Log("Windows left release failed");else deliveredLeft=false;}
 }
 static Func<bool,bool> sendLeft=QueueLeft;
 static void EndLeft(){
    if(leftSent&&sendLeft(false))leftSent=false;
 }
 static int DistinctButton(int vrButton,int candidate){
    if(candidate>=1&&candidate<=5&&candidate!=vrButton&&candidate!=dashboardButton)return candidate;
    if(vrButton!=4&&dashboardButton!=4)return 4;
    if(vrButton!=5&&dashboardButton!=5)return 5;
    return 3;
 }
 static void ResolveDesktop(){
    if(!exclusive)return;
    if(!BlockAvailable){
       exclusive=false;dirty=true;CancelLeft();
       EVRSettingsError clearError=0;
       OpenVR.Settings.SetBool(section,"exclusive_mouse",false,ref clearError);
       if(clearError!=0)saveError=true;
       return;
    }
    int corrected=DistinctButton(mode,desktopButton);
    if(corrected==desktopButton)return;
    desktopButton=corrected;
    EVRSettingsError err=0;
    OpenVR.Settings.SetInt32(section,desktopSetting,corrected,ref err);
    if(err!=0)ReleaseDesktop();
 }
 static bool exclusive,canEscape,emergency;
 static EscapeWindow escapeWindow;
 [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr hwnd,int id,uint modifiers,uint vk);
 [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr hwnd,int id);
 sealed class EscapeWindow:NativeWindow,IDisposable {
    public EscapeWindow(){
        CreateHandle(new CreateParams{Parent=new IntPtr(-3)});
        canEscape=RegisterHotKey(Handle,1,0x4003,0x4D);
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x312&&m.WParam.ToInt32()==1){ReleaseDesktop();return;}
        base.WndProc(ref m);
    }
    public void Dispose(){if(canEscape)UnregisterHotKey(Handle,1);DestroyHandle();}
 }
 static void ReleaseDesktop(){
    CancelQuick();StopQuick();emergency=true;DashboardToggle.Cancel();dashboardButton=0;CancelLeft();mode=0;exclusive=false;captured=0;paired=false;
    pending=armed=localPress=hover=-1;dirty=true;
    if(hook!=IntPtr.Zero&&UnhookWindowsHookEx(hook))hook=IntPtr.Zero;
    if(held)Key(false);
    EVRSettingsError err=0;
    OpenVR.Settings.SetBool(section,"exclusive_mouse",false,ref err);
    bool saved=err==0;
    OpenVR.Settings.SetInt32(section,setting,0,ref err);
    saved &= err==0;
    OpenVR.Settings.SetInt32(section,dashboardSetting,0,ref err);
    if(saved&&err==0)emergency=false;
 }
 static bool Allowed(int selected,bool blockAll,bool escape){
    return selected>=1&&selected<=5&&(escape||(!blockAll&&selected<=2));
 }
 static bool CaptureButton(int button,bool down){
    if(button<1||button>5)return false;
    int bit=1<<button;
    if(!down){
        if((captured&bit)==0)return false;
        captured &= ~bit;
        if(button==quickOwner){ReleaseQuick();return true;}
        if(button==desktopButton&&leftSent){EndLeft();return true;}
        if(button==mode&&paired){
            paired=false;
            if(held)Key(false);
            if(panelOpen&&localPress>=0&&localPress==hover)pending=localPress>=10?localPress:(localPress+1)%6;
            localPress=-1;
        }
        return true;
    }
    if(emergency||!Ready())return false;
    if(button==dashboardButton&&DashboardAllowed()){
        if((captured&bit)==0){
            captured|=bit;
            BeginQuick(button);
        }
        return true;
    }
    if(!Blocking&&!Allowed(mode,exclusive,canEscape))return false;
    if((captured&bit)!=0)return true;
    if(exclusive&&button==desktopButton){
        // With the default assignment preserve native clicks including drags and double-clicks.
        if(button==4)return false;
        if(leftSent)return true;
        if(!sendLeft(true)){emergency=true;return true;}
        leftSent=true;sentAt=time.ElapsedMilliseconds;
        captured|=bit;return true;
    }
    if(!exclusive&&button>2&&button!=mode)return false;
    captured|=bit;
    if(button==mode&&!held&&Key(true)){
        localPress=panelOpen?hover:-1;paired=true;
    }
    return true;
 }
 static bool Route(int msg,int data){
    switch(msg){
      case 0x201:case 0x202:return CaptureButton(4,msg==0x201);
      case 0x204:case 0x205:return CaptureButton(5,msg==0x204);
      case 0x207:case 0x208:return CaptureButton(3,msg==0x207);
      case 0x20B:case 0x20C:return CaptureButton((int)((uint)data>>16),msg==0x20B);
      case 0x20A:if(RouteWheel(data>>16))return true;goto case 0x20E;
      case 0x20E:return Blocking&&Ready();
      default:return false;
    }
 }
 static IntPtr OnMouse(int code,IntPtr m,IntPtr d){
    // Leave software-generated input (including SteamVR's own desktop clicks) alone.
    if(code>=0&&m.ToInt64()!=0x200&&(Marshal.ReadInt32(d,12)&1)==0&&Route(m.ToInt32(),Marshal.ReadInt32(d,8)))return new IntPtr(1);
    return CallNextHookEx(hook,code,m,d);
 }
 static int mode=1,hover=-1;
 static ulong panel,thumb;
 const string id="org.vrmouse.dashboard";
 static CVROverlay o;
 static CVRSystem sys;
 static Timer timer=new Timer();
 static long nextUpdate;
 static bool dirty=true,saveError;
 static uint size=(uint)Marshal.SizeOf(typeof(VREvent_t));
 static void Log(string x){try{File.AppendAllText(path+"log",DateTime.Now+" "+x+Environment.NewLine);}catch{}}
 static void Check(EVROverlayError e){if((int)e!=0)throw new Exception(e.ToString());}
 static void Mouse(Graphics g,int x,int y,int button,Color c){
 using(var pen=new Pen(c,6)){
 g.DrawArc(pen,x-35,y,70,70,180,180);g.DrawArc(pen,x-35,y+40,70,70,0,180);
 g.DrawLine(pen,x-35,y+35,x-35,y+75);g.DrawLine(pen,x+35,y+35,x+35,y+75);
 g.DrawLine(pen,x,y+16,x,y+36);
 if(button==0)g.DrawLine(pen,x-51,y+105,x+51,y+5);
 else using(var b=new SolidBrush(c))g.FillRectangle(b,x-49,y+(button==1?57:28),10,22);
 }}
 static void Push(Bitmap b,ulong handle){
 var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
 try{unsafe{byte* p=(byte*)data.Scan0;int pixels=checked(data.Width*data.Height);for(int i=0;i<pixels;i++,p+=4){byte r=p[2];p[2]=p[0];p[0]=r;}}
 Check(o.SetOverlayRaw(handle,data.Scan0,(uint)b.Width,(uint)b.Height,4));}finally{b.UnlockBits(data);}
 }
 const string speedKey="scroll_sensitivity";
 static int speed=100;
 static bool draggingSpeed,overSpeed,speedError;
 static float lastX;
 static int savedSpeed=100;
 static long nextSave;
 static int SpeedAt(float x){
 return 25+5*(int)Math.Round(Math.Max(0,Math.Min(35,(x-62)*35.0/1076.0)));
 }
 static bool SpeedHit(float x,float y){return !picking&&page==0&&y>=565&&y<=638&&x>=40&&x<=1160;}
 static void SyncSpeed(){
 if(draggingSpeed||speed!=savedSpeed)return;
 EVRSettingsError err=0;
 float value=OpenVR.Settings.GetFloat(section,speedKey,ref err);
 if(err==0&&value>=25&&value<=200){
 int read=5*(int)Math.Round(value/5);
 if(read!=speed){speed=savedSpeed=read;dirty=true;speedError=false;}
 }}
 static void SetSpeed(float x,bool final){
 int next=SpeedAt(x);
 if(next!=speed){speed=next;dirty=true;}
 if(savedSpeed==speed||(!final&&time.ElapsedMilliseconds<nextSave))return;
 nextSave=time.ElapsedMilliseconds+120;
 EVRSettingsError err=0;
 OpenVR.Settings.SetFloat(section,speedKey,speed,ref err);
 speedError=err!=0;
 if(speedError)speed=savedSpeed;else savedSpeed=speed;
 dirty=true;
 }
 static void EndSpeed(){
 if(draggingSpeed){SetSpeed(lastX,true);draggingSpeed=false;dirty=true;}
 }
 const string section="driver_vrmouse",setting="vrmouse_button";
 static string backupKey=null;
 static string KeyLabel(int vk){
 if(vk>=112&&vk<=124)return "F"+(vk-111);
 switch(vk){
 case 0:return "either Windows key";
 case 9:return "Tab";
 case 145:return "Scroll Lock";
 case 93:return "Menu";
 case 19:return "Pause";
 case 45:return "Insert";
 case 36:return "Home";
 case 35:return "End";
 case 162:return "Left Ctrl";
 case 163:return "Right Ctrl";
 case 164:return "Left Alt";
 case 165:return "Right Alt";
 default:return null;
 }}
 static void SyncKeyboard(){
 EVRSettingsError e=0;
 bool enabled=OpenVR.Settings.GetBool(section,"keyboard_enabled",ref e);
 string next=null;
 if(e==0&&!enabled)next="";
 if(e==0&&enabled){
 int vk=OpenVR.Settings.GetInt32(section,"keyboard_click_key",ref e);
 if(e==0)next=KeyLabel(vk);
 }
 if(backupKey!=next){backupKey=next;if(page==0&&!KeyOn)picking=false;dirty=true;Log("Keyboard backup "+(next==null?"unavailable":next==""?"off":next));}
 SyncDashboardKeyboard();
 }
 static void SyncMode(){
 SyncDashboardIcon();SyncKeyboard();SyncSpeed();
 if(paired||held||captured!=0||emergency)return;
 EVRSettingsError err=0;
 int bind=OpenVR.Settings.GetInt32(section,dashboardSetting,ref err);
 bool bindingsRead=err==0||err==EVRSettingsError.UnsetSettingHasNoDefault;
 bind=DashboardSelection(bind,err);
 if(bind!=dashboardButton){dashboardButton=bind;dirty=true;DashboardToggle.Cancel();}
 int v=OpenVR.Settings.GetInt32(section,setting,ref err);
 bindingsRead &= err==0&&v>=0&&v<=5;
 if(err==0&&v>=0&&v<=5&&v!=mode){mode=v;dirty=true;}
 bool requested=OpenVR.Settings.GetBool(section,"exclusive_mouse",ref err);
 requested=requested&&err==0&&bindingsRead;
 if(exclusive!=requested){exclusive=requested;dirty=true;}
 int selected=OpenVR.Settings.GetInt32(section,desktopSetting,ref err);
 if(desktopButton!=(err==0?selected:4))dirty=true;desktopButton=err==0?selected:4;
 ResolveDesktop();
 }
 static void Update(){
 if(emergency&&BlockAvailable)ReleaseDesktop();
 SyncMode();
 if(!Live(vr))Find(ref vr,VR);
 if(!Live(vr)){Application.ExitThread();return;}
 Connect();
 bool ready=Ready()&&!emergency;
 bool active=ready&&Allowed(mode,exclusive,canEscape);
 bool desktopActive=ready&&Blocking;
 if(!desktopActive&&(deliveredLeft||leftSent)){CancelLeft();captured&=~(1<<desktopButton);}
 if(leftSent&&(!desktopActive||(captured&(1<<desktopButton))==0||time.ElapsedMilliseconds-sentAt>120000)){
    EndLeft();captured&=~(1<<desktopButton);
 }
 if(held&&(!active||!paired||time.ElapsedMilliseconds-pressedAt>120000)){Key(false);paired=false;captured&=~(1<<mode);localPress=-1;}
 if(held)link.Write(16,Environment.TickCount);
 bool needHook=active||desktopActive||(DashboardAllowed()&&ready);
 if(needHook&&hook==IntPtr.Zero){
 hook=SetWindowsHookEx(14,cb,GetModuleHandle(null),0);
 if(hook==IntPtr.Zero)lastError=Marshal.GetLastWin32Error();
 }
 if(!needHook&&captured==0&&!paired&&hook!=IntPtr.Zero&&UnhookWindowsHookEx(hook))hook=IntPtr.Zero;
 bool depth=ready&&link.ReadInt32(24)==1;
 bool attached=hook!=IntPtr.Zero;
 bool conflict=DashboardConflict();
 // Compare primitives before constructing the diagnostic string.
 long status=((long)(uint)lastError<<24)|((long)desktopButton<<16)|((long)dashboardButton<<12)|
    ((long)mode<<8)|(canEscape?1L:0)|(exclusive?2L:0)|(conflict?4L:0)|(needHook?8L:0)|
    (attached?16L:0)|(depth?32L:0)|(ready?64L:0);
 if(previousStatus!=status){
    previousStatus=status;dirty=true;
    Log("Escape="+canEscape+" Exclusive="+exclusive+" Dashboard="+dashboardButton+" Conflict="+conflict+
        " DesktopLeft="+desktopButton+" Mapping="+(needHook&&attached)+" Depth wheel="+depth+
        " Standalone driver="+ready+" mode="+mode+" hook="+attached+" error="+lastError);
 }
 }
 // One device and texture per helper session. Only discard CPU-side
 // drawing resources while hidden. DropTexture still runs on error/exit.
 static void UpdatePanelVisibility(bool visible,long now){
    if(visible){
       dropAt=0;
       if(!panelOpen && !fallback && (gpu==null || frame==null)){
          lastVisual=null;
          dirty=true;
       }
    }else if(gpu==null){
       FreeFrame();
    }else if(frame!=null){
       if(dropAt==0)dropAt=now+8000;
       if(now>=dropAt){
          FreeFrame();
          Log("Hidden dashboard frame released; DirectX retained");
       }
    }
    panelOpen=visible;
 }
 static long nextStopCheck; static bool CheckStop(){nextStopCheck=time.ElapsedMilliseconds+900;return File.Exists(path+"stop");} static long dropAt; static long clearAt; static void Tick(){
 VREvent_t ev=new VREvent_t();
 if(!DrainEvents())return;
 if(held&&link!=null)link.Write(16,Environment.TickCount);if(time.ElapsedMilliseconds>=nextUpdate){Update();nextUpdate=time.ElapsedMilliseconds+750;}
 if(time.ElapsedMilliseconds>=nextStopCheck&&CheckStop()&&!held&&captured==0){Application.ExitThread();return;}
 bool visible=o.IsOverlayVisible(panel)&&o.IsDashboardVisible();
 UpdatePanelVisibility(visible,time.ElapsedMilliseconds);
 if(!visible){
 if(hover!=-1||overSpeed||draggingSpeed)dirty=true;EndSpeed();overSpeed=false;localPress=-1;hover=-1;}
 int delay=visible?30:300;
 if(timer.Interval!=delay)timer.Interval=delay;
 while(o.PollNextOverlayEvent(panel,ref ev,size)){
 if(ev.eventType==700){sys.AcknowledgeQuit_Exiting();Application.ExitThread();return;}
 if(!visible)continue; var m=ev.data.mouse;
 if(ev.eventType==300||ev.eventType==301||ev.eventType==302){
 // OpenVR event coordinates start at the lower left of the overlay.
 float py=780-m.y;
 bool missing=m.x==0&&m.y==0;
 if(ev.eventType==300||!missing)lastX=m.x;
 bool onTrack=missing?overSpeed:SpeedHit(m.x,py);
 if(onTrack)clearAt=0;if(onTrack!=overSpeed){overSpeed=onTrack;dirty=true;}
 if(ev.eventType!=300&&time.ElapsedMilliseconds<nextPanelAction){armed=localPress=-1;continue;}if(ev.eventType==301&&m.button==1&&onTrack){
 draggingSpeed=true;armed=localPress=hover=-1;dirty=true;
 SetSpeed(lastX,false);continue;
 }
 if(draggingSpeed){
 if(ev.eventType==302)EndSpeed();
 else if(ev.eventType==300)SetSpeed(lastX,false);
 continue;
 }
 if(onTrack){
 if(ev.eventType==302&&m.button==1&&armed<0)SetSpeed(lastX,true);
 armed=localPress=hover=-1;
 continue;
 }
 int h=Hit(m.x,py);
 if(ev.eventType==300){
 if(h>=0)clearAt=0;else if(hover>=0&&clearAt==0)clearAt=time.ElapsedMilliseconds+85;if(h>=0&&hover!=h){hover=h;dirty=true;}
 }else if(m.button==1){
 // Some dashboard click events omit coordinates. Use the last gaze target.
 int target=missing?hover:h;
 if(ev.eventType==301){armed=target;}
 else{
 int chosen=armed>=0?armed:target;
 if(chosen>=0&&(missing||h==chosen))pending=chosen>=10?chosen:(chosen+1)%6;
 armed=-1;
 }
 }
 }
 if(ev.eventType==304){clearAt=time.ElapsedMilliseconds+85;}if(ev.eventType==501&&!visible){EndSpeed();overSpeed=false;localPress=-1;hover=-1;armed=-1;dirty=true;}
 }
 if(clearAt!=0&&time.ElapsedMilliseconds>=clearAt){clearAt=0;hover=-1;overSpeed=false;dirty=true;}ApplyPending(); if(dirty&&visible){
    bool resuming=gpu!=null && frame==null;
    Draw(false);
    if(resuming && gpu!=null && !fallback)Log("Dashboard DirectX texture reused");
 }
 }
 static void OnTick(object sender,EventArgs args){
    try{Tick();}catch(Exception ex){Log(ex.ToString());Application.ExitThread();}
 }
 [STAThread] static void Main(string[] args){
 bool first;
 using(var mutex=new System.Threading.Mutex(true,@"Local\VRMouseDashboard",out first)){
 if(!first)return;
 try{
 using(var b=new Bitmap(160,160)){
 using(var g=Graphics.FromImage(b)){g.SmoothingMode=SmoothingMode.AntiAlias;Mouse(g,80,25,1,Color.White);}
 if(args.Length>0&&args[0]=="preview"){b.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"icon.png"));Draw(true);return;}
 Find(ref vr,VR);if(!Live(vr))return;
 EVRInitError e=0;sys=OpenVR.Init(ref e,EVRApplicationType.VRApplication_Overlay);
 if(sys==null)throw new Exception(e.ToString());
 DashboardToggle.Configure();
 o=OpenVR.Overlay;
 Check(o.CreateDashboardOverlay(id,displayName,ref panel,ref thumb));
 SyncDashboardIcon();
 Push(b,thumb);}
 Check(o.SetOverlayWidthInMeters(panel,1.65f));
 HmdVector2_t scale=new HmdVector2_t{v0=1200,v1=780};
 Check(o.SetOverlayMouseScale(panel,ref scale));
 Check(o.SetOverlayInputMethod(panel,VROverlayInputMethod.Mouse));
 dispatcher=new Control();dispatcher.CreateControl();escapeWindow=new EscapeWindow();Update();Draw(false);Log("Dashboard ready");
 quickTimer.Tick+=QuickTick;dashboardTimer.Tick+=PollDashboardKey;
 timer.Interval=400;timer.Tick+=OnTick;
 timer.Start();Application.Run();
 }catch(Exception ex){Log(ex.ToString());}
 finally{
 CancelQuick();StopQuick();quickTimer.Dispose();DisposeRing();dashboardTimer.Stop();dashboardTimer.Tick-=PollDashboardKey;dashboardTimer.Dispose();
 timer.Stop();timer.Tick-=OnTick;timer.Dispose();
 FreeFrame();DashboardToggle.Cancel();CancelLeft();
 if(dispatcher!=null)dispatcher.Dispose();if(escapeWindow!=null)escapeWindow.Dispose();if(hook!=IntPtr.Zero)UnhookWindowsHookEx(hook);for(int i=0;held&&i<5;i++)if(!Key(false))System.Threading.Thread.Sleep(50);
 if(link!=null)link.Dispose();
 if(vr!=null)vr.Dispose();
 if(o!=null&&panel!=0)o.DestroyOverlay(panel);DropTexture();if(sys!=null)OpenVR.Shutdown();Log("Exited");}
 }}}
























