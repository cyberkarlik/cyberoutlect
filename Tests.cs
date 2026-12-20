using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;
using Zvuk;
class Fake : IBackend {
    string[] ids={"a","a","b"};
    bool[] mute={false,false,true};
    public int fail=-1;
    public List<Endpoint> List() {
        return Enumerable.Range(0,3).Select(i=>new Endpoint {Id=((char)(97+i)).ToString(),Muted=mute[i],
            Adapter="Test",Name="Test "+i,Label="Test",Bus="USB"}).ToList();
    }
    public string Current(int r) {return ids[r];}
    public void Mute(string id,bool value) {mute[id[0]-97]=value;}
    public void Select(string id,int r) { if(r==fail) throw new Exception("Test");ids[r]=id; }
}
class Tests {
    static void Check(bool success,string text) {if(!success)throw new Exception(text);Console.WriteLine("OK "+text);}
    static void Invoke(Tile button,string method,EventArgs e) {
        typeof(Tile).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(button,new object[]{e});
    }
    [STAThread] static int Main(string[] args) {
        try {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string key="test-29581f94-47f3-4f82-9308-50f4f46d7d0f";
            if(args.Length>0) {
                string[] keys={key,key+"-offline"};
                try {
                    Check(Preferences.Alias(key)=="Мои колонки","read Cyrillic alias in new process");
                    var hidden=Preferences.Hidden();
                    Check(keys.All(k=>hidden.ContainsKey(k)),"hidden devices persisted across restarts");
                    var now=new State(new Fake());
                    now.Outputs[0].Id=key;
                    now.Defaults[0]=key;
                    using(var w=new MenuWindow(now,Point.Empty,false)) {
                        w.Opacity=0;w.Show();
                        var panel=w.Controls.OfType<Panel>().Single();
                        Check(panel.Controls.Count==2 && !panel.Controls.OfType<Tile>().Any(x=>x.Item.E.Id==key),"filter without changing audio state");
                        bool clicked=false;
                        w.ShowHidden=delegate {clicked=true;w.Busy=true;};
                        w.Controls.OfType<Tile>().First(t=>t.Text.StartsWith("Скрытые")).PerformClick();
                        Check(clicked,"open hidden list");
                        using(var d=new HiddenDialog(now,hidden.Where(x=>keys.Contains(x.Key)).ToDictionary(x=>x.Key,x=>x.Value),w.Bounds)) {
                            d.Opacity=0;d.Show();
                            var rows=d.Controls.OfType<Panel>().Single().Controls;
                            Check(rows.Count==2 && rows.OfType<Tile>().Any(t=>t.AccessibleDescription=="Не подключено"),"offline device listed");
                            rows.OfType<Tile>().Single(t=>t.Text=="Мои колонки").PerformClick();
                            Check(d.Changed && rows.Count==1 && !Preferences.Hidden().ContainsKey(key) && Preferences.Alias(key)=="Мои колонки","restore one with alias");
                            d.Controls.OfType<Tile>().Single(t=>t.Text=="Вернуть все").PerformClick();
                            Check(!Preferences.Hidden().ContainsKey(keys[1]),"restore all including offline");
                        }
                    }
                } finally {Preferences.Rename(key,"");Preferences.Reveal(keys);}
                Check(Preferences.Alias(key)=="","reset alias");
                return 0;
            }
            L.English=false;
            Fake a=new Fake();
            State s=Switcher.Apply(a,"c");
            Check(new State(a).Matches("c"),"three roles, mute old, unmute new");
            Check(Switcher.Restore(a,s),"undo split defaults");
            a.fail=1;
            bool failed=false;
            try { Switcher.Apply(a,"c"); } catch {failed=true;}
            var restored=new State(a);
            Check(failed && restored.Defaults.SequenceEqual(s.Defaults) && restored.Outputs.Select(x=>x.Muted).SequenceEqual(s.Outputs.Select(x=>x.Muted)),"rollback after partial failure");
            failed=false;
            try { Switcher.Apply(a,"removed"); } catch {failed=true;}
            Check(failed && new State(a).Defaults.SequenceEqual(s.Defaults),"unplugged device");
            UI.SetTheme("light");
            Check(UI.Current.Id=="light" && UI.Bg.GetBrightness()>0.8,"light theme");
            UI.SetTheme("unknown");
            Check(UI.Current.Id=="dark","default fallback");
            using(var owner=new MenuWindow(s,Point.Empty,false)) {
                owner.Opacity=0;owner.Show();
                bool opened=false;
                owner.ShowThemes=delegate {opened=true;};
                owner.Controls.OfType<Tile>().Single(t=>t.Text=="Тема").PerformClick();
                Check(opened,"theme button");
                owner.Busy=true;
                var info=new DeviceInfo(s.Outputs[0],"");
                var list=new Dictionary<string,string>{{"a","Output A"}};
                foreach(Window window in new Window[]{new RenameDialog(info,owner.Bounds), new ActionsDialog(info,Point.Empty),
                                                     new HiddenDialog(s,list,owner.Bounds),new ThemeDialog(owner.Bounds),new Editor(owner.Bounds,UI.Current)}) {
                    using(window)
                    using(var timer=new Timer {Interval=45}) {
                        window.Opacity=0;owner.DismissAll=false;
                        timer.Tick+=delegate {
                            timer.Stop();
                            window.CheckOutside(new Point(-9999,-9999),MouseButtons.Left);
                        };
                        timer.Start();
                        var result=window.ShowDialog(owner);
                        Check(result==DialogResult.Cancel && owner.DismissAll,"dismiss both: "+window.GetType().Name);
                    }
                }
                owner.DismissAll=false;
                using(var dialog=new ThemeDialog(owner.Bounds)) {
                    dialog.Opacity=0;dialog.Show(owner);
                    dialog.Controls.OfType<Tile>().Single(t=>t.Sample!=null && t.Sample.Id=="violet").PerformClick();
                    Check(dialog.Choice.Id=="violet","choose colour theme");
                }
                using(var editor=new Editor(owner.Bounds,Colors.Windows())) {
                    editor.Opacity=0;editor.Show(owner);
                    var hex=editor.Controls.OfType<TextBox>().Single();
                    var save=editor.Controls.OfType<Tile>().Single(t=>t.Kind=="save");
                    hex.Text="BAD";
                    Check(!save.Enabled,"incomplete HEX blocked");
                    hex.Text="#F96720";
                    Check(Colors.Hex(editor.Values[0])=="#F96720" && save.Enabled,"arbitrary HEX picked");
                    editor.Controls.OfType<Tile>().Single(t=>t.Text=="Карточки").PerformClick();
                    hex.Text="171819";
                    Check(Colors.Hex(editor.Values[2])=="#171819" && Colors.Hex(editor.Values[0])=="#F96720","independent palette values");
                    var picker=editor.Controls.OfType<Picker>().Single();
                    var down=typeof(Picker).GetMethod("OnMouseDown",BindingFlags.NonPublic|BindingFlags.Instance);
                    down.Invoke(picker,new object[]{new MouseEventArgs(MouseButtons.Left,1,0,0,0)});
                    Check(Colors.Hex(editor.Values[2])=="#FFFFFF","mouse selection from gradient");
                    picker.Capture=false;
                }
                UI.SetTheme("system");
                Check(UI.Current.Id=="system" && UI.Current.Bg==Colors.Windows().Bg,"Windows mode");
                owner.Busy=false;
                owner.CheckOutside(owner.Location+new Size(15,15),MouseButtons.Left);
                Check(!owner.IsDisposed,"click inside keeps menu");
                owner.CheckOutside(Point.Empty,MouseButtons.None);
                owner.CheckOutside(new Point(-9999,-9999),MouseButtons.Right);
                Check(owner.IsDisposed,"outside right click closes menu");
            }
            using(var ru=new MenuWindow(s,Point.Empty,false)) {
                ru.Opacity=0;ru.Show();
                ru.ChangeLanguage=delegate {L.English=true;UI.Themes=UI.CreateThemes();UI.SetTheme("dark");};
                ru.Controls.OfType<Tile>().Single(t=>t.Text=="English").PerformClick();
                Check(L.English && UI.Current.Name=="Dark","switch to English");
            }
            using(var en=new MenuWindow(s,Point.Empty,false)) {
                Check(en.Controls.OfType<Tile>().Any(t=>t.Text=="Русский") &&
                    en.Controls.OfType<Tile>().Any(t=>t.Text=="Theme"),"English menu and language switch");
                Check(new DeviceInfo(s.Outputs[0],"Мои колонки").Title=="Мои колонки","custom name preserved");
                using(var editor=new Editor(en.Bounds,UI.Current))
                    Check(editor.Text=="Custom palette","English palette editor");
            }
            L.English=false;UI.Themes=UI.CreateThemes();UI.SetTheme("dark");
            int edit=0,choose=0,options=0;
            using(var w=new MenuWindow(s,Point.Empty,false)) {
                w.Options=delegate{options++;};w.Choose=delegate{choose++;};w.Edit=delegate{edit++;};w.Quit=delegate{};w.Undo=delegate{};
                w.Opacity=0;w.Show();
                var tile=w.Controls.OfType<Panel>().First().Controls.OfType<Tile>().First();
                Invoke(tile,"OnClick",new MouseEventArgs(MouseButtons.Left,1,tile.Width-20,20,0));
                Check(edit==1 && choose==0,"pencil opens rename only");
                Invoke(tile,"OnMouseUp",new MouseEventArgs(MouseButtons.Right,1,100,20,0));
                Check(options==1 && edit==1 && choose==0,"right click opens actions only");
                Invoke(tile,"OnKeyDown",new KeyEventArgs(Keys.F2));
                Check(edit==2 && choose==0,"F2 opens rename only");
                tile.PerformClick();
                Check(edit==2 && choose==1,"main button switches once");
                using(var d=new RenameDialog(tile.Item,w.Bounds)) {
                    w.Busy=true;
                    d.Opacity=0;d.Show();
                    var input=d.Controls.OfType<Panel>().Single().Controls.OfType<TextBox>().Single();
                    input.Text="Мои колонки";
                    d.Controls.OfType<Tile>().Single(t=>t.Kind=="save").PerformClick();
                    Check(d.DialogResult==DialogResult.OK && d.Value=="Мои колонки","rename field & save");
                    Preferences.Rename(key,d.Value);
                    foreach(var id in new[]{key,key+"-offline"}) {
                        var e=a.List()[0];e.Id=id;Preferences.Hide(new DeviceInfo(e,d.Value));
                    }
                }
            }
            return 0;
        } catch(Exception e) { Console.WriteLine(e);return 1; }
    }
}
