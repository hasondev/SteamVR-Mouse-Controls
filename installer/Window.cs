using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VRMouseSetup {
 partial class Window {
    readonly Installer setup;
    readonly Icon setupIcon;
    readonly List<Font> fonts=new List<Font>();
    readonly Label version,notice;
    readonly List<Label> hints=new List<Label>();
    readonly SetupState state;
    SetupAction selected;
    readonly LinkLabel help;
    readonly SetupButton install,remove,cancel;
    readonly PictureBox logo;
    bool ready;
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd,int key,ref int value,int length);
    Font Face(float pt,FontStyle style=FontStyle.Regular){
        var font=new Font("Segoe UI",pt,style);fonts.Add(font);return font;
    }
    protected override void Dispose(bool disposing){
        base.Dispose(disposing);
        if(disposing){
            foreach(var f in fonts)f.Dispose();
            fonts.Clear();
            if(setupIcon!=null)setupIcon.Dispose();
            if(logo!=null&&logo.Image!=null)logo.Image.Dispose();
        }
    }
    T Place<T>(T c,int x,int y,int w,int h) where T:Control {
        c.SetBounds(x,y,w,h);
        c.TabIndex=Controls.Count;
        Controls.Add(c);
        return c;
    }
    internal Window(Installer engine){
        setup=engine;
        SuspendLayout();
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;
        Text="SteamVR Mouse Controls Setup";
        setupIcon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if(setupIcon!=null)Icon=setupIcon;
        FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false;MinimizeBox=false;StartPosition=FormStartPosition.CenterScreen;
        string detected;
        state=setup.Detect(out detected);
        bool installed=state==SetupState.Previous||state==SetupState.Current;
        int count=state==SetupState.Current?3:state==SetupState.Fresh?1:2;
        int bottom=254+count*62;
        ClientSize=new Size(576,bottom+74);
        Font=Face(10.5f);
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("mouseicon"))
        using(var icon=Image.FromStream(stream))
            logo=Place(new PictureBox{Image=new Bitmap(icon),SizeMode=PictureBoxSizeMode.Zoom},28,24,52,52);
        logo.BackColor=Color.Transparent;
        Place(new Label{Text="SteamVR Mouse Controls",Font=Face(15,FontStyle.Bold)},93,24,445,31);
        version=Place(new Label{Font=Face(10),Text="Installed  "+(detected??(installed?"Unknown":"None"))+"     |     Available  1.0.3     |     Windows x64"},94,55,458,24);
        string banner;
        switch(state){
            case SetupState.Previous:
                banner="Previous version detected. We recommend a clean install for compatibility. It replaces application files and resets VR Mouse Controls preferences.";break;
            case SetupState.Current:
                banner="This version is already installed. Choose Repair to restore missing or damaged files and driver registration.";break;
            case SetupState.Saved:
                banner="Saved preferences found. Reinstall to keep your controls, or choose Install to restore the defaults.";break;
            default:
                banner="Setup installs the SteamVR driver for this Windows account. You can change your controls later in SteamVR settings.";break;
        }
        notice=Place(new Label{Padding=new Padding(12,10,12,8),Text=banner},28,94,520,77);
        install=Place(new SetupButton{Accent=true},284,bottom+19,146,34);
        remove=Place(new SetupButton{Text="Uninstall",Visible=installed},28,bottom+19,114,34);
        cancel=Place(new SetupButton{Text="Cancel"},438,bottom+19,110,34);
        int top=187;
        if(state==SetupState.Fresh||state==SetupState.Saved)
            AddChoice(SetupAction.Install,"Install",state==SetupState.Saved?"Replace saved preferences with the default settings.":"Start with the default mouse and keyboard settings.",top,state==SetupState.Fresh);
        if(state==SetupState.Current)
            AddChoice(SetupAction.Repair,"Repair","Restore files and registration. Keep your preferences.",top,true);
        if(state!=SetupState.Fresh)
            AddChoice(SetupAction.Reinstall,"Reinstall","Replace application files and keep your preferences.",top+62,state==SetupState.Saved);
        if(installed)
            AddChoice(SetupAction.Clean,"Clean install"+(state==SetupState.Previous?" (Recommended)":""),"Replace application files and reset preferences to defaults.",state==SetupState.Previous?top:top+124,state==SetupState.Previous);
        help=Place(new LinkLabel{Text="Readme and mouse compatibility",LinkBehavior=LinkBehavior.HoverUnderline},28,bottom-36,294,25);
        var exit=Place(new Label{Text="Exit SteamVR first.",TextAlign=ContentAlignment.TopRight},324,bottom-36,224,25);
        hints.Add(exit);
        help.TabIndex=10;remove.TabIndex=11;install.TabIndex=12;cancel.TabIndex=13;
        CancelButton=cancel;
        cancel.Click+=(s,e)=>Close();
        install.Click+=(s,e)=>Go();
        remove.Click+=(s,e)=>{if(ConfirmRemoval(this,setup))Close();};
        help.LinkClicked+=(s,e)=>ShowHelp();
        ready=true;
        ApplyTheme(UseDark());
        ResumeLayout(true);
        if(Height>Screen.FromControl(this).WorkingArea.Height){
            AutoScroll=true;
            AutoScrollMinSize=ClientSize;
            Height=Screen.FromControl(this).WorkingArea.Height;
            Width+=SystemInformation.VerticalScrollBarWidth;
        }
    }
    void AddChoice(SetupAction action,string title,string detail,int y,bool active){
        var radio=Place(new RadioButton{Text=title,Font=Face(10.5f,FontStyle.Bold),AccessibleDescription=detail},30,y,516,26);
        radio.TabIndex=(y-187)/62;
        var hint=Place(new Label{Text=detail,Font=Face(10)},49,y+26,496,32);
        hints.Add(hint);
        hint.Click+=(s,e)=>{radio.Checked=true;radio.Focus();};
        radio.CheckedChanged+=(s,e)=>{
            if(!radio.Checked)return;
            selected=action;
            install.Text=action==SetupAction.Clean?"Clean install":action.ToString();
        };
        radio.Checked=active;
    }
    static bool UseDark(){
        try{
            return (int)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1)==0;
        }catch(Exception){return false;}
    }
    protected override void OnHandleCreated(EventArgs e){
        base.OnHandleCreated(e);
        if(ready)ApplyTheme(UseDark());
    }
    protected override void WndProc(ref Message m){
        base.WndProc(ref m);
        // Windows broadcasts setting, theme and system colour changes.
        if(ready&&!IsDisposed&&IsHandleCreated&&(m.Msg==26||m.Msg==0x31A||m.Msg==21))ApplyTheme(UseDark());
    }
    static void Caption(Form f,bool dark){
        if(!f.IsHandleCreated)return;
        int value=dark?1:0;
        DwmSetWindowAttribute(f.Handle,20,ref value,sizeof(int));
    }
    void ApplyTheme(bool dark){
        bool hc=SystemInformation.HighContrast;
        BackColor=hc?SystemColors.Window:dark?Color.FromArgb(40,40,40):Color.White;
        ForeColor=hc?SystemColors.WindowText:dark?Color.White:Color.FromArgb(27,27,27);
        version.ForeColor=hc?ForeColor:dark?Color.LightGray:Color.FromArgb(85,85,85);
        foreach(var hint in hints)hint.ForeColor=version.ForeColor;
        notice.BackColor=hc?BackColor:dark?Color.FromArgb(55,55,55):Color.FromArgb(245,245,245);
        help.LinkColor=hc?SystemColors.HotTrack:dark?Color.FromArgb(116,212,255):Color.FromArgb(0,90,158);
        help.ActiveLinkColor=help.LinkColor;
        foreach(var b in new[]{install,remove,cancel}){
            b.Dark=dark;
            b.BackColor=hc?SystemColors.Control:dark?Color.FromArgb(32,32,32):Color.FromArgb(245,245,245);
            b.Invalidate();
        }
        Caption(this,dark&&!hc);
        Invalidate(true);
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        if(cancel==null)return;
        int y=cancel.Top-cancel.Height/2;
        using(var b=new SolidBrush(cancel.BackColor))e.Graphics.FillRectangle(b,0,y,ClientSize.Width,ClientSize.Height-y);
        using(var pen=new Pen(Color.FromArgb(30,ForeColor)))e.Graphics.DrawLine(pen,0,y,ClientSize.Width,y);
    }
    void ShowHelp(){
        using(var pane=new Form{Text="SteamVR Mouse Controls   /   README",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(690,520)})
        using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("readme"))){
            pane.Controls.Add(new RichTextBox{Dock=DockStyle.Fill,ReadOnly=true,BackColor=BackColor,ForeColor=ForeColor,Font=Font,Text=reader.ReadToEnd(),DetectUrls=false});
            pane.HandleCreated+=(s,e)=>Caption(pane,UseDark()&&!SystemInformation.HighContrast);
            pane.ShowDialog(this);
        }
    }
    internal static bool ConfirmRemoval(IWin32Window owner,Installer engine){
        bool wipe;
        using(var dialog=new Form{Text="Uninstall SteamVR Mouse Controls",ClientSize=new Size(484,192),
            StartPosition=owner==null?FormStartPosition.CenterScreen:FormStartPosition.CenterParent,
            FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false})
        using(var font=new Font("Segoe UI",10.5f)){
            bool dark=UseDark()&&!SystemInformation.HighContrast;
            dialog.AutoScaleDimensions=new SizeF(96,96);
            dialog.AutoScaleMode=AutoScaleMode.Dpi;
            dialog.Font=font;
            dialog.BackColor=dark?Color.FromArgb(40,40,40):SystemColors.Window;
            dialog.ForeColor=dark?Color.White:SystemColors.WindowText;
            dialog.HandleCreated+=(s,e)=>Caption(dialog,dark);
            var prompt=new Label{Text="Uninstall SteamVR Mouse Controls from this account? Saved preferences are kept unless you select the option below.",Bounds=new Rectangle(22,20,440,60)};
            var check=new CheckBox{Text="Also remove saved preferences",Bounds=new Rectangle(24,83,434,32)};
            var yes=new SetupButton{Text="Uninstall",Dark=dark,Bounds=new Rectangle(222,136,114,34),DialogResult=DialogResult.OK};
            var no=new SetupButton{Text="Cancel",Dark=dark,Bounds=new Rectangle(346,136,114,34),DialogResult=DialogResult.Cancel};
            dialog.Controls.AddRange(new Control[]{prompt,check,yes,no});
            dialog.CancelButton=no;dialog.ActiveControl=no;
            if(dialog.ShowDialog(owner)!=DialogResult.OK)return false;
            wipe=check.Checked;
        }
        try{
            string result=engine.Perform(SetupAction.Uninstall,wipe);
            MessageBox.Show(owner,result,"SteamVR Mouse Controls");
            return true;
        }catch(Exception ex){
            MessageBox.Show(owner,ex.Message,"SteamVR Mouse Controls",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return false;
        }
    }
    void Go(){
        if(selected==SetupAction.Clean||(selected==SetupAction.Install&&state==SetupState.Saved)){
            const string question="Setup will replace VR Mouse Controls files and reset all its saved preferences. This cannot be undone. Other SteamVR settings will be kept.\n\nDo you want to continue?";
            if(MessageBox.Show(this,question,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        }
        try{
            string detected;
            if(setup.Detect(out detected)!=state)throw new IOException("Installation state changed. Reopen setup to refresh the available options.");
            UseWaitCursor=true;
            string message=setup.Perform(selected,state==SetupState.Saved && selected==SetupAction.Install);
            MessageBox.Show(this,message,Text);
            Close();
        }catch(Exception ex){MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        finally{if(!IsDisposed)UseWaitCursor=false;}
    }
    sealed class SetupButton:Button {
        internal bool Dark,Accent;
        bool hover,down;
        internal SetupButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;DoubleBuffered=true;}
        protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=down=false;Invalidate();}
        protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);down=true;Invalidate();}
        protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);down=false;Invalidate();}
        protected override void OnPaint(PaintEventArgs e){
            if(SystemInformation.HighContrast){base.OnPaint(e);return;}
            var g=e.Graphics;g.Clear(BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
            Color bg=Accent?(Dark?Color.FromArgb(96,205,255):Color.FromArgb(0,103,192)):(Dark?Color.FromArgb(47,47,47):Color.White);
            Color fg=Accent?(Dark?Color.Black:Color.White):ForeColor;
            int d=Math.Max(6,Height/4),w=Width-1,h=Height-1;
            using(var path=new GraphicsPath()){
                path.AddArc(0,0,d,d,180,90);path.AddArc(w-d,0,d,d,270,90);
                path.AddArc(w-d,h-d,d,d,0,90);path.AddArc(0,h-d,d,d,90,90);path.CloseFigure();
                using(var b=new SolidBrush(bg))g.FillPath(b,path);
                if(hover)using(var b=new SolidBrush(Color.FromArgb(down?36:16,fg)))g.FillPath(b,path);
                using(var p=new Pen(Color.FromArgb(38,fg)))g.DrawPath(p,path);
            }
            TextRenderer.DrawText(g,Text,Font,ClientRectangle,fg,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
            if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-4,-4),fg,bg);
        }
    }
 }
}
