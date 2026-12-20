using System;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Zvuk {
    static class Preferences {
        const string names=@"Software\ZvukTray\Names";
        const string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
        const string app="cyberoutlect";
        public static string Theme {
            get {
                using(var k=Registry.CurrentUser.OpenSubKey(@"Software\ZvukTray"))
                    return k==null ? "system" : (k.GetValue("Theme") as string ?? "system");
            }
            set {using(var k=Registry.CurrentUser.CreateSubKey(@"Software\ZvukTray")) k.SetValue("Theme",value);}
        }
        public static void MigrateStartup() {
            using(var key=Registry.CurrentUser.OpenSubKey(run)) {
                if(key==null) return;
                var old=key.GetValue("ZvukTray") as string;
                string path=System.IO.Path.Combine(Application.StartupPath,"Zvuk.exe");
                if(old==null || !String.Equals(old.Trim('"'),path,StringComparison.OrdinalIgnoreCase)) return;
            }
            Auto=true;
            using(var key=Registry.CurrentUser.OpenSubKey(run,true)) key.DeleteValue("ZvukTray",false);
        }
        static string command { get {return "\""+Application.ExecutablePath+"\"";} }
        public static string Alias(string id) {
            using(var key=Registry.CurrentUser.OpenSubKey(names))
                return key==null ? "" : (key.GetValue(id) as string ?? "");
        }
        public static void Rename(string id,string name) {
            using(var key=Registry.CurrentUser.CreateSubKey(names)) {
                if (String.IsNullOrWhiteSpace(name)) key.DeleteValue(id,false);
                else key.SetValue(id,name.Trim(),RegistryValueKind.String);
            }
        }
        const string hidden=@"Software\ZvukTray\Hidden";
        public static Dictionary<string,string> Hidden() {
            var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            using(var key=Registry.CurrentUser.OpenSubKey(hidden)) {
                if(key!=null) foreach(string id in key.GetValueNames()) {
                    string name=key.GetValue(id) as string;
                    if(!String.IsNullOrEmpty(name)) result[id]=name;
                }
            }
            return result;
        }
        public static void Hide(DeviceInfo item) {
            using(var key=Registry.CurrentUser.CreateSubKey(hidden))
                key.SetValue(item.E.Id,item.E.Name,RegistryValueKind.String);
        }
        public static void Reveal(IEnumerable<string> ids) {
            using(var key=Registry.CurrentUser.OpenSubKey(hidden,true))
                if(key!=null) foreach(var id in ids) key.DeleteValue(id,false);
        }
        public static bool Auto {
            get {
                using(var key=Registry.CurrentUser.OpenSubKey(run))
                    return key!=null && String.Equals(key.GetValue(app) as string,command,StringComparison.OrdinalIgnoreCase);
            }
            set {
                using(var key=Registry.CurrentUser.CreateSubKey(run)) {
                    if (value) key.SetValue(app,command,RegistryValueKind.String);
                    else key.DeleteValue(app,false);
                }
            }
        }
    }

    class DeviceInfo {
        public Endpoint E;
        public string Title,Detail,Original,Symbol;
        public int Rank;
        public DeviceInfo(Endpoint e,string alias) {
            E=e;
            bool bt=e.Bus.IndexOf("BTH",StringComparison.OrdinalIgnoreCase)>=0 ||
                e.Bus.IndexOf("Bluetooth",StringComparison.OrdinalIgnoreCase)>=0;
            bool hd=e.Bus.IndexOf("HDAUDIO",StringComparison.OrdinalIgnoreCase)>=0;
            string connection=bt ? "Bluetooth" : hd ? L.Cable :
                e.Bus.IndexOf("USB",StringComparison.OrdinalIgnoreCase)>=0 ? "USB" : "";
            string driver=e.Adapter.Replace("(R)","");
            Original=e.Label.Length>0 ? e.Label : e.Name;
            if(Original=="Динамики" || Original=="Speakers") Original=L.Speakers;
            if(Original=="Наушники" || Original=="Headphones") Original=L.Phones;
            Detail=driver;
            Rank=4; Symbol="speaker";
            if(e.Form==3 || e.Form==5) {
                Symbol="phones"; Rank=1;
                if(e.Label=="Realtek HD Audio 2nd output") {
                    Original=L.Phones; Detail=e.Label;
                } else Detail=Join(connection,driver);
            } else if(e.Form==9) {
                Rank=3;Symbol="screen";Detail=driver;
            } else if(e.Form==8 || e.Form==10) {
                Rank=2; Symbol="digital";Detail=L.Digital;
            } else if(e.Form==1) {
                Rank=1;
                if (bt && e.Adapter.Length>0 && (e.Label=="Динамики" || e.Label=="Speakers")) {
                    Original=e.Adapter; Detail=Join("Bluetooth",L.Speakers);
                } else Detail=Join(connection,driver);
            }
            if(bt) { Rank=0; Symbol="bt"; }
            else if(e.Form==3) Rank=1;
            else if(e.Form==1) Rank=2;
            if(e.Form==8 || e.Form==10) Rank=3;
            if(e.Form==9) Rank=4;
            if(Detail.Length==0) Detail=e.Name;
            Title=String.IsNullOrWhiteSpace(alias) ? Original : alias;
            if(Title!=Original) Detail=bt ? Join("Bluetooth",Original) : e.Name;
        }
        static string Join(string a,string b) {return a.Length==0 ? b : b.Length==0 ? a : a+"  ·  "+b;}
    }
}
