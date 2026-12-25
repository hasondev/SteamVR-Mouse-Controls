using System;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
partial class VRMouse {
 static void CheckTest(bool ok,string what){if(!ok)throw new Exception(what);}
 public static void TestAll(){
 using(var f=MemoryMappedFile.CreateNew(null,28))
 using(link=f.CreateViewAccessor()){
 vr=Process.GetCurrentProcess();link.Write(4,vr.Id);link.Write(8,0x564D0003);link.Write(0,Environment.TickCount);link.Write(24,1);
 int[] msg={0,523,523,519,513,516};
 int desktopDown=0,desktopUp=0;
 sendLeft=delegate(bool down){if(down)desktopDown++;else desktopUp++;return true;};
 for(int choice=-1;choice<=6;choice++)for(int m=0;m<=5;m++)foreach(bool block in new[]{false,true}){
 mode=m;exclusive=block;canEscape=true;
 desktopButton=DistinctButton(m,choice);
 CheckTest(desktopButton>=1&&desktopButton<=5&&desktopButton!=m,"distinct desktop button");
 if(m==4&&choice==4)CheckTest(desktopButton==5,"left collision");
 for(int b=1;b<=5;b++){
 int data=b<=2?b<<16:0;
 bool desktop=block&&m!=0&&b==desktopButton;
 int before=desktopDown;
 bool expect=m!=0&&(block||b<=2||b==m)&&!(desktop&&b==4);
 CheckTest(Route(msg[b],data)==expect,"capture");
 CheckTest(held==(b==m),"click");
 CheckTest(leftSent==(desktop&&b!=4)&&desktopDown==before+(leftSent?1:0),"left down");
 if(leftSent)CheckTest(Route(msg[b],data)&&desktopDown==before+1,"repeat");
 CheckTest(Route(522,120<<16)==(m!=0&&(b==m||block)),"wheel");
 CheckTest(Route(526,120<<16)==(block&&m!=0),"horizontal");
 CheckTest(Route(msg[b]+1,data)==expect&&!held&&captured==0&&!leftSent&&desktopUp==desktopDown,"release");
 }
 }
 mode=1;exclusive=true;canEscape=true;desktopButton=5;
 CheckTest(Route(516,0)&&leftSent&&Route(523,1<<16)&&held,"overlap");
 CheckTest(Route(517,0)&&!leftSent&&held&&Route(524,1<<16)&&!held,"overlap up");
 CheckTest(Route(516,0)&&leftSent,"cleanup start");
 EndLeft();CheckTest(!leftSent&&desktopUp==desktopDown,"cleanup");captured=0;
 Console.WriteLine("PASS desktop assignment, collisions, native left, remapped down/up, overlap and cleanup");
 canEscape=false;mode=4;exclusive=false;CheckTest(!Route(513,0),"no escape");
 exclusive=true;CheckTest(!Route(516,0)&&!Route(522,120<<16),"no lockout");
 canEscape=true;mode=1;exclusive=false;CheckTest(Route(523,1<<16)&&Route(523,2<<16)&&Route(524,2<<16)&&held&&Route(524,1<<16)&&!held,"chord");
 link.Write(0,Environment.TickCount-5000);CheckTest(!Route(523,1<<16),"stale driver");
 for(int i=0;i<6;i++)CheckTest(Hit(225+(i%3)*374,318+119*(i/3))==i,"card");
 for(int i=0;i<=35;i++)CheckTest(SpeedAt(62+1076*i/35f)==25+i*5,"slider");
 mode=1;hook=new IntPtr(1);backupKey="Right Ctrl";path="docs/dashboard.";Draw(true);
for(int i=0;i<2;i++)CheckTest(Hit(720+i*290,65)==10+i,"nav");
SelectPanel(11);exclusive=false;CheckTest(Hit(135,480)<0&&!SpeedHit(320,600),"hidden");path="docs/off.";Draw(true);
exclusive=true;desktopButton=4;CheckTest(Hit(140,480)==34&&Hit(130,315)<0&&Hit(1090,180)==21,"desktop");path="docs/windows.";Draw(true);
CheckTest(Hit(1070,65)==11&&Hit(130,315)==-1,"no keyboard controls");
for(int v=1;v<=5;v++){
 mode=v;
 for(int i=0;i<5;i++)CheckTest(Hit(225+i%3*374,318+i/3*119)==(v==i+1?-1:31+i),"conflict grid");
}
CheckTest(Hit(1090,180)==21&&Hit(935,165)==20,"toggle");
canEscape=false;CheckTest(Hit(1090,180)<0,"emergency guard");
SelectPanel(40);CheckTest(picking&&!SpeedHit(540,600),"key picker");
for(int j=0;j<25;j++)CheckTest(Hit(140+j%5*224,202+j/5*102)==50+j,"key target");
canEscape=true;path="docs/keys.";Draw(true);
SelectPanel(43);CheckTest(!picking&&Hit(811,730)==40&&Hit(1033,730)==41,"backup on");
backupKey="";CheckTest(Hit(811,730)==-1&&Hit(1033,730)==42,"backup off");page=0;mode=1;canEscape=true;path="docs/no-key.";Draw(true);
FreeFrame();CheckTest(frame==null,"frame freed");
// Simulate a live texture without opening a headset or allocating a GPU device.
gpu=(PanelTexture)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(PanelTexture));
var original=gpu;
frame=new System.Drawing.Bitmap(2,2);
panelOpen=true;dirty=false;
UpdatePanelVisibility(false,10);
UpdatePanelVisibility(false,8009);
CheckTest(frame!=null && gpu==original,"brief hide");
UpdatePanelVisibility(true,8009);
CheckTest(dropAt==0 && !dirty,"brief resume");
UpdatePanelVisibility(false,9000);
UpdatePanelVisibility(false,17000);
CheckTest(frame==null && gpu==original && fonts.Count==0,"release CPU frame only");
UpdatePanelVisibility(true,18000);
CheckTest(gpu==original && lastVisual==null && dirty,"redraw on retained texture");
DropTexture();CheckTest(gpu==null,"session end");
Console.WriteLine("PASS brief hide, long hide, texture reuse and shutdown");
dispatcher=new System.Windows.Forms.Control();dispatcher.CreateControl();
link.Write(0,Environment.TickCount);mode=1;desktopButton=5;exclusive=true;canEscape=true;
string edges="";
emitLeft=delegate(bool d){edges+=d?"D":"U";return true;};
sendLeft=QueueLeft;
CheckTest(Route(516,0)&&edges=="","wait until hook returns");
System.Windows.Forms.Application.DoEvents();CheckTest(edges=="D"&&deliveredLeft,"drag start");
CheckTest(Route(517,0)&&edges=="D","defer release");
System.Windows.Forms.Application.DoEvents();CheckTest(edges=="DU"&&!deliveredLeft,"drag end");
Route(516,0);Route(517,0);Route(516,0);Route(517,0);
System.Windows.Forms.Application.DoEvents();CheckTest(edges=="DUDUDU","double click");
Route(516,0);Route(517,0);CancelLeft();System.Windows.Forms.Application.DoEvents();
CheckTest(edges=="DUDUDU","cancel queued input");
Route(516,0);System.Windows.Forms.Application.DoEvents();CancelLeft();CheckTest(edges=="DUDUDUDU","emergency release");
dispatcher.Dispose();Console.WriteLine("PASS deferred click, drag, double click and emergency cancellation");
Console.WriteLine("PASS tabs, hidden controls, collision guard, key picker, switch");
 Console.WriteLine("PASS five buttons, Off, wheel, full capture, fallback, chord, stale driver, cards and sensitivity");
 }}}
class TestEntry{[STAThread]static void Main(){VRMouse.TestAll();}}







