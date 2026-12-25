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

[assembly: AssemblyTitle("Steam VR Mouse Controls Setup")]
[assembly: AssemblyProduct("Steam VR Mouse Controls")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
namespace VRMouseSetup {
 class Paths {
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
                k.SetValue("DisplayName","Steam VR Mouse Controls");
                k.SetValue("DisplayIcon","\""+Cached+"\",0");
                k.SetValue("InstallLocation",Target);
                k.SetValue("NoModify",1);
                k.SetValue("NoRepair",1);
                k.SetValue("DisplayVersion","1.0.0");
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
            foreach(var proc in Process.GetProcessesByName(n))using(proc){
                if(!proc.HasExited)throw new IOException("Exit SteamVR and VR Mouse, then try again. Setup will not close your apps.");
            }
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
        foreach(string f in new[]{"driver.vrdrivermanifest",@"bin\win64\driver_vrmouse.dll",@"bin\win64\VRMouse.exe",@"bin\win64\openvr_api.dll",@"resources\settings\settingsschema.vrsettings"})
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
    internal string Run(bool remove){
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
        bool was=Registered();
        string backup=Target+".previous-"+Guid.NewGuid().ToString("N");
        string stage=Target+".stage-"+Guid.NewGuid().ToString("N");
        bool moved=false,added=false;
        try{
            if(!remove){Directory.CreateDirectory(stage);Extract(stage);}
            CheckClosed();
            if(remove&&was)Register(tool,false);
            if(Installed){Directory.Move(Target,backup);moved=true;}
            if(!remove){Directory.Move(stage,Target);added=true;if(!was)Register(tool,true);}
            if(Registered()==remove)throw new IOException("SteamVR did not confirm the driver registration.");
            UpdateListing(remove);
        }catch(Exception original){
            try{
                if(!was&&Registered())Register(tool,false);
                if(added)Directory.Move(Target,stage);
                if(moved)Directory.Move(backup,Target);
                if(was&&!Registered())Register(tool,true);
            }catch(Exception ex){throw new IOException(original.Message+" Rollback needs attention. Check "+Target+" and "+backup+". "+ex.Message);}
            throw;
        }finally{if(Directory.Exists(stage))Clean(stage);}
        if(moved)Clean(backup);
        string message=remove?"VR Mouse was removed. Your saved SteamVR preferences were kept.":"Installed. Start SteamVR and open Settings > VR Mouse Controls. Press Ctrl + Alt + M to release the mouse.";
        return message+(Directory.Exists(backup)?"\nRemaining files were kept in "+backup:"");
    }
 }
 class Window:Form {
    Installer setup;
    Button install,remove;
    Label AddText(string text,int y,int h,float pt,Color color,FontStyle style=FontStyle.Regular){
        var l=new Label{Text=text,Location=new Point(30,y),Size=new Size(484,h),ForeColor=color,Font=new Font("Segoe UI",pt,style)};
        Controls.Add(l);return l;
    }
    Button ActionButton(string label,int left,bool primary){
        var b=new Button{Text=label,Location=new Point(left,325),Size=new Size(149,44),FlatStyle=FlatStyle.Flat,BackColor=primary?Color.FromArgb(100,201,255):Color.FromArgb(32,34,40),ForeColor=primary?BackColor:Color.White,Font=new Font("Segoe UI",10,FontStyle.Bold)};
        b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
    }
    internal Window(Installer engine){
        setup=engine;Text="Steam VR Mouse Controls Setup";StartPosition=FormStartPosition.CenterScreen;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;ClientSize=new Size(544,437);
        BackColor=Color.FromArgb(8,9,11);
        AddText("STEAMVR     /     WINDOWS x64     /     v1.0.0",26,25,10,Color.FromArgb(100,201,255),FontStyle.Bold);
        AddText("Steam VR Mouse Controls",53,60,23,Color.White,FontStyle.Bold);
        AddText("Look to aim. Click to select. Hold and scroll to move a floating window closer or farther away.",121,62,12,Color.White);
        AddText("Exit SteamVR first. Install for this Windows account. To uninstall later, open Windows Settings > Apps > Installed apps and find Steam VR Mouse Controls.",194,64,10.5f,Color.LightSteelBlue);
        AddText("Both side buttons are reserved in VR by default.\nCtrl + Alt + M restores desktop controls.",261,56,10.5f,Color.White,FontStyle.Bold);
        install=ActionButton("Install",30,true);remove=ActionButton("Remove",197,false);
        var close=ActionButton("Close",364,false);CancelButton=close;
        close.Click+=(s,e)=>Close();install.Click+=(s,e)=>Go(false);remove.Click+=(s,e)=>Go(true);
        var help=new LinkLabel{Text="Readme and mouse compatibility",Location=new Point(30,388),Size=new Size(460,32),LinkColor=Color.FromArgb(100,201,255),Font=new Font("Segoe UI",10)};
        help.LinkClicked+=delegate{
           using(var pane=new Form{Text="Steam VR Mouse Controls   /   README",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(690,520)})
           using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("readme"))){
              pane.Controls.Add(new RichTextBox{Dock=DockStyle.Fill,ReadOnly=true,BackColor=BackColor,ForeColor=Color.White,Font=new Font("Segoe UI",11),Text=reader.ReadToEnd(),DetectUrls=false});
              pane.ShowDialog(this);
           }
        };
        Controls.Add(help);
        RefreshButtons();
    }
    void RefreshButtons(){install.Text=setup.Installed?"Repair / update":"Install";remove.Enabled=setup.Installed;}
    void Go(bool uninstall){
        if(uninstall&&MessageBox.Show(this,"Remove VR Mouse from this account?",Text,MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        try{UseWaitCursor=true;string message=setup.Run(uninstall);RefreshButtons();MessageBox.Show(this,message,Text);}
        catch(Exception ex){MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        finally{UseWaitCursor=false;}
    }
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
                if(!engine.Installed)throw new IOException("Steam VR Mouse Controls is not installed for this account.");
                StartRemoval();
            }catch(Exception ex){MessageBox.Show(ex.Message,"Steam VR Mouse Controls");}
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
                if(removal){
                    if(MessageBox.Show("Remove Steam VR Mouse Controls from this account? SteamVR preferences will be kept.","Steam VR Mouse Controls",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)
                        MessageBox.Show(engine.Run(true),"Steam VR Mouse Controls");
                }else Application.Run(new Window(engine));
            }
            catch(Exception ex){MessageBox.Show(ex.Message,"Steam VR Mouse Controls Setup");}
        }
    }
 }
}





