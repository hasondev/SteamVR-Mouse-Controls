using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("SteamVR Mouse Controls Setup")]
[assembly: AssemblyProduct("SteamVR Mouse Controls")]
[assembly: AssemblyVersion("1.0.3.0")]
[assembly: AssemblyInformationalVersion("1.0.3")]
namespace VRMouseSetup {
 internal enum SetupState { Fresh, Previous, Current, Saved }
 internal enum SetupAction { Install, Repair, Reinstall, Clean, Uninstall }
 class Paths {
    public string[] config {get;set;}
    public string[] runtime {get;set;}
    public string[] external_drivers {get;set;}
 }
 class DriverInfo { public string name {get;set;} }
 class Installer {
    const string Marker=".vrmouse-install";
    const string Stamp="VR Mouse | per-user | v1";
    const string LocalSetup="VRMouseControls-Setup.exe";
    internal virtual string Entry {get{return @"Software\Microsoft\Windows\CurrentVersion\Uninstall\VRMouseControls";}}
    internal string Cached {get{return Path.Combine(Target,LocalSetup);}}
    internal string Command {get{return "\""+Cached+"\" /uninstall";}}
    internal virtual void UpdateListing(bool remove){
        var hive=Registry.CurrentUser;
        string oldVersion=null;
        using(var old=hive.OpenSubKey(Entry)){
            if(old!=null){
                if(!String.Equals(old.GetValue("UninstallString") as string,Command,StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Another app owns the Windows uninstall entry.");
                oldVersion=old.GetValue("DisplayVersion") as string;
            }else if(remove)return;
        }
        if(remove){hive.DeleteSubKey(Entry,false);return;}
        try{
            using(var k=hive.CreateSubKey(Entry)){
                k.SetValue("UninstallString",Command);
                k.SetValue("DisplayName","SteamVR Mouse Controls");
                k.SetValue("DisplayIcon","\""+Cached+"\",0");
                k.SetValue("InstallLocation",Target);
                k.SetValue("NoModify",1);
                k.SetValue("NoRepair",1);
                k.SetValue("DisplayVersion","1.0.3");
            }
        }catch{
            if(oldVersion==null)hive.DeleteSubKey(Entry,false);
            throw;
        }
    }
    readonly string registry;
    internal readonly string Target;
    internal readonly JavaScriptSerializer json=new JavaScriptSerializer();
    internal Installer(string local) {
        Target=Path.Combine(local,"Programs","VRMouse");
        registry=Path.Combine(local,"openvr","openvrpaths.vrpath");
    }
    internal bool Installed {
        get {string m=Path.Combine(Target,Marker);return File.Exists(m)&&File.ReadAllText(m)==Stamp;}
    }
    internal SetupState Detect(out string version){
        version=null;
        bool present=Directory.Exists(Target);
        if(File.Exists(Target)||(present&&((File.GetAttributes(Target)&FileAttributes.ReparsePoint)!=0||!Installed)))
            throw new IOException("Setup cannot verify the existing VR Mouse Controls folder.");
        string recorded=null;
        using(var key=Registry.CurrentUser.OpenSubKey(Entry)){
            if(key!=null){
                if(!String.Equals(key.GetValue("UninstallString") as string,Command,StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Another app owns the Windows uninstall entry.");
                recorded=key.GetValue("DisplayVersion") as string;
            }
        }
        if(!present)
            return Preferences.HasSaved(Read().config)?SetupState.Saved:SetupState.Fresh;
        // The owned Windows listing is authoritative. Older installations may
        // only have a cached setup. Read its metadata without executing it.
        if(String.IsNullOrWhiteSpace(recorded)&&File.Exists(Cached)){
            var info=FileVersionInfo.GetVersionInfo(Cached);
            if(info.ProductName=="SteamVR Mouse Controls")recorded=info.ProductVersion;
        }
        if(String.IsNullOrWhiteSpace(recorded))return SetupState.Previous;
        Version parsed;
        if(!Version.TryParse(recorded,out parsed)||parsed.Build<0)
            throw new IOException("Setup cannot verify the installed version.");
        version=parsed.ToString(3);
        if(parsed>typeof(Installer).Assembly.GetName().Version)
            throw new IOException("A newer version is installed. Use its installer to make changes.");
        return version=="1.0.3"?SetupState.Current:SetupState.Previous;
    }
    internal Paths Read(){
        if(!File.Exists(registry))throw new IOException("Install SteamVR and run it once, then exit it before continuing.");
        var p=json.Deserialize<Paths>(File.ReadAllText(registry));
        if(p==null||p.runtime==null||p.runtime.Length==0)throw new IOException("SteamVR has no registered runtime. Start SteamVR once and close it.");
        if(p.external_drivers==null)p.external_drivers=new string[0];
        return p;
    }
    static bool Same(string a,string b){return String.Equals(Path.GetFullPath(a).TrimEnd('\\'),Path.GetFullPath(b).TrimEnd('\\'),StringComparison.OrdinalIgnoreCase);}
    internal virtual void CheckClosed(){
        foreach(string n in new[]{"vrserver","vrmonitor","vrstartup","VRMouse"}){
            var group=Process.GetProcessesByName(n);
            try{foreach(var proc in group){
                if(!proc.HasExited)throw new IOException("Exit SteamVR and VR Mouse, then try again. Setup will not close your apps.");
            }}finally{foreach(var proc in group)proc.Dispose();}
        }
    }
    internal virtual void Register(string tool,bool add){
        var pi=new ProcessStartInfo(tool,(add?"adddriver ":"removedriver ")+"\""+Target+"\""){
            WorkingDirectory=Path.GetDirectoryName(tool),UseShellExecute=false,CreateNoWindow=true
        };
        using(var p=Process.Start(pi)){
            p.WaitForExit();
            if(p.ExitCode!=0)throw new IOException("SteamVR registration failed. Check SteamVR and retry.");
        }
    }
    internal bool Registered(){return Read().external_drivers.Any(x=>Same(x,Target));}
    static void Extract(string stage){
        using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream("bundle"))
        using(var zip=new ZipArchive(data,ZipArchiveMode.Read)){
            foreach(var entry in zip.Entries){
                string file=Path.GetFullPath(Path.Combine(stage,entry.FullName));
                if(!file.StartsWith(stage+"\\",StringComparison.OrdinalIgnoreCase)||entry.FullName.Contains(":"))throw new InvalidDataException();
                if(String.IsNullOrEmpty(entry.Name))continue;
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                using(var src=entry.Open())using(var dst=new FileStream(file,FileMode.CreateNew,FileAccess.Write))src.CopyTo(dst);
            }
        }
        foreach(string f in new[]{"driver.vrdrivermanifest",@"bin\win64\driver_vrmouse.dll",@"bin\win64\VRMouse.exe",@"bin\win64\openvr_api.dll",@"resources\settings\settingsschema.vrsettings",@"resources\input\vrmouse_hmd_profile.json",@"resources\input\vrcompositor_bindings_vrmouse_hmd.json"})
            if(!File.Exists(Path.Combine(stage,f)))throw new InvalidDataException("Incomplete bundle.");
        File.WriteAllText(Path.Combine(stage,Marker),Stamp);
        File.Copy(Assembly.GetExecutingAssembly().Location,Path.Combine(stage,LocalSetup));
    }
    // Remove only our embedded files, never recurse through user-provided folders.
    static void Clean(string folder){
        try{
            using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream("bundle"))
            using(var z=new ZipArchive(data,ZipArchiveMode.Read)){
                var dirs=new HashSet<string>();
                foreach(var e in z.Entries){
                    if(String.IsNullOrEmpty(e.Name))continue;
                    var path=Path.GetFullPath(Path.Combine(folder,e.FullName));
                    if(!path.StartsWith(folder+"\\",StringComparison.OrdinalIgnoreCase))continue;
                    var dir=Path.GetDirectoryName(path);
                    bool safe=true;
                    while(!Same(dir,folder)){
                        if(Directory.Exists(dir)&&(File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0){safe=false;break;}
                        dirs.Add(dir);dir=Path.GetDirectoryName(dir);
                    }
                    if(safe&&File.Exists(path))File.Delete(path);
                }
                foreach(var dir in dirs.OrderByDescending(x=>x.Length))if(Directory.Exists(dir)&&!Directory.EnumerateFileSystemEntries(dir).Any())Directory.Delete(dir);
            }
            File.Delete(Path.Combine(folder,LocalSetup));
            File.Delete(Path.Combine(folder,Marker));
            if(!Directory.EnumerateFileSystemEntries(folder).Any())Directory.Delete(folder);
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    internal string Perform(SetupAction action,bool removePreferences=false){
        string version;
        var state=Detect(out version);
        bool installed=state==SetupState.Previous||state==SetupState.Current;
        // A stale fresh-install screen must never silently reset newly saved settings.
        bool valid=
            (action==SetupAction.Install&&
                ((state==SetupState.Fresh&&!removePreferences)||(state==SetupState.Saved&&removePreferences)))||
            (action==SetupAction.Repair&&state==SetupState.Current&&!removePreferences)||
            (action==SetupAction.Reinstall&&state!=SetupState.Fresh&&!removePreferences)||
            (action==SetupAction.Clean&&installed&&!removePreferences)||
            (action==SetupAction.Uninstall&&installed);
        if(!valid)throw new IOException("This action is unavailable for the current installation. Reopen setup and check the available options.");
        return Execute(action,removePreferences);
    }
    // Compatibility entry points used by the isolated upgrade tests.
    internal string Run(bool remove){return Execute(remove?SetupAction.Uninstall:SetupAction.Install,false);}
    internal string RunClean(){return Execute(SetupAction.Clean,false);}
    string Execute(SetupAction action,bool removePreferences){
        bool remove=action==SetupAction.Uninstall;
        bool clean=action==SetupAction.Clean||removePreferences;
        bool refresh=action==SetupAction.Reinstall||action==SetupAction.Clean;
        CheckClosed();
        var p=Read();
        var tool=Path.Combine(p.runtime[0],"bin","win64","vrpathreg.exe");
        if(!File.Exists(tool))throw new IOException("SteamVR's vrpathreg.exe was not found. Check the SteamVR installation.");
        if(Directory.Exists(Target)&&((File.GetAttributes(Target)&FileAttributes.ReparsePoint)!=0||!Installed))
            throw new IOException("Another folder already exists at "+Target+". No files were changed.");
        if(remove&&!Installed)throw new IOException("No installation from this setup was found.");
        if(!remove)foreach(var d in p.external_drivers){
            if(Same(d,Target))continue;
            string f=Path.Combine(d,"driver.vrdrivermanifest");
            if(!File.Exists(f))continue;
            var driver=json.Deserialize<DriverInfo>(File.ReadAllText(f));
            if(driver!=null&&new[]{"keyboard_nav","vrmouse"}.Contains(driver.name,StringComparer.OrdinalIgnoreCase))
                throw new IOException("Another headset navigation driver is registered at "+d+". Remove its registration with its own uninstaller first. No files were changed.");
        }
        using(var preferences=clean?Preferences.Prepare(p.config):null){
        bool was=Registered();
        string backup=Target+".previous-"+Guid.NewGuid().ToString("N");
        string stage=Target+".stage-"+Guid.NewGuid().ToString("N");
        bool moved=false,added=false;
        try{
            if(!remove){Directory.CreateDirectory(stage);Extract(stage);}
            CheckClosed();
            if((remove||refresh)&&was){
                Register(tool,false);
                if(Registered())throw new IOException("SteamVR did not remove the previous driver registration.");
            }
            if(Installed){Directory.Move(Target,backup);moved=true;}
            if(!remove){Directory.Move(stage,Target);added=true;if(!was||refresh)Register(tool,true);}
            if(Registered()==remove)throw new IOException("SteamVR did not confirm the driver registration.");
            if(preferences!=null){CheckClosed();preferences.Apply();}
            UpdateListing(remove);
        }catch(Exception original){
            string recovery=null;
            if(preferences!=null){
                try{preferences.Rollback();}
                catch(Exception problem){recovery=problem.Message;}
            }
            try{
                if(!was&&Registered())Register(tool,false);
                if(added)Directory.Move(Target,stage);
                if(moved)Directory.Move(backup,Target);
                if(was&&!Registered())Register(tool,true);
            }catch(Exception ex){throw new IOException(original.Message+" Rollback needs attention. Check "+Target+" and "+backup+". "+ex.Message+" "+recovery);}
            if(recovery!=null)throw new IOException(original.Message+" "+recovery,original);
            throw;
        }finally{if(Directory.Exists(stage))Clean(stage);}
        if(moved)Clean(backup);
        string message=remove?"SteamVR Mouse Controls was uninstalled.":
            action==SetupAction.Repair?"SteamVR Mouse Controls was repaired.":
            action==SetupAction.Reinstall?"SteamVR Mouse Controls was reinstalled.":
            "SteamVR Mouse Controls was installed.";
        if(clean)message+=remove?"\nVR Mouse Controls preferences were removed.":"\nVR Mouse Controls preferences were reset to defaults.";
        else if(remove||action==SetupAction.Repair||action==SetupAction.Reinstall)
            message+="\nYour saved preferences were kept.";
        if(!remove)message+="\nStart SteamVR and open Settings > VR Mouse Controls. Press Ctrl + Alt + M to release the mouse.";
        return message+(Directory.Exists(backup)?"\nRemaining files were kept in "+backup:"");
    }
 }
 }
 partial class Window:Form {
    // Run removal outside the driver folder so Windows can release the installed executable.
    internal static string StageRemoval(){
        string temp=Path.Combine(Path.GetTempPath(),"VRMouse-Remove-"+Guid.NewGuid().ToString("N")+".exe");
        File.Copy(Assembly.GetExecutingAssembly().Location,temp);
        return temp;
    }
    // The running worker is locked. Give Windows PowerShell only this launch's
    // exact path and PID, never a wildcard or user-supplied command text.
    internal static Process CleanupAfterExit(string file,int pid){
        Guid id;
        const string prefix="VRMouse-Remove-";
        var name=Path.GetFileNameWithoutExtension(file);
        if(pid<=0 || !name.StartsWith(prefix,StringComparison.Ordinal) ||
           !Guid.TryParseExact(name.Substring(prefix.Length),"N",out id) ||
           !String.Equals(file,Path.Combine(Path.GetTempPath(),prefix+id.ToString("N")+".exe"),StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Unexpected removal worker.");
        const string script=
          "$ErrorActionPreference='Stop'; "+
          "$worker=Get-Process -Id ([int]$env:VRM_WORKER_PID) -ErrorAction SilentlyContinue; "+
          "if($worker -and $worker.Path -eq $env:VRM_WORKER_PATH){$worker.WaitForExit()}; "+
          "for($i=0;$i -lt 40;$i++){try{"+
          "if(!(Test-Path -LiteralPath $env:VRM_WORKER_PATH)){exit 0}; "+
          "Remove-Item -LiteralPath $env:VRM_WORKER_PATH -ErrorAction Stop; exit 0"+
          "}catch{Start-Sleep -Milliseconds 250}}; exit 1";
        var ps=Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe");
        var pi=new ProcessStartInfo(ps,"-NoLogo -NoProfile -NonInteractive -Command \""+script+"\""){
            UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Environment.SystemDirectory
        };
        pi.EnvironmentVariables["VRM_WORKER_PATH"]=file;
        pi.EnvironmentVariables["VRM_WORKER_PID"]=pid.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return Process.Start(pi);
    }
    static void StartRemoval(){
        string temp=StageRemoval();
        Process worker=null;
        try{
            using(var self=Process.GetCurrentProcess())
                worker=Process.Start(new ProcessStartInfo(temp,"/confirm-remove "+self.Id){
                    UseShellExecute=false,WorkingDirectory=Path.GetTempPath()
                });
            using(CleanupAfterExit(temp,worker.Id)){}
        }finally{
            if(worker==null)File.Delete(temp);
            else worker.Dispose();
        }
    }
    [STAThread] static void Main(string[] args){
        Application.EnableVisualStyles();
        var engine=new Installer(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        if(args.Length==1&&args[0]=="/uninstall"){
            try{
                engine.CheckClosed();
                if(!engine.Installed)throw new IOException("SteamVR Mouse Controls is not installed for this account.");
                StartRemoval();
            }catch(Exception ex){MessageBox.Show(ex.Message,"SteamVR Mouse Controls");}
            return;
        }
        bool removal=args.Length==2&&args[0]=="/confirm-remove";
        if(removal){
            int pid;
            if(!Int32.TryParse(args[1],out pid))return;
            try{using(var parent=Process.GetProcessById(pid))parent.WaitForExit(5000);}
            catch(ArgumentException){}
        }
        bool first;
        using(var gate=new Mutex(true,@"Local\VRMouse.Setup",out first)){
            if(!first)return;
            try{
                if(removal)Window.ConfirmRemoval(null,engine);
                else Application.Run(new Window(engine));
            }
            catch(Exception ex){MessageBox.Show(ex.Message,"SteamVR Mouse Controls Setup");}
        }
    }
 }
}





