using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Reflection;
[assembly:AssemblyCompany("Cyberkarlik")]
[assembly:AssemblyTitle("cyberoutlect")]
[assembly:AssemblyProduct("cyberoutlect")]
[assembly:AssemblyDescription("Audio output switcher for Windows")]
[assembly:AssemblyVersion("1.4.0.0")]
namespace Zvuk {
    sealed class Tray : ApplicationContext {
        readonly NotifyIcon tray;
        readonly Icon image;
        readonly Control dispatcher=new Control();
        readonly RegisteredWaitHandle showEvent;
        MenuWindow menu;
        State last;
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);
        public Tray(EventWaitHandle request) {
            var handle=dispatcher.Handle;
            using(var g=dispatcher.CreateGraphics()) UI.Scale=g.DpiX/96f;
            try {Preferences.MigrateStartup();} catch(Exception e) {Warn(e);}
            L.Load();
            UI.Themes=UI.CreateThemes();
            UI.SetTheme(Preferences.Theme);
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("cyberoutlect.ico"))
                image=new Icon(stream,SystemInformation.SmallIconSize);
            tray=new NotifyIcon {Icon=image,Text=L.TrayTip,Visible=true};
            tray.MouseClick+=delegate(object s,MouseEventArgs e) {
                if(e.Button==MouseButtons.Left || e.Button==MouseButtons.Right) Open(Cursor.Position);
            };
            showEvent=ThreadPool.RegisterWaitForSingleObject(request,delegate {
                try {dispatcher.BeginInvoke((Action)delegate {Open(Screen.PrimaryScreen.WorkingArea.Location+
                    Screen.PrimaryScreen.WorkingArea.Size);});} catch(InvalidOperationException) {}
            },null,Timeout.Infinite,false);
        }
        void Warn(Exception e) {
            MessageBox.Show(e.Message,"cyberoutlect",MessageBoxButtons.OK,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly);
        }
        void Open(Point anchor) {
            try {
                if(menu!=null && !menu.IsDisposed) {
                    if(menu.Busy) return;
                    menu.Close();
                }
                UI.SetTheme(Preferences.Theme);
                State now;
                using(var api=new CoreAudio()) now=new State(api);
                var w=new MenuWindow(now,anchor,last!=null);
                menu=w;
                if(UI.Current.Id=="system") {
                    var sync=new System.Windows.Forms.Timer {Interval=800};
                    sync.Tick+=delegate {
                        if(w.Busy || !w.Visible || w.IsDisposed) return;
                        var p=Colors.Windows();
                        if(p.Bg!=UI.Bg || p.Accent!=UI.Teal) Open(anchor);
                    };
                    w.Disposed+=delegate {sync.Dispose();};
                    sync.Start();
                }
                w.Choose=delegate(string id) {
                    w.Busy=true;w.Close();
                    try {
                        using(var api=new CoreAudio()) {
                            var previous=Switcher.Apply(api,id);
                            if(!previous.Matches(id)) last=previous;
                        }
                    } catch(Exception e) {Warn(e);}
                };
                Action<Func<bool>> popup=delegate(Func<bool> change) {
                    if(w.Busy) return;
                    w.Busy=true;
                    bool refresh=false;
                    try {refresh=change();}
                    catch(Exception ex) {Warn(ex);refresh=true;}
                    finally {
                        if(w.DismissAll) w.Close();
                        else if(refresh) {w.Close();dispatcher.BeginInvoke((Action)delegate {Open(anchor);});}
                        else if(!w.IsDisposed) {w.Busy=false;w.Activate();}
                    }
                };
                Func<DeviceInfo,bool> rename=delegate(DeviceInfo info) {
                    using(var dialog=new RenameDialog(info,w.Bounds)) {
                        if(dialog.ShowDialog(w)!=DialogResult.OK) return false;
                        Preferences.Rename(info.E.Id,dialog.Value==info.Original?"":dialog.Value);
                        return true;
                    }
                };
                w.Edit=delegate(DeviceInfo info) {popup(delegate {return rename(info);});};
                w.Options=delegate(DeviceInfo info,Point point) {
                    popup(delegate {
                        DialogResult result;
                        using(var actions=new ActionsDialog(info,point)) result=actions.ShowDialog(w);
                        if(result==DialogResult.OK) return rename(info);
                        if(result==DialogResult.Yes) {Preferences.Hide(info);return true;}
                        return false;
                    });
                };
                w.ChangeLanguage=delegate {
                    popup(delegate {
                        L.Toggle();
                        UI.Themes=UI.CreateThemes();
                        tray.Text=L.TrayTip;
                        return true;
                    });
                };
                w.ShowThemes=delegate {
                    popup(delegate {
                        using(var dialog=new ThemeDialog(w.Bounds)) {
                            if(dialog.ShowDialog(w)!=DialogResult.OK || dialog.Choice==null || dialog.Choice==UI.Current) return false;
                            if(dialog.Choice.Id=="custom") {
                                using(var editor=new Editor(w.Bounds,dialog.Choice)) {
                                    if(editor.ShowDialog(w)!=DialogResult.OK) return false;
                                    Colors.Save(editor.Values);
                                }
                            }
                            Preferences.Theme=dialog.Choice.Id;
                            UI.SetTheme(dialog.Choice.Id);
                            return true;
                        }
                    });
                };
                w.ShowHidden=delegate {
                    popup(delegate {
                        var hidden=Preferences.Hidden();
                        if(hidden.Count==0) return true;
                        using(var dialog=new HiddenDialog(now,hidden,w.Bounds)) {
                            dialog.ShowDialog(w);
                            return dialog.Changed;
                        }
                    });
                };
                w.Undo=delegate {
                    w.Busy=true;w.Close();
                    try {
                        using(var api=new CoreAudio()) {
                            if(!Switcher.Restore(api,last)) throw new Exception(L.Unavailable);
                            last=null;
                        }
                    } catch(Exception e) {Warn(e);}
                };
                w.Quit=delegate {w.Busy=true;w.Close();ExitThread();};
                w.Show();SetForegroundWindow(w.Handle);w.Activate();
            } catch(Exception e) { Warn(e); }
        }
        protected override void Dispose(bool disposing) {
            if(disposing) {
                showEvent.Unregister(null);
                if(menu!=null && !menu.IsDisposed) menu.Dispose();
                dispatcher.Dispose(); tray.Visible=false;tray.Dispose();image.Dispose();
            }
            base.Dispose(disposing);
        }
        [STAThread] static void Main() {
            bool first;
            using(var request=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\ZvukTray.96EC343B",out first)) {
                if(!first) {request.Set();return;}
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using(var context=new Tray(request)) Application.Run(context);
            }
        }
    }
}
