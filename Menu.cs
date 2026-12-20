using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace Zvuk {
    class Window : Form {
        protected static int S(int n) {return UI.S(n);}
        protected static Rectangle Box(int x,int y,int w,int h) {return new Rectangle(S(x),S(y),S(w),S(h));}
        public Window() {
            AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;
            StartPosition=FormStartPosition.Manual; ShowInTaskbar=false;
            BackColor=UI.Bg;ForeColor=UI.Text;TopMost=true;DoubleBuffered=true;
            KeyPreview=true;
        }
        // Track only button transitions while a popup is visible. Some surfaces
        // (including the taskbar) accept clicks without taking foreground focus.
        readonly Timer outside=new Timer { Interval=15 };
        MouseButtons previous;
        public bool Busy, DismissAll;
        protected override void OnDeactivate(EventArgs e) {
            base.OnDeactivate(e);
            if(!Busy && Visible && !IsDisposed && DialogResult==DialogResult.None)
                Dismiss(true);
        }
        void Dismiss(bool all) {
            var owner=Owner as Window;
            if(owner!=null && all) owner.DismissAll=true;
            if(Modal) DialogResult=DialogResult.Cancel;
            else Close();
        }
        internal void CheckOutside(Point point,MouseButtons pressed) {
            bool down=(pressed & ~previous)!=MouseButtons.None;
            previous=pressed;
            if(!down || Busy || IsDisposed || !Visible || Bounds.Contains(point)) return;
            Dismiss(Owner==null || !Owner.Bounds.Contains(point));
        }
        readonly Timer frames=new Timer { Interval=15 };
        readonly System.Diagnostics.Stopwatch elapsed=new System.Diagnostics.Stopwatch();
        int finalY;
        protected void PlaceInside(Rectangle work,int x,int y) {
            Location=new Point(Math.Max(work.Left+S(5),Math.Min(x,work.Right-Width-S(5))),
                Math.Max(work.Top+S(5),Math.Min(y,work.Bottom-Height-S(5))));
        }
        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            if(Opacity==0 || !SystemInformation.IsMenuAnimationEnabled) return;
            finalY=Top;
            Opacity=0.02;
            Top=finalY+S(18);
            frames.Tick+=Step;
        }
        protected override void OnShown(EventArgs e) {
            base.OnShown(e);
            if(IsDisposed || Opacity==0) return;
            previous=Control.MouseButtons;
            outside.Tick+=delegate {CheckOutside(Cursor.Position,Control.MouseButtons);};
            outside.Start();
            if(Opacity>0 && Opacity<1 && !IsDisposed) {elapsed.Restart();frames.Start();}
        }
        void Step(object sender,EventArgs e) {
            double remaining=Math.Max(0,1.0-elapsed.Elapsed.TotalMilliseconds/180.0);
            Top=finalY+(int)Math.Round(S(18)*remaining*remaining*remaining);
            Opacity=1-0.98*remaining*remaining;
            if(remaining==0) {frames.Stop();elapsed.Stop();}
        }
        protected override void Dispose(bool disposing) {
            if(disposing) {outside.Dispose();frames.Dispose();}
            base.Dispose(disposing);
        }
        protected override CreateParams CreateParams {
            get { var p=base.CreateParams;p.ClassStyle|=0x20000;return p; }
        }
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);int round=2; DwmSetWindowAttribute(Handle,33,ref round,4);
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            using(var pen=new Pen(UI.Current.Line)) e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1);
        }
        protected override bool ProcessCmdKey(ref Message m,Keys keys) {
            if(keys==Keys.Escape) {Close();return true;}
            return base.ProcessCmdKey(ref m,keys);
        }
        protected void Put(string text,int x,int y,int w,int h,int size,bool bold,Color color) {
            var label=new Label {Text=text,Bounds=Box(x,y,w,h),AutoEllipsis=true,UseMnemonic=false,
                TextAlign=ContentAlignment.MiddleLeft,Font=UI.Font(size,bold),ForeColor=color};
            Controls.Add(label);
        }
    }

    sealed class RenameDialog : Window {
        TextBox input;
        public string Value {get {return input.Text.Trim();}}
        public RenameDialog(DeviceInfo item,Rectangle owner) {
            Text=L.RenameTitle;
            ClientSize=new Size(S(404),S(232));
            Location=new Point(owner.Left+(owner.Width-Width)/2,owner.Top+(owner.Height-Height)/2);
            Put(L.MenuName,20,14,360,32,19,true,UI.Text);
            Put(item.E.Name,20,47,364,42,13,false,UI.Sub);
            var border=new Panel {Bounds=Box(22,99,360,36),BackColor=UI.Card};
            input=new TextBox {Text=item.Title,MaxLength=60,BorderStyle=BorderStyle.None,ForeColor=UI.Text,
                BackColor=UI.Card,Font=UI.Font(16,false),Bounds=Box(9,6,342,26),AccessibleName=L.DeviceName};
            border.Controls.Add(input); Controls.Add(border);
            Put(L.LocalName,20,137,365,25,12,false,UI.Sub);
            var reset=new Tile("reset",L.Reset,Box(13,176,87,38));
            var cancel=new Tile("normal",L.Cancel,Box(164,176,94,38));
            var save=new Tile("save",L.Save,Box(267,176,115,38));
            reset.Click+=delegate { input.Text=item.Original;input.Focus();input.SelectAll(); };
            cancel.DialogResult=DialogResult.Cancel;save.DialogResult=DialogResult.OK;
            Controls.AddRange(new Control[]{reset,cancel,save});
            AcceptButton=save;CancelButton=cancel;
            Shown+=delegate {input.Focus();input.SelectAll();};
        }
    }

    sealed class ActionsDialog : Window {
        public ActionsDialog(DeviceInfo info,Point at) {
            Text=L.Actions;
            ClientSize=new Size(S(248),S(134));
            PlaceInside(Screen.FromPoint(at).WorkingArea,at.X-S(18),at.Y-Height-S(6));
            Put(info.Title,12,6,220,32,14,true,UI.Teal);
            var rename=new Tile("pencil",L.Rename,Box(8,42,232,38));
            var hide=new Tile("hide",L.Hide,Box(8,84,232,38));
            rename.DialogResult=DialogResult.OK;
            hide.DialogResult=DialogResult.Yes;
            Controls.AddRange(new Control[]{rename,hide});
        }

    }

    sealed class ThemeDialog : Window {
        public Palette Choice;
        public ThemeDialog(Rectangle owner) {
            Text=L.ColorTheme;
            ClientSize=new Size(S(320),S(428));
            PlaceInside(Screen.FromRectangle(owner).WorkingArea,owner.Left+(owner.Width-Width)/2,owner.Top+(owner.Height-Height)/2);
            Put(L.ColorTheme,14,9,292,34,19,true,UI.Text);
            int i=0;
            foreach(var palette in new[]{Colors.Windows(),Colors.Custom()}.Concat(UI.Themes)) {
                var t=new Tile("palette",palette.Name,Box(12,54+i++*53,296,48)) {
                    Selected=palette.Id==UI.Current.Id,Sample=palette,AccessibleName=palette.Name+(palette.Id==UI.Current.Id?L.Selected:"")
                };
                t.Click+=delegate {Choice=palette;DialogResult=DialogResult.OK;};
                Controls.Add(t);
                if(t.Selected) ActiveControl=t;
            }
            var cancel=new Tile("normal",L.Cancel,Box(204,379,104,36)) { DialogResult=DialogResult.Cancel };
            Controls.Add(cancel);CancelButton=cancel;
        }
    }

    sealed class HiddenDialog : Window {
        public bool Changed;
        public HiddenDialog(State now,Dictionary<string,string> hidden,Rectangle owner) {
            Text=L.Devices;
            Rectangle work=Screen.FromRectangle(owner).WorkingArea;
            int rows=Math.Min(hidden.Count,Math.Max(1,Math.Min(6,((int)(work.Height/UI.Scale)-154)/54)));
            int foot=76+54*rows;
            ClientSize=new Size(S(404),S(foot+60));
            PlaceInside(work,owner.Left+(owner.Width-Width)/2,owner.Top+(owner.Height-Height)/2);
            Put(L.Devices,14,9,375,32,19,true,UI.Text);
            Put(L.RestoreHint,14,40,375,24,13,false,UI.Sub);
            var list=new Panel {Bounds=Box(12,75,380,54*rows),AutoScroll=true};
            Controls.Add(list);
            int i=0;
            foreach(var pair in hidden.OrderBy(x=>x.Value)) {
                string id=pair.Key;
                string alias=Preferences.Alias(id);
                var e=now.Outputs.FirstOrDefault(x=>String.Equals(x.Id,id,StringComparison.OrdinalIgnoreCase));
                string title=e==null ? (alias.Length>0?alias:pair.Value) : new DeviceInfo(e,alias).Title;
                string detail=e==null?L.Disconnected:e.Name;
                if(detail==title) detail=L.Connected;
                var bounds=Box(0,54*i++,380,50);
                if(hidden.Count>rows) bounds.Width-=SystemInformation.VerticalScrollBarWidth+S(4);
                var row=new Tile("restore",title,bounds) {AccessibleDescription=detail,AccessibleName=L.RestoreItem+title};
                row.Click+=delegate {
                    if(!Reveal(new[]{id})) return;
                    list.Controls.Remove(row);
                    row.Dispose();
                    if(list.Controls.Count==0) {DialogResult=DialogResult.OK;return;}
                    list.AutoScrollPosition=Point.Empty;
                    int j=0;
                    foreach(Control control in list.Controls) control.Top=S(54*j++);
                };
                list.Controls.Add(row);
            }
            var all=new Tile("normal",L.RestoreAll,Box(12,foot+7,146,38));
            all.Click+=delegate { if(Reveal(hidden.Keys)) DialogResult=DialogResult.OK; };
            var back=new Tile("save",L.Done,Box(287,foot+7,105,38)){DialogResult=DialogResult.OK};
            Controls.AddRange(new Control[]{all,back});
            CancelButton=back;
        }
        bool Reveal(IEnumerable<string> ids) {
            try { Preferences.Reveal(ids); Changed=true;return true; }
            catch(Exception e) { MessageBox.Show(this,e.Message,Text);return false; }
        }
    }

    sealed class MenuWindow : Window {
        ToolTip hint=new ToolTip {InitialDelay=450, ReshowDelay=120,AutoPopDelay=10000};
        public Action<string> Choose;
        public Action<DeviceInfo> Edit;
        public Action<DeviceInfo,Point> Options;
        public Action ShowHidden, ShowThemes, ChangeLanguage;
        public Action Undo, Quit;
        public MenuWindow(State current,Point anchor,bool undo) {
            Text=L.WindowName;
            Rectangle work=Screen.FromPoint(anchor).WorkingArea;
            var hidden=Preferences.Hidden();
            var items=current.Outputs.Where(e=>!hidden.ContainsKey(e.Id)).Select(e=>new DeviceInfo(e,Preferences.Alias(e.Id)))
                .OrderBy(x=>x.Rank).ThenBy(x=>x.E.Name).ToList();
            int footer=undo?96:58;
            int rows=Math.Min(Math.Max(1,items.Count),Math.Max(1,((int)(work.Height/UI.Scale)-footer-98)/64));
            int bottom=76+rows*64;
            ClientSize=new Size(S(420),S(bottom+footer));
            Location=new Point(Math.Max(work.Left+S(5),Math.Min(anchor.X-Width/2,work.Right-Width-S(7))),
                Math.Max(work.Top+S(5),Math.Min(anchor.Y-Height-S(6),work.Bottom-Height-S(7))));
            Put("cyberoutlect",16,8,183,34,21,true,UI.Text);
            var theme=new Tile("normal",L.Theme,Box(hidden.Count>0?212:340,10,68,31));
            theme.Click+=delegate {if(!Busy && ShowThemes!=null) ShowThemes();};
            Controls.Add(theme);
            if(hidden.Count>0) {
                var restore=new Tile("normal",L.Hidden+hidden.Count,Box(288,10,120,31));
                restore.Click+=delegate { if(!Busy && ShowHidden!=null) ShowHidden(); };
                Controls.Add(restore);
            }
            Put(hidden.ContainsKey(current.Defaults[0]??"") ? L.HiddenHint :
                L.Hint,16,40,393,23,13,false,UI.Sub);
            var list=new Panel { Bounds=Box(12,76,396,rows*64),AutoScroll=true,TabIndex=0 };
            Controls.Add(list);
            int i=0;
            foreach(var info in items) {
                var bounds=Box(0,64*i,396,60);
                if(items.Count>rows) bounds.Width-=SystemInformation.VerticalScrollBarWidth+S(4);
                var tile=new Tile("device",info.Title,bounds) {Item=info,Selected=info.E.Id==current.Defaults[0],TabIndex=i++};
                tile.AccessibleName=info.Title+", "+info.E.Name+(tile.Selected?L.Default:"")+
                    (info.E.Muted==true?L.Muted:"");
                hint.SetToolTip(tile,info.E.Name+L.Tip);
                tile.Click+=delegate { if(!Busy && Choose!=null) Choose(info.E.Id); };
                tile.Edit=delegate { if(!Busy && Edit!=null) Edit(info); };
                tile.Options=delegate(Point p) {if(!Busy && Options!=null) Options(info,p);};
                list.Controls.Add(tile);
                if(tile.Selected) ActiveControl=tile;
            }
            if(items.Count==0) { list.Hide(); Put(current.Outputs.Count>0?L.AllHidden:L.NoDevices,20,80,360,46,15,false,UI.Sub); }
            int line=bottom+9;
            if(undo) {
                var revert=new Tile("undo",L.Undo,Box(12,line,396,38));
                revert.Click+=delegate {if(Undo!=null) Undo();};
                Controls.Add(revert);line+=38;
            }
            var auto=new Tile("auto",L.Auto,Box(12,line,208,38)) {On=Preferences.Auto};
            auto.Click+=delegate {
                try {
                    Preferences.Auto=!auto.On; auto.On=Preferences.Auto;auto.Invalidate();
                } catch(Exception ex) {Busy=true;MessageBox.Show(this,ex.Message,L.Startup);Busy=false;}
            };
            var language=new Tile("normal",L.Other,Box(227,line+2,83,34));
            language.Click+=delegate { if(!Busy && ChangeLanguage!=null) ChangeLanguage(); };
            Controls.Add(language);
            var exit=new Tile("exit",L.Exit,Box(319,line,88,38));
            exit.Click+=delegate { if(Quit!=null) Quit(); };
            Controls.AddRange(new Control[]{auto,exit});
        }

        protected override bool ProcessCmdKey(ref Message m,Keys keys) {
            if(keys==Keys.Down || keys==Keys.Up) {
                SelectNextControl(ActiveControl,keys==Keys.Down,true,true,true);return true;
            }
            return base.ProcessCmdKey(ref m,keys);
        }
        protected override void Dispose(bool disposing) {
            if(disposing) hint.Dispose();
            base.Dispose(disposing);
        }
    }
}
