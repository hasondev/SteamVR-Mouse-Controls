using System;
using System.Drawing;
using System.Drawing.Drawing2D;
class Sample {
 static Graphics g;
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 const string white="F5FAFF",blue="61DCFF",gray="AEC3D6",dim="849AAD",card="1C3144";
 static void Box(int x,int y,int w,int h,int r,string color,string edge=null){
 using(var p=new GraphicsPath()){
 int d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();
 g.FillPath(new SolidBrush(C(color)),p);if(edge!=null)g.DrawPath(new Pen(C(edge),3),p);}}
 static void T(string s,int x,int y,int n,string color=white,bool bold=false,bool center=false){
 var f=new Font(bold?"Segoe UI Semibold":"Segoe UI",n,FontStyle.Regular,GraphicsUnit.Pixel);
 var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center};
 g.DrawString(s,f,new SolidBrush(C(color)),x,y,fmt);}
 static void Drop(int y,string s){
 Box(310,y-18,220,36,4,"22252D");T(s,321,y,14,"F1F5F9",true);
 g.DrawLines(new Pen(C("E2E5EA"),2),new[]{new Point(507,y-3),new Point(512,y+2),new Point(517,y-3)});}
 static void Toggle(int y,bool on){
 Box(310,y-17,220,34,4,"20232B");Box(on?420:310,y-17,110,34,4,"353945");
 T("No",365,y,14,on?"91969E":white,true,true);T("Yes",475,y,14,on?white:"91969E",true,true);}
 static void Panel(bool on){
 Box(0,0,568,676,10,"0A0F14","293540");
 T("VR Mouse Controls",34,40,23,white,true);
 g.DrawLine(new Pen(C("29313B")),34,77,530,77);
 T("Mouse Button for VR Clicks",34,114,15);Drop(114,"REAR (MOUSE 4)");
 T("Scroll Sensitivity (%)",34,170,15);Box(310,167,220,6,3,"191D23");
 g.FillEllipse(new SolidBrush(C("232730")),387,150,40,40);T("100",407,170,14,white,true,true);
 T("Block other desktop clicks and",34,215,15);T("scrolling",34,235,15);Toggle(225,on);
 int y=289;
 if(on){
 string[] lines={"When blocking is on, use the box","below to choose a Windows left-click","button. If it matches your VR button,","another is assigned automatically.","Press Ctrl + Alt + M to restore","Windows controls."};
 for(int i=0;i<lines.Length;i++)T(lines[i],34,272+20*i,15);
 T("Windows Left Click (Monitor)",34,420,15);Drop(420,"LEFT CLICK");y=476;
 }
 T("Keyboard Backup",34,y,15);Toggle(y,true);
 T("Keyboard Input",34,y+54,15);Drop(y+54,"RIGHT CTRL");
 }
 static void Main(){
 using(var b=new Bitmap(2448,1560)){
 g=Graphics.FromImage(b);g.ScaleTransform(2,2);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 g.Clear(C("131E29"));
 for(int i=0;i<2;i++){
 var state=g.Save();g.TranslateTransform(28+600*i,78);
 T(i==0?"Blocking off":"Blocking on",0,-39,23,white,true);
 Panel(i==1);g.Restore(state);}
 g.Dispose();b.Save("settings-hd.png");using(var resized=new Bitmap(b,1224,780))resized.Save("settings.png");}}
}

