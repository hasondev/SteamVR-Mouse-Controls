using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Valve.VR;
partial class VRMouse {
 const string displayName="VR Mouse Controls";
 static int page;
 static readonly string[] names={"Rear","Front","Middle","Left","Right","Off"};
 static readonly string[] captions={"Mouse 4","Mouse 5","Wheel click","Left button","Right button","No mouse mapping"};
 static bool Inside(float x,float y,int l,int t,int w,int h){return x>=l&&x<l+w&&y>=t&&y<t+h;}
 static readonly int[] keys={0,9,145,93,19,45,36,35,162,164,163,165,112,113,114,115,116,117,118,119,120,121,122,123,124};
 static bool picking;
 static bool KeyOn{get{return !String.IsNullOrEmpty(backupKey);}}
 static int Hit(float x,float y){
 if(Inside(x,y,987,695,165,72))return KeyOn?41:42;
 if(KeyOn&&Inside(x,y,763,695,208,72))return picking?43:40;
 if(picking){
 if(Inside(x,y,952,32,200,75))return 43;
 for(int i=0;i<25;i++)if(Inside(x,y,48+i%5*224,156+i/5*102,208,87))return 50+i;
 return -1;
 }
 if(Inside(x,y,595,26,270,76))return 10;
 if(Inside(x,y,865,26,289,76))return 11;
 if(page==1){
 if(Inside(x,y,904,143,124,69))return 20;
 if(Inside(x,y,1028,143,124,69)&&canEscape&&mode!=0)return 21;
 if(!exclusive||mode==0)return -1;
 }
 for(int i=0;i<(page==0?6:5);i++)
 if(Inside(x,y,48+i%3*374,267+i/3*119,356,102))return page==0?i:i+1==mode?-1:31+i;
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
 static string lastVisual;
 static string Visual(){
 return string.Join("|",page,picking,mode,exclusive,desktopButton,hover,speed,overSpeed||draggingSpeed,backupKey,canEscape,saveError,speedError,hook!=IntPtr.Zero);
 }
 static void Draw(bool preview){
 string next=Visual();
 if(!preview&&next==lastVisual){dirty=false;return;}
 lastVisual=next;
 if(frame==null)frame=new Bitmap(1200,780);
 using(g=Graphics.FromImage(frame))PaintPanel();
 if(preview)frame.Save(path+"png",System.Drawing.Imaging.ImageFormat.Png);else Present(frame);
 dirty=false;
 }
 static void PaintPanel(){
 bool desk=page==1,block=exclusive&&mode!=0;
 g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 g.Clear(C("08090B"));if(picking){DrawKeys();Footer();return;}Icon(70,62,0,blue);T(displayName,108,60,39,white,true);
 Box(595,26,559,76,19,"16181C");Box(desk?865:601,32,desk?283:260,64,14,"303841");
 if(hover==10||hover==11)Box(hover==11?865:601,32,hover==11?283:260,64,14,"3C454F",white);
 T("VR clicks",731,63,29,desk?gray:blue,true,true);T("Desktop clicks",1006,63,29,desk?blue:gray,true,true);
 using(var pen=new Pen(C("303239"),2)){g.DrawLine(pen,48,123,1152,123);g.DrawLine(pen,48,685,1152,685);}
 string error=saveError&&mode==0&&KeyOn?"Select a mouse button before disabling keyboard backup.":saveError||speedError?"Unable to save. Check SteamVR Settings.":mode!=0&&!Allowed(mode,exclusive,canEscape)?"Mapping paused. Emergency shortcut unavailable.":mode!=0&&hook==IntPtr.Zero?"Waiting for the VR Mouse driver.":null;
 if(desk){
 T("Block other clicks and scrolling",48,174,33,white,true);
 Box(904,143,248,69,15,"16181C");Box(block?1028:910,149,118,57,11,"304152");
 if(hover==20||hover==21)Box(hover==21?1028:910,149,118,57,11,"3C454F",white);
 T("Off",968,177,28,block?gray:blue,true,true);T("On",1086,177,28,!canEscape||mode==0?dim:block?blue:gray,true,true);
 T(error??(block?"Choose one button to keep left-clicking in Windows.":"Turn on blocking to reserve one button for Windows left-clicks."),48,222,27,error==null?gray:"FFBC7A");
 }else{
 T("Choose your VR click button",48,174,33,white,true);
 T(error??(mode==0?"Mouse mapping is off. Choose a button to resume.":"Hold to drag a window. Scroll while holding to change its distance."),48,222,27,error==null?gray:"FFBC7A");}
 for(int i=0;i<(desk?(block?5:0):6);i++){
 int x=48+i%3*374,y=267+i/3*119;
 bool sel=desk?desktopButton==i+1:mode==(i+1)%6,locked=desk&&i+1==mode,hot=hover==(desk?31+i:i);
 string ink=locked?dim:sel?blue:white;
 Box(x,y,356,102,16,hot?"3C454F":sel?"162C3B":locked?"141519":card,hot?white:sel?blue:null);
 Icon(x+51,y+51,i,ink);T(names[i],x+93,y+33,30,ink,true);
 T(locked?"Reserved for VR":captions[i],x+93,y+71,23,locked?dim:gray);
 if(sel){using(var b=new SolidBrush(C(blue)))g.FillEllipse(b,x+299,y+34,34,34);
 using(var p=new Pen(C("0B2433"),4))g.DrawLines(p,new[]{new Point(x+307,y+51),new Point(x+314,y+58),new Point(x+325,y+44)});}
 }
 if(!desk){
 T("Scroll sensitivity",48,544,31,white,true);T(speed+"%",1057,544,33,blue,true);
 int fill=(int)Math.Round(1076*(speed-25)/175.0);
 Box(62,596,1076,10,5,"3C4048");if(fill>0)Box(62,596,fill,10,5,blue);
 using(var b=new SolidBrush(C(overSpeed||draggingSpeed?blue:white)))g.FillEllipse(b,44+fill,583,36,36);
 T("25%",50,642,23,gray);T("Default",523,642,23,gray,false,true);T("200%",1074,642,23,gray);
 }else{
 if(!block){T("Desktop blocking is off",600,350,36,white,true,true);
 T(mode==0?"Select a VR click button first.":!canEscape?"Ctrl + Alt + M is unavailable.":"VR button assignments still apply.",600,414,28,gray,false,true);}
 Box(48,523,1104,125,18,"181A1E");
 T("VR click",78,558,25,gray);T(mode==0?"Off":names[mode-1]+" button",78,603,30,white,true);
 T(block?"Windows left-click":"Desktop blocking",434,558,25,gray);T(block?names[desktopButton-1]+" button":"Off",434,603,30,white,true);
 T("Desktop scrolling",808,558,25,gray);T(block?"Blocked":"Available",808,603,30,white,true);}
 Footer();
 }
 static void DrawKeys(){
 T("Choose a backup key",48,62,39,white,true);
 T(saveError?"Unable to save. Try another key.":"Select a key to use for VR clicks.",48,112,26,gray);
 Box(952,32,200,75,15,hover==43?"3C454F":card,hover==43?white:null);T("Cancel",1052,69,27,white,true,true);
 for(int i=0;i<25;i++){
 int x=48+i%5*224,y=156+i/5*102;
 bool hot=hover==50+i,sel=backupKey==KeyLabel(keys[i]);
 Box(x,y,208,87,14,hot?"3C454F":sel?"162C3B":card,hot?white:sel?blue:null);
 T(i==0?"Windows":KeyLabel(keys[i]),x+104,y+43,27,sel?blue:white,true,true);}
 using(var pen=new Pen(C("303239"),2))g.DrawLine(pen,48,685,1152,685);
 }
 static void Footer(){
 T("Restore Windows",48,730,23,gray);Box(249,704,202,55,12,card);T(canEscape?"Ctrl + Alt + M":"Unavailable",350,731,24,white,true,true);
 T("Keyboard Backup",KeyOn?548:762,730,23,gray);
 if(KeyOn){
 bool hot=hover==40||hover==43;
 Box(763,695,208,72,15,hot?"3C454F":card,hot?white:blue);
 T(backupKey=="either Windows key"?"Windows":backupKey,854,731,24,white,true,true);
 using(var p=new Pen(C(blue),3))g.DrawLines(p,new[]{new Point(932,728),new Point(940,736),new Point(948,728)});}
 Box(987,695,165,72,35,KeyOn?"15567D":card,hover==41||hover==42?white:null);
 T(KeyOn?"On":"Off",KeyOn?1035:1100,730,25,white,true,true);
 using(var b=new SolidBrush(C(KeyOn?blue:gray)))g.FillEllipse(b,KeyOn?1090:997,705,52,52);
 }
 static void SelectPanel(int id){ dirty=true;saveError=false;
 if(id>=10&&id<=11){page=id-10;armed=localPress=hover=-1;return;}
 EVRSettingsError err=0;
 if(id>=40){
 if(id==40&&KeyOn)picking=true;
 else if(id==43)picking=false;
 else if(id==41||id==42){
 if(id==41&&mode==0){saveError=true;picking=false;return;}
 OpenVR.Settings.SetBool(section,"keyboard_enabled",id==42,ref err);
 if(err==0)picking=false;
 }else if(picking&&id>=50&&id<75&&KeyOn){
 OpenVR.Settings.SetInt32(section,"keyboard_click_key",keys[id-50],ref err);
 if(err==0)picking=false;
 }
 armed=localPress=hover=-1;saveError=err!=0;if(id!=40&&id!=43)SyncKeyboard();return;
 }
 if(page==1&&(id==20||id==21)){
 if(id==21&&(!canEscape||mode==0||!Ready())){saveError=true;return;}
 if(id==21){
 int safe=DistinctButton(mode,desktopButton);
 OpenVR.Settings.SetInt32(section,desktopSetting,safe,ref err);
 if(err!=0){saveError=true;return;}
 desktopButton=safe;
 }
 OpenVR.Settings.SetBool(section,"exclusive_mouse",id==21,ref err);
 if(err==0)exclusive=id==21;
 }else if(page==1&&exclusive&&id>=31&&id<=35&&id-30!=mode){
 OpenVR.Settings.SetInt32(section,desktopSetting,id-30,ref err);
 if(err==0)desktopButton=id-30;
 }else return;
 saveError=err!=0;nextUpdate=0;SyncKeyboard();
 }
}








