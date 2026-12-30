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
                (string)k.GetValue("DisplayVersion")!="1.0.3"||
                (string)k.GetValue("UninstallString")!="\""+Cached+"\" /uninstall"||
                !File.ReadAllBytes(Cached).SequenceEqual(File.ReadAllBytes(typeof(Sim).Assembly.Location))))
                throw new Exception("Invalid uninstall command or setup copy");
        }
    }
    public string reg;
    public bool fail,failListing;
    internal override void UpdateListing(bool remove){
        if(failListing)throw new IOException("Simulated listing failure");
        base.UpdateListing(remove);
    }
    string root;
    public Sim(string home):base(home){
        root=home;reg=Path.Combine(home,@"openvr\openvrpaths.vrpath");
        Directory.CreateDirectory(Path.GetDirectoryName(reg));
        Directory.CreateDirectory(Path.Combine(root,"config"));
        var bin=Directory.CreateDirectory(Path.Combine(home,@"bin\win64"));
        File.WriteAllText(Path.Combine(bin.FullName,"vrpathreg.exe"),"");
        Set("unrelated");
    }
    public void Set(params string[] names){
        var list=names.Select(n=>Path.Combine(root,n)).ToArray();
        File.WriteAllText(reg,json.Serialize(new Paths{runtime=new[]{root},config=new[]{Path.Combine(root,"config")},external_drivers=list}));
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
 static void State(Sim s,SetupState expected,string version=null){
    string detected;
    var actual=s.Detect(out detected);
    if(actual!=expected||(version!=null&&version!=detected))
        throw new Exception("Expected "+expected+" "+version+", got "+actual+" "+detected);
    string action=expected==SetupState.Previous?"Clean install":expected==SetupState.Current?"Repair":expected==SetupState.Saved?"Reinstall":"Install";
    using(var window=new Window(s)){
        var choices=window.Controls.OfType<System.Windows.Forms.RadioButton>().ToList();
        Test(choices.Single(c=>c.Checked).Text.Split('(')[0].Trim()==action);
        Test(choices.Count==(expected==SetupState.Current?3:expected==SetupState.Fresh?1:2));
        foreach(var choice in choices){
            choice.Checked=true;
            Test(window.Controls.OfType<System.Windows.Forms.Button>().Any(b=>b.Text==choice.Text.Split('(')[0].Trim()));
        }
    }
 }
 static void PreferencesTest(Sim s){
    var dir=Directory.CreateDirectory(s.Read().config[0]);
    var file=Path.Combine(dir.FullName,"steamvr.vrsettings");
    const string other=@"""steamvr"": { ""dashboard_button"": 8, ""text"": ""}, {"" }";
    const string saved=@"{"+other+@", ""driver_vrmouse"": {
       ""keyboard_enabled"":false, ""keyboard_click_key"":88, ""enable"":true,
       ""vrmouse_button"":5, ""dashboard_button"":3, ""hide_dashboard_icon"":true,
       ""dashboard_keyboard_enabled"":false, ""dashboard_keyboard_key"":42,
       ""scroll_sensitivity"":80.5, ""exclusive_mouse"":true, ""desktop_left_button"":2,
       ""blocked_by_safe_mode"":false, ""loadPriority"":123, ""future"":{""vrmouse_button"":9}
    }}";
    File.WriteAllText(file,saved,System.Text.Encoding.UTF8);
    var original=File.ReadAllBytes(file);
    Action preserved=()=>Test(original.SequenceEqual(File.ReadAllBytes(file)));
    Action resetKeys=()=>{
        var text=File.ReadAllText(file);
        Test(text.Contains(other));
        var data=s.json.Deserialize<Dictionary<string,Dictionary<string,object>>>(text)["driver_vrmouse"];
        Test(data.Count==4&&(bool)data["enable"]&&!(bool)data["blocked_by_safe_mode"]&&(int)data["loadPriority"]==123);
        Test((int)((Dictionary<string,object>)data["future"])["vrmouse_button"]==9);
    };
    Action reset=()=>{
        resetKeys();
        Test(s.Installed&&s.Registered());s.Listed(true);
    };
    State(s,SetupState.Current,"1.0.3");
    s.Set("unrelated"); // driver files present but registration missing
    File.Delete(Path.Combine(s.Target,@"bin\win64\VRMouse.exe"));
    s.Perform(SetupAction.Repair);
    Test(s.Registered()&&s.Read().external_drivers.Length==2);
    Test(File.Exists(Path.Combine(s.Target,@"bin\win64\VRMouse.exe")));
    s.Listed(true);preserved();
    s.failListing=true;
    try{s.Perform(SetupAction.Uninstall,true);throw new Exception("uninstall failure missed");}
    catch(IOException){}finally{s.failListing=false;}
    Test(s.Installed&&s.Registered());s.Listed(true);preserved();
    s.Perform(SetupAction.Uninstall);preserved();State(s,SetupState.Saved);
    s.Perform(SetupAction.Reinstall);preserved();State(s,SetupState.Current,"1.0.3");
    s.Perform(SetupAction.Uninstall,true);resetKeys();State(s,SetupState.Fresh);
    Test(!s.Installed&&!s.Registered());s.Listed(false);
    File.WriteAllBytes(file,original);
    State(s,SetupState.Saved);
    try{s.Perform(SetupAction.Install);throw new Exception("reset without consent");}catch(IOException){}
    preserved();Test(!s.Installed&&!s.Registered());
    s.Perform(SetupAction.Install,true);reset();
    Action previous=()=>{
        File.WriteAllBytes(file,original);
        using(var key=Registry.CurrentUser.OpenSubKey(s.Entry,true))key.SetValue("DisplayVersion","1.0.2");
        State(s,SetupState.Previous,"1.0.2");
    };
    previous();s.Perform(SetupAction.Reinstall);preserved();s.Listed(true);
    previous();s.Perform(SetupAction.Clean);reset();
    previous();s.Perform(SetupAction.Uninstall);preserved();State(s,SetupState.Saved);
    s.Perform(SetupAction.Reinstall);preserved();
    s.Perform(SetupAction.Reinstall);preserved();
    Console.WriteLine("PASS registration repair, saved preferences, previous version actions, uninstall opt-in and rollback");
    s.failListing=true;
    try{s.Perform(SetupAction.Clean);throw new Exception("listing failure missed");}catch(IOException){}
    finally{s.failListing=false;}
    preserved();Test(s.Installed&&s.Registered());s.Listed(true);
    s.Perform(SetupAction.Clean);reset();
    s.Run(true);File.WriteAllBytes(file,original);
    s.RunClean();reset();
    using(var pending=Preferences.Prepare(s.Read().config)){
        File.WriteAllBytes(file,original);
        try{pending.Apply();throw new Exception("concurrent change missed");}catch(IOException){}
        preserved();
    }
    using(var pending=Preferences.Prepare(s.Read().config)){
        pending.Apply();reset();
        pending.Rollback();preserved();
    }
    File.Delete(file);
    s.RunClean();Test(!File.Exists(file));
    const string malformed="{\"driver_vrmouse\":{\"vrmouse_button\":3";
    File.WriteAllText(file,malformed);
    try{s.RunClean();throw new Exception("accepted invalid config");}
    catch(InvalidDataException){}catch(IOException){}
    Test(File.ReadAllText(file)==malformed&&s.Installed&&s.Registered());
    s.Run(false);Test(File.ReadAllText(file)==malformed);
    File.Delete(file);
    Console.WriteLine("PASS preserving and clean update/reinstall, uninstall preservation, selective reset, rollback and malformed settings");
 }
 [STAThread] static void Main(){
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
    State(s,SetupState.Fresh);
    try{s.Perform(SetupAction.Repair);throw new Exception("accepted repair without install");}catch(IOException){}
    Test(!s.Installed&&!s.Registered());
    s.Perform(SetupAction.Install);Test(s.Installed&&s.Registered());
    s.Listed(true);
    PreferencesTest(s);
    foreach(var priorVersion in new[]{"1.0.0","1.0.1","1.0.2","1.0.3"}){
    using(var key=Registry.CurrentUser.OpenSubKey(s.Entry,true))
        key.SetValue("DisplayVersion",priorVersion);
    State(s,priorVersion=="1.0.3"?SetupState.Current:SetupState.Previous,priorVersion);
    File.WriteAllText(s.Cached,"previous installer");
    var priorDrivers=s.Read().external_drivers.OrderBy(x=>x).ToArray();
    s.Run(false);s.Listed(true);
    Test(s.Installed&&s.Registered()&&priorDrivers.SequenceEqual(s.Read().external_drivers.OrderBy(x=>x)));
    Console.WriteLine("PASS simulated v"+priorVersion+" upgrade, installer replacement and driver registration");}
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
