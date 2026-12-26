using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using VRMouseSetup;
using Microsoft.Win32;
class Sim : Installer {
    internal override string Entry {get{return @"Software\VRMouseTest-"+Path.GetFileName(root);}}
    internal void Listed(bool expected){
        using(var k=Registry.CurrentUser.OpenSubKey(Entry)){
            if(expected!=(k!=null))throw new Exception("Incorrect app listing");
            if(expected&&((string)k.GetValue("DisplayName")!="SteamVR Mouse Controls"||
                (string)k.GetValue("DisplayVersion")!="1.0.1"||
                (string)k.GetValue("UninstallString")!="\""+Cached+"\" /uninstall"||
                !File.ReadAllBytes(Cached).SequenceEqual(File.ReadAllBytes(typeof(Sim).Assembly.Location))))
                throw new Exception("Invalid uninstall command or setup copy");
        }
    }
    public string reg;
    public bool fail;
    string root;
    public Sim(string home):base(home){
        root=home;reg=Path.Combine(home,@"openvr\openvrpaths.vrpath");
        Directory.CreateDirectory(Path.GetDirectoryName(reg));
        var bin=Directory.CreateDirectory(Path.Combine(home,@"bin\win64"));
        File.WriteAllText(Path.Combine(bin.FullName,"vrpathreg.exe"),"");
        Set("unrelated");
    }
    public void Set(params string[] names){
        var list=names.Select(n=>Path.Combine(root,n)).ToArray();
        File.WriteAllText(reg,json.Serialize(new Paths{runtime=new[]{root},external_drivers=list}));
    }
    internal override void CheckClosed(){}
    internal override void Register(string tool,bool add){
        var p=Read();var l=p.external_drivers.ToList();
        if(add)l.Add(Target);else l.Remove(Target);
        p.external_drivers=l.ToArray();
        File.WriteAllText(reg,json.Serialize(p));
        if(add&&fail)throw new IOException("Simulated registration failure");
    }
}
class SetupTests {
 static void Test(bool ok){if(!ok)throw new Exception("check failed");}
 static void Main(){
    var root=Path.Combine(Path.GetTempPath(),"VR Mouse test "+Guid.NewGuid().ToString("N"));
    var s=new Sim(root);
    Console.WriteLine(root);
    s.fail=true;try{s.Run(false);throw new Exception("failure was missed");}catch(IOException){}
    Test(!s.Installed&&!s.Registered()&&!Directory.Exists(s.Target));
    s.fail=false;
    s.Listed(false);
    using(var k=Registry.CurrentUser.CreateSubKey(s.Entry))k.SetValue("UninstallString","unrelated");
    try{s.Run(false);throw new Exception("missed foreign uninstall command");}catch(IOException){}
    Test(!s.Installed&&!s.Registered());
    using(var k=Registry.CurrentUser.OpenSubKey(s.Entry))Test((string)k.GetValue("UninstallString")=="unrelated");
    Registry.CurrentUser.DeleteSubKey(s.Entry);
    Directory.CreateDirectory(Path.Combine(root,"old"));
    foreach(var key in new[]{"vrmouse","keyboard_nav"}){
        File.WriteAllText(Path.Combine(root,@"old\driver.vrdrivermanifest"),s.json.Serialize(new DriverInfo{name=key}));
        s.Set("unrelated","old");
        try{s.Run(false);throw new Exception("conflict missed");}catch(IOException){}
        Test(!s.Installed&&!s.Registered());
    }
    s.Set("unrelated");
    s.Run(false);Test(s.Installed&&s.Registered());
    s.Listed(true);
    // Simulate a registered v1.0.0 install in the disposable test account key.
    using(var key=Registry.CurrentUser.OpenSubKey(s.Entry,true))
        key.SetValue("DisplayVersion","1.0.0");
    File.WriteAllText(s.Cached,"previous installer");
    var priorDrivers=s.Read().external_drivers.OrderBy(x=>x).ToArray();
    s.Run(false);s.Listed(true);
    Test(s.Installed&&s.Registered()&&priorDrivers.SequenceEqual(s.Read().external_drivers.OrderBy(x=>x)));
    Console.WriteLine("PASS simulated v1.0.0 upgrade, installer replacement and driver registration");
    Registry.CurrentUser.DeleteSubKey(s.Entry);
    File.Delete(s.Cached); // simulate a beta 4 install
    File.Delete(Path.Combine(s.Target,@"bin\win64\VRMouse.exe"));
    s.Run(false);Test(File.Exists(Path.Combine(s.Target,@"bin\win64\VRMouse.exe")));
    Test(s.Read().external_drivers.Length==2);
    s.Listed(true);
    s.Run(false);s.Listed(true);
    string worker=Window.StageRemoval();
    Test(File.ReadAllBytes(worker).SequenceEqual(File.ReadAllBytes(s.Cached)));
    try{Window.CleanupAfterExit(s.Cached,1);throw new Exception("accepted installed setup");}
    catch(InvalidOperationException){}
    var neighbor=Window.StageRemoval();
    try{
        using(var locked=File.Open(worker,FileMode.Open,FileAccess.Read,FileShare.Read))
        using(var cleaner=Window.CleanupAfterExit(worker,System.Diagnostics.Process.GetCurrentProcess().Id)){
            System.Threading.Thread.Sleep(1000);
            Test(File.Exists(worker));
            locked.Dispose();
            Test(cleaner.WaitForExit(15000)&&cleaner.ExitCode==0);
        }
        Test(!File.Exists(worker)&&File.Exists(neighbor)&&File.Exists(s.Cached));
        Console.WriteLine("PASS locked worker cleanup, sibling preservation and path guard");
    }finally{File.Delete(neighbor);File.Delete(worker);}
    s.Run(true);Test(!s.Registered()&&!Directory.Exists(s.Target)&&s.Read().external_drivers.Length==1);
    s.Listed(false);
    s.Run(false);File.WriteAllText(Path.Combine(s.Target,"personal.txt"),"keep");
    s.Run(true);Test(Directory.GetFiles(root,"personal.txt",SearchOption.AllDirectories).Length==1);
    Console.WriteLine("PASS first install, conflict detection, repair, rollback, uninstall and preservation of unrelated files (mock SteamVR registration)");
 }
}
