using System;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
partial class VRMouse {
 static void CheckTest(bool ok,string what){if(!ok)throw new Exception(what);}
 public static void TestAll(){
 using(var f=MemoryMappedFile.CreateNew(null,36))
 using(link=f.CreateViewAccessor()){
 vr=Process.GetCurrentProcess();link.Write(4,vr.Id);link.Write(8,0x564D0004);link.Write(0,Environment.TickCount);link.Write(24,1);
 int[] msg={0,523,523,519,513,516};
 int desktopDown=0,desktopUp=0;
 sendLeft=delegate(bool down){if(down)desktopDown++;else desktopUp++;return true;};
 // Keep the dashboard transport isolated even when legacy routing tests run.
 int requests=0;
 DashboardToggle.TestRequest=delegate{requests++;};
 const int forward=2<<16;
 canEscape=true;exclusive=false;mode=0;
 dashboardButton=DashboardSelection(0,Valve.VR.EVRSettingsError.UnsetSettingHasNoDefault);
 CheckTest(DashboardSelection(0,0)==0&&DashboardSelection(6,0)==0&&DashboardSelection(3,0)==3,"saved dashboard selection");
 CheckTest(dashboardButton==2,"default dashboard Forward");
 CheckTest(Route(523,forward)&&requests==0&&!held&&!leftSent,"dashboard with VR click off");
 CheckTest(Route(523,forward)&&requests==0,"no repeat while pressed");
 CheckTest(Route(524,forward)&&requests==1&&captured==0,"toggle on release");
 CheckTest(Route(523,forward)&&Route(524,forward)&&requests==2,"second press");
 emergency=true;
 CheckTest(!Route(523,forward)&&!Route(524,forward)&&requests==2,"emergency bypass");
 emergency=false;
 mode=2;
 CheckTest(Route(523,forward)&&held&&Route(524,forward)&&!held&&requests==2,"VR click wins");
 mode=1;exclusive=true;desktopButton=2;
 CheckTest(Route(523,forward)&&leftSent&&Route(524,forward)&&!leftSent&&requests==2,"desktop click wins");
 exclusive=false;
 CheckTest(Route(523,1<<16)&&held&&Route(523,forward)&&Route(524,forward)&&held&&requests==3,"inactive desktop binding and VR chord");
 CheckTest(Route(524,1<<16)&&!held&&captured==0,"chord cleanup");
 mode=0;dashboardButton=3;
 CheckTest(!Route(523,forward)&&Route(519,0)&&Route(520,0)&&requests==4,"rebind to middle");
 dashboardButton=0;
 CheckTest(!Route(519,0)&&!Route(523,forward)&&requests==4,"dashboard off");
 CheckTest(desktopDown==1&&desktopUp==1,"only desktop conflict emits Windows click");
 Console.WriteLine("PASS dashboard routing, repeat suppression, conflicts, chord and emergency bypass");
 link.Write(0,Environment.TickCount);
 // Exercise every legal pair, including either action alone and both Off.
 exclusive=true;canEscape=true;
 for(mode=0;mode<=5;mode++)for(dashboardButton=0;dashboardButton<=5;dashboardButton++){
 if(mode!=0&&mode==dashboardButton)continue;
 bool active=mode!=0||dashboardButton!=0;
 CheckTest(BlockAvailable==active,"Block All availability");
 for(int candidate=1;candidate<=5;candidate++){
 bool reserved=candidate==mode||candidate==dashboardButton;
 CheckTest(DesktopReserved(candidate)==reserved,"reserved mouse action");
 desktopButton=DistinctButton(mode,candidate);
 CheckTest(desktopButton>=1&&desktopButton<=5&&desktopButton!=mode&&desktopButton!=dashboardButton,"Windows click preserved");
 if(!reserved)CheckTest(desktopButton==candidate,"retain valid Windows click");
 int windows=desktopDown,toggles=requests;
 for(int b=1;b<=5;b++){
 int data=b<=2?b<<16:0;
 bool capture=active&&!(b==4&&desktopButton==4);
 CheckTest(Route(msg[b],data)==capture&&held==(b==mode),"Block All down");
 CheckTest(leftSent==(active&&b==desktopButton&&b!=4),"only reserved Windows click");
 CheckTest(Route(msg[b]+1,data)==capture&&!held&&!leftSent&&captured==0,"Block All up");
 }
 CheckTest(requests-toggles==(dashboardButton==0?0:1),"one dashboard toggle");
 CheckTest(desktopDown-windows==(active&&desktopButton!=4?1:0)&&desktopDown==desktopUp,"balanced Windows click");
 }
 }
 dashboardButton=0;
 Console.WriteLine("PASS Block All with VR click, dashboard, both and neither");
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
 mode=1;hook=new IntPtr(1);backupKey="Right Ctrl";dashboardBackupKey="Home";path="docs/dashboard.";Draw(true);
CheckTest(Hit(490,60)==12,"dashboard tab");SelectPanel(12);
dashboardButton=2;exclusive=false;canEscape=true;
CheckTest(Hit(130,315)==-1&&Hit(510,315)==81&&Hit(910,450)==85&&!SpeedHit(320,600),"dashboard cards");
path="docs/toggle.";Draw(true);
CheckTest(Hit(811,730)==40&&Hit(1033,730)==41,"dashboard Home enabled");
SelectPanel(40);CheckTest(picking,"dashboard picker");CheckTest(Hit(140,406)==-1&&Hit(364,304)==56,"dashboard reserves Right Ctrl and allows Home");path="docs/dashboard-keys.";Draw(true);
SelectPanel(43);dashboardBackupKey="";
CheckTest(Hit(811,730)<0&&Hit(1033,730)==42,"Home off with Right Ctrl enabled");
SelectPanel(10);CheckTest(Hit(811,730)==40&&Hit(1033,730)==41,"Right Ctrl independent");
dashboardBackupKey="Home";backupKey="";
SelectPanel(12);CheckTest(Hit(811,730)==40&&Hit(1033,730)==41,"Home independent");
backupKey="Right Ctrl";
exclusive=true;desktopButton=2;
CheckTest(DashboardConflict()&&Hit(510,315)==-1,"reserved desktop button");
exclusive=false;desktopButton=4;dashboardButton=0;
Console.WriteLine("PASS dashboard tab, reserved buttons, Forward and Off");
for(int i=0;i<2;i++)CheckTest(Hit(720+i*290,65)==10+i,"nav");
SelectPanel(11);exclusive=false;CheckTest(Hit(135,480)<0&&!SpeedHit(320,600),"hidden");path="docs/off.";Draw(true);
exclusive=true;desktopButton=4;CheckTest(Hit(140,480)==34&&Hit(130,315)<0&&Hit(1090,180)==21,"desktop");path="docs/windows.";Draw(true);
CheckTest(Hit(1070,65)==11&&Hit(130,315)==-1,"no keyboard controls");
CheckTest(Hit(811,730)<0&&Hit(1033,730)<0,"no desktop keyboard controls");
dashboardButton=2;
for(mode=0;mode<=1;mode++){
 CheckTest(Hit(1090,180)==21&&Hit(510,315)<0&&Hit(140,480)==34,"dashboard reserves Forward");
 CheckTest(Hit(130,315)==(mode==0?31:-1),"VR click reserves Rear only when active");
 path=mode==0?"docs/windows-dashboard.":"docs/windows-both.";Draw(true);
}
mode=0;dashboardButton=0;
CheckTest(Hit(1090,180)<0,"keyboard backups alone cannot enable Block All");
for(int v=1;v<=5;v++){
 mode=v;
 for(int i=0;i<5;i++)CheckTest(Hit(225+i%3*374,318+i/3*119)==(v==i+1?-1:31+i),"conflict grid");
}
CheckTest(Hit(1090,180)==21&&Hit(935,165)==20,"toggle");
canEscape=false;CheckTest(Hit(1090,180)<0,"emergency guard");
SelectPanel(10);mode=1;canEscape=true;SelectPanel(40);CheckTest(picking&&!SpeedHit(540,600),"key picker");
for(int j=0;j<25;j++)CheckTest(Hit(140+j%5*224,202+j/5*102)==(keys[j]==36?-1:50+j),"VR click picker reserves Home");
canEscape=true;path="docs/keys.";Draw(true);
SelectPanel(43);CheckTest(!picking&&Hit(811,730)==40&&Hit(1033,730)==41,"backup on");
backupKey="";CheckTest(Hit(811,730)==-1&&Hit(1033,730)==42,"backup off");page=0;mode=1;canEscape=true;path="docs/no-key.";Draw(true);
var visual=Visual();
CheckTest(visual.Matches(Visual()),"stable render state");
dashboardBackupKey="End";CheckTest(!visual.Matches(Visual()),"key invalidates render");
dashboardBackupKey="Home";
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
for(int i=0;i<MaxEdges;i++)CheckTest(QueueLeft(i%2==0),"queue capacity");
CheckTest(!QueueLeft(true)&&emergency&&edgeCount==MaxEdges,"bounded overflow");
CancelLeft();System.Windows.Forms.Application.DoEvents();
CheckTest(edgeCount==0&&!posted&&edges=="DUDUDUDU","overflow cancellation");
emergency=false;
Console.WriteLine("PASS bounded deferred mouse queue");
dispatcher.Dispose();Console.WriteLine("PASS deferred click, drag, double click and emergency cancellation");
Console.WriteLine("PASS tabs, hidden controls, collision guard, key picker, switch");
 Console.WriteLine("PASS five buttons, Off, wheel, full capture, fallback, chord, stale driver, cards and sensitivity");
 }}}
class TestEntry{[STAThread]static int Main(){try{VRMouse.TestIcon();VRMouse.TestDashboardKeys();VRMouse.TestAll();VRMouse.TestQuick();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}}
