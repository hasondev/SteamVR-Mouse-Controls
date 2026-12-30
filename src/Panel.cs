using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Valve.VR;
partial class VRMouse {
 const string displayName="VR Mouse Controls";
 static int page;
 static bool DashboardReserved(int button){
 return button!=0&&(button==mode||(exclusive&&BlockAvailable&&button==desktopButton));
 }
 static readonly string[] names={"Rear","Forward","Middle","Left","Right","Off"};
 static readonly string[] captions={"Mouse 4","Mouse 5","Wheel click","Left button","Right button","No mouse mapping"};
 static bool Inside(float x,float y,int l,int t,int w,int h){return x>=l&&x<l+w&&y>=t&&y<t+h;}
 static readonly int[] keys={0,9,145,93,19,45,36,35,162,164,163,165,112,113,114,115,116,117,118,119,120,121,122,123,124};
 static bool picking;
 static string PanelKey{get{return page==2?dashboardBackupKey:backupKey;}}
 static bool KeyOn{get{return page!=1&&!String.IsNullOrEmpty(PanelKey);}}
 static bool KeyReserved(int vk){return KeyLabel(vk)==(page==2?backupKey:dashboardBackupKey);}
 static int Hit(float x,float y){
 if(page!=1&&Inside(x,y,987,695,165,72))return KeyOn?41:42;
 if(KeyOn&&Inside(x,y,763,695,208,72))return picking?43:40;
 if(picking){
 if(Inside(x,y,952,32,200,75))return 43;
 for(int i=0;i<25;i++)if(Inside(x,y,48+i%5*224,156+i/5*102,208,87))return KeyReserved(keys[i])?-1:50+i;
 return -1;
 }
 if(Inside(x,y,390,26,205,76))return 12;
 if(Inside(x,y,595,26,270,76))return 10;
 if(Inside(x,y,865,26,289,76))return 11;
 if(page==1){
 if(Inside(x,y,904,143,124,69))return 20;
 if(Inside(x,y,1028,143,124,69)&&canEscape&&BlockAvailable)return 21;
 if(!Blocking)return -1;
 }
 for(int i=0;i<(page==1?5:6);i++)
 if(Inside(x,y,48+i%3*374,267+i/3*119,356,102))return page==2?(DashboardReserved((i+1)%6)?-1:80+i):page==0?i:DesktopReserved(i+1)?-1:31+i;
 return -1;
 }
 static Bitmap frame;
 static Graphics g;
 static void FreeFrame(){if(frame!=null){frame.Dispose();frame=null;ReleaseFonts();}}
 static Color C(string hex){return Color.FromArgb(unchecked((int)0xff000000)|Convert.ToInt32(hex,16));}
 const string white="F5FAFF",blue="64C9FF",gray="BEC4CD",dim="898E98",card="202228";
 static void Box(int x,int y,int w,int h,int r,string color,string edge=null){
 using(var p=new GraphicsPath()){
 int d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();
 using(var b=new SolidBrush(C(color)))g.FillPath(b,p);
 if(edge!=null)using(var pen=new Pen(C(edge),3))g.DrawPath(pen,p);}}
 static readonly System.Collections.Generic.Dictionary<int,Font> fonts=new System.Collections.Generic.Dictionary<int,Font>();
 static Font GetFont(int size,bool bold){
 int key=bold?-size:size;
 Font font;
 if(!fonts.TryGetValue(key,out font)){
 font=new Font(bold?"Segoe UI Semibold":"Segoe UI",size,FontStyle.Regular,GraphicsUnit.Pixel);
 fonts.Add(key,font);}
 return font;}
 static void ReleaseFonts(){foreach(Font font in fonts.Values)font.Dispose();fonts.Clear();}
 static void T(string s,int x,int y,int n,string color=white,bool bold=false,bool center=false){
 var f=GetFont(n,bold);
 using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center})
 using(var b=new SolidBrush(C(color)))g.DrawString(s,f,b,x,y,fmt);}
 static void Icon(int x,int y,int i,string color){
 using(var p=new Pen(C(color),3){StartCap=LineCap.Round,EndCap=LineCap.Round})
 using(var b=new SolidBrush(C(color))){
 if(i==5){g.DrawEllipse(p,x-20,y-20,40,40);g.DrawLine(p,x-14,y+14,x+14,y-14);return;}
 Box(x-17,y-25,34,50,16,"101115",color);
 if(i==3||i==4)g.FillPie(b,x-15,y-23,30,35,i==3?180:270,90);
 g.DrawLine(p,x,y-24,x,y-4);g.DrawLine(p,x-16,y-4,x+16,y-4);
 Box(x-4,y-17,8,12,4,i==2?color:"101115");
 if(i<2)Box(x-25,y+(i==0?2:-15),5,13,2,color);}}
 // Compare the values directly instead of boxing them into an object[]
 // and formatting a new string on every hover or slider update.
 struct VisualState {
    internal int Page,Mode,Desktop,Dashboard,Hover,Speed;
    internal bool Picking,Exclusive,SpeedHot,Escape,SaveError,SpeedError,Hook;
    internal string ClickKey,DashboardKey;
    internal bool Matches(VisualState b){
       return Page==b.Page && Mode==b.Mode && Desktop==b.Desktop && Dashboard==b.Dashboard &&
          Hover==b.Hover && Speed==b.Speed && Picking==b.Picking && Exclusive==b.Exclusive &&
          SpeedHot==b.SpeedHot && Escape==b.Escape && SaveError==b.SaveError &&
          SpeedError==b.SpeedError && Hook==b.Hook && ClickKey==b.ClickKey && DashboardKey==b.DashboardKey;
    }
 }
 static VisualState? lastVisual;
 static VisualState Visual(){
    return new VisualState {Page=page,Mode=mode,Desktop=desktopButton,Dashboard=dashboardButton,
       Hover=hover,Speed=speed,Picking=picking,Exclusive=exclusive,SpeedHot=overSpeed||draggingSpeed,
       Escape=canEscape,SaveError=saveError,SpeedError=speedError,Hook=hook!=IntPtr.Zero,
       ClickKey=backupKey,DashboardKey=dashboardBackupKey};
 }
 static void Draw(bool preview){
 var next=Visual();
 if(!preview&&lastVisual.HasValue&&next.Matches(lastVisual.Value)){dirty=false;return;}
 lastVisual=next;
 if(frame==null)frame=new Bitmap(1200,780);
 using(g=Graphics.FromImage(frame))PaintPanel();
 if(preview)frame.Save(path+"png",System.Drawing.Imaging.ImageFormat.Png);else Present(frame);
 dirty=false;
 }
 static void PaintPanel(){
 bool dash=page==2,desk=page==1,block=Blocking;
 g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 g.Clear(C("08090B"));if(picking){DrawKeys();Footer();return;}Icon(70,62,0,blue);T(displayName,108,60,29,white,true);
 Box(390,26,764,76,19,"16181C");
 if(dash||hover==12)Box(396,32,193,64,14,hover==12?"3C454F":"303841",hover==12?white:null);
 T("Dashboard",492,63,28,dash?blue:gray,true,true);
 if(!dash)Box(desk?865:601,32,desk?283:260,64,14,"303841");
 if(hover==10||hover==11)Box(hover==11?865:601,32,hover==11?283:260,64,14,"3C454F",white);
 T("VR clicks",731,63,29,page==0?blue:gray,true,true);T("Desktop clicks",1006,63,29,desk?blue:gray,true,true);
 using(var pen=new Pen(C("303239"),2)){g.DrawLine(pen,48,123,1152,123);g.DrawLine(pen,48,685,1152,685);}
 string error=saveError&&page==0&&mode==0&&KeyOn?"Select a mouse button before disabling keyboard backup.":saveError||speedError?"Unable to save. Check SteamVR Settings.":mode!=0&&!Allowed(mode,exclusive,canEscape)?"Mapping paused. Emergency shortcut unavailable.":mode!=0&&hook==IntPtr.Zero?"Waiting for the VR Mouse driver.":null;
 if(DashboardConflict()&&error==null)error="Choose a free mouse button on the Dashboard tab.";
 if(dash){
 T("Toggle the SteamVR dashboard",48,174,33,white,true);
 string warning=saveError?"Unable to save. Check SteamVR Settings.":DashboardConflict()?"Dashboard mouse shortcut paused. This button is already in use.":dashboardButton!=0&&!DashboardAllowed()?"Dashboard mouse shortcut paused. Emergency shortcut unavailable.":dashboardButton!=0&&hook==IntPtr.Zero?"Waiting for the VR Mouse driver.":null;
 T(warning??"Tap to toggle. In dashboard, hold 2.3s to recenter. Release to cancel.",48,222,27,warning==null?gray:"FFBC7A");
 }else if(desk){
 T("Block All other clicks and scrolling",48,174,33,white,true);
 Box(904,143,248,69,15,"16181C");Box(block?1028:910,149,118,57,11,"304152");
 if(hover==20||hover==21)Box(hover==21?1028:910,149,118,57,11,"3C454F",white);
 T("Off",968,177,28,block?gray:blue,true,true);T("On",1086,177,28,!canEscape||!BlockAvailable?dim:block?blue:gray,true,true);
 T(error??(block?"Choose one button to keep left-clicking in Windows.":"Turn on blocking to reserve one button for Windows left-clicks."),48,222,27,error==null?gray:"FFBC7A");
 }else{
 T("Choose your VR click button",48,174,33,white,true);
 T(error??(mode==0?"VR mouse click is off. Choose a button to resume.":"Hold to drag a window. Scroll while holding to change its distance."),48,222,27,error==null?gray:"FFBC7A");}
 for(int i=0;i<(desk?(block?5:0):6);i++){
 int x=48+i%3*374,y=267+i/3*119;
 bool sel=dash?dashboardButton==(i+1)%6:desk?desktopButton==i+1:mode==(i+1)%6,locked=dash?DashboardReserved((i+1)%6):desk&&DesktopReserved(i+1),hot=hover==(dash?80+i:desk?31+i:i);
 string ink=locked?dim:sel?blue:white;
 Box(x,y,356,102,16,hot?"3C454F":sel?"162C3B":locked?"141519":card,hot?white:sel?blue:null);
 Icon(x+51,y+51,i,ink);T(names[i],x+93,y+33,30,ink,true);
 T(locked?(i+1==mode?"Used by VR click":desk?"Used by Dashboard":"Used by Windows"):captions[i],x+93,y+71,23,locked?dim:gray);
 if(sel){using(var b=new SolidBrush(C(blue)))g.FillEllipse(b,x+299,y+34,34,34);
 using(var p=new Pen(C("0B2433"),4))g.DrawLines(p,new[]{new Point(x+307,y+51),new Point(x+314,y+58),new Point(x+325,y+44)});}
 }
 if(dash){
 Box(48,523,1104,125,18,"181A1E");
 T("VR click and Windows left-click keep their assigned buttons.",78,560,28,white,true);
 T(DashboardKeyConflict?"Backup paused. Choose a key different from the VR click key.":"The dashboard shortcut also works when VR mouse click is off.",78,607,26,DashboardKeyConflict?"FFBC7A":gray);
 }else if(!desk){
 T("Scroll sensitivity",48,544,31,white,true);T(speed+"%",1057,544,33,blue,true);
 int fill=(int)Math.Round(1076*(speed-25)/175.0);
 Box(62,596,1076,10,5,"3C4048");if(fill>0)Box(62,596,fill,10,5,blue);
 using(var b=new SolidBrush(C(overSpeed||draggingSpeed?blue:white)))g.FillEllipse(b,44+fill,583,36,36);
 T("25%",50,642,23,gray);T("Default",523,642,23,gray,false,true);T("200%",1074,642,23,gray);
 }else{
 if(!block){T("Desktop blocking is off",600,350,36,white,true,true);
 T(!BlockAvailable?"Assign a VR click or Dashboard button first.":!canEscape?"Ctrl + Alt + M is unavailable.":"VR button assignments still apply.",600,414,28,gray,false,true);}
 Box(48,523,1104,125,18,"181A1E");
 T("VR click",78,558,24,gray);T(mode==0?"Off":names[mode-1],78,603,29,white,true);
 T("Dashboard",316,558,24,gray);T(DashboardConflict()?"Paused":dashboardButton==0?"Off":names[dashboardButton-1],316,603,29,white,true);
 T(block?"Windows left-click":"Desktop blocking",570,558,24,gray);T(block?names[desktopButton-1]:"Off",570,603,29,white,true);
 T("Desktop scrolling",876,558,24,gray);T(block?"Blocked":"Available",876,603,29,white,true);}
 Footer();
 }
 static void DrawKeys(){
 T(page==2?"Dashboard backup key":"VR click backup key",48,62,39,white,true);
 T(saveError?"Unable to save. Try another key.":!KeyOn?"Saved key already in use. Choose another key to enable backup.":page==2?"Choose a key to toggle the dashboard. Dimmed keys are in use.":"Choose a VR click key. Dimmed keys are in use.",48,112,26,gray);
 Box(952,32,200,75,15,hover==43?"3C454F":card,hover==43?white:null);T("Cancel",1052,69,27,white,true,true);
 for(int i=0;i<25;i++){
 int x=48+i%5*224,y=156+i/5*102;
 bool hot=hover==50+i,sel=PanelKey==KeyLabel(keys[i]),locked=KeyReserved(keys[i]);
 Box(x,y,208,87,14,hot?"3C454F":sel?"162C3B":card,hot?white:sel?blue:null);
 T(i==0?"Windows":KeyLabel(keys[i]),x+104,y+43,27,locked?dim:sel?blue:white,true,true);}
 using(var pen=new Pen(C("303239"),2))g.DrawLine(pen,48,685,1152,685);
 }
 static void Footer(){
 T("Restore Windows",48,730,23,gray);Box(249,704,202,55,12,card);T(canEscape?"Ctrl + Alt + M":"Unavailable",350,731,24,white,true,true);
 if(page==1)return;
 bool conflict=page==2&&DashboardKeyConflict;
 T(conflict?"Key conflict (paused)":page==2?"Dashboard backup":"VR click backup",KeyOn?505:762,730,22,conflict?"FFBC7A":gray);
 if(KeyOn){
 bool hot=hover==40||hover==43;
 Box(763,695,208,72,15,hot?"3C454F":card,hot?white:blue);
 T(PanelKey=="either Windows key"?"Windows":PanelKey,854,731,24,white,true,true);
 using(var p=new Pen(C(blue),3))g.DrawLines(p,new[]{new Point(932,728),new Point(940,736),new Point(948,728)});}
 Box(987,695,165,72,35,KeyOn?"15567D":card,hover==41||hover==42?white:null);
 T(KeyOn?"On":"Off",KeyOn?1035:1100,730,25,white,true,true);
 using(var b=new SolidBrush(C(KeyOn?blue:gray)))g.FillEllipse(b,KeyOn?1090:997,705,52,52);
 }
 static void SelectPanel(int id){ dirty=true;saveError=false;
 if(page==2&&id>=80&&id<=85){
 int button=(id-79)%6;
 if(!DashboardReserved(button))SetDashboardButton(button);
 return;
 }
 if(id>=10&&id<=12){page=id-10;picking=false;armed=localPress=hover=-1;return;}
 EVRSettingsError err=0;
 if(id>=40){
 if(page==1)return;
 string enabledSetting=page==2?"dashboard_keyboard_enabled":"keyboard_enabled";
 string keySetting=page==2?"dashboard_keyboard_key":"keyboard_click_key";
 if(id==40&&KeyOn)picking=true;
 else if(id==43)picking=false;
 else if(id==41||id==42){
 if(page==0&&id==41&&mode==0){saveError=true;picking=false;return;}
 if(id==42){
 int saved=OpenVR.Settings.GetInt32(section,keySetting,ref err);
 if(err==0&&KeyReserved(saved)){picking=true;armed=localPress=hover=-1;return;}
 }
 if(err==0)OpenVR.Settings.SetBool(section,enabledSetting,id==42,ref err);
 if(err==0)picking=false;
 }else if(picking&&id>=50&&id<75&&!KeyReserved(keys[id-50])){
 OpenVR.Settings.SetInt32(section,keySetting,keys[id-50],ref err);
 if(err==0&&!KeyOn)OpenVR.Settings.SetBool(section,enabledSetting,true,ref err);
 if(err==0)picking=false;
 }
 armed=localPress=hover=-1;saveError=err!=0;if(id!=40&&id!=43)SyncKeyboard();return;
 }
 if(page==1&&(id==20||id==21)){
 if(id==21&&(!canEscape||!BlockAvailable||!Ready())){saveError=true;return;}
 if(id==21){
 int safe=DistinctButton(mode,desktopButton);
 OpenVR.Settings.SetInt32(section,desktopSetting,safe,ref err);
 if(err!=0){saveError=true;return;}
 desktopButton=safe;
 }
 OpenVR.Settings.SetBool(section,"exclusive_mouse",id==21,ref err);
 if(err==0)exclusive=id==21;
 }else if(page==1&&Blocking&&id>=31&&id<=35&&!DesktopReserved(id-30)){
 OpenVR.Settings.SetInt32(section,desktopSetting,id-30,ref err);
 if(err==0)desktopButton=id-30;
 }else return;
 saveError=err!=0;nextUpdate=0;SyncKeyboard();
 }
}








