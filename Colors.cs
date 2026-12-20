using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Globalization;
using System.Linq;
using Microsoft.Win32;

namespace Zvuk {
    static class Colors {
        static Color Mix(Color a,Color b,int amount) {
            return Color.FromArgb((a.R*(100-amount)+b.R*amount)/100,
                (a.G*(100-amount)+b.G*amount)/100,(a.B*(100-amount)+b.B*amount)/100);
        }
        public static string Hex(Color c) {return "#"+(c.ToArgb()&0xffffff).ToString("X6");}
        public static bool Parse(string s,out Color value) {
            int n;value=Color.Black;
            s=s.Trim();if(s.StartsWith("#")) s=s.Substring(1);
            if(s.Length!=6 || !Int32.TryParse(s,NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out n)) return false;
            value=UI.C(n);return true;
        }
        public static double Contrast(Color a,Color b) {
            double x=Lum(a)+0.05,y=Lum(b)+0.05;return Math.Max(x,y)/Math.Min(x,y);
        }
        static double Lin(double value) {
            value/=255;return value<=0.04045?value/12.92:Math.Pow((value+0.055)/1.055,2.4);
        }
        static double Lum(Color c){return .2126*Lin(c.R)+.7152*Lin(c.G)+.0722*Lin(c.B);}
        public static Color Ink(Color c) {return Lum(c)>.179?Color.Black:Color.White;}
        public static Palette Compose(Color[] c,bool system) {
            var accent=c[0];var bg=c[1];var card=c[2];var text=c[3];
            if(system) {
                for(int i=0;i<18 && Contrast(accent,card)<5.1;i++) accent=Mix(accent,text,7);
            }
            var active=Mix(card,accent,13);
            return new Palette(system?"system":"custom",system?L.Follow:L.Custom,
                bg.ToArgb(),card.ToArgb(),Mix(card,text,9).ToArgb(),accent.ToArgb(),text.ToArgb(),
                Mix(card,text,75).ToArgb(),active.ToArgb(),Mix(active,text,7).ToArgb(),Mix(bg,text,24).ToArgb());
        }
        public static Color[] Parts(Palette p){return new[]{p.Accent,p.Bg,p.Card,p.Text};}
        public static Palette Windows() {
            bool light=false;Color accent=UI.C(0x0078D4);
            try {
                using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    if(k!=null) light=Convert.ToInt32(k.GetValue("AppsUseLightTheme",1))!=0;
                using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM")) {
                    if(k!=null && k.GetValue("AccentColor") is int) {
                        int n=(int)k.GetValue("AccentColor");accent=Color.FromArgb(n&255,(n>>8)&255,(n>>16)&255);
                    }
                }
            } catch(UnauthorizedAccessException) {}
            var c=Parts(UI.Themes[light?1:0]);c[0]=accent;
            return Compose(c,true);
        }
        public static Palette Custom() {
            var c=Parts(UI.Current);
            using(var k=Registry.CurrentUser.OpenSubKey(@"Software\ZvukTray")) {
                string v=k==null?null:k.GetValue("Palette") as string;
                if(v!=null) {
                    var fields=v.Split(',');
                    if(fields.Length==4) for(int i=0;i<4;i++) {
                        Color val;if(Parse(fields[i],out val)) c[i]=val;
                    }
                }
            }
            return Compose(c,false);
        }
        public static void Save(Color[] c) {
            using(var k=Registry.CurrentUser.CreateSubKey(@"Software\ZvukTray"))
                k.SetValue("Palette",String.Join(",",c.Select(x=>Hex(x))));
        }
    }

    sealed class Picker : Control {
        double h,s,v;
        int drag;
        public Action<Color> Changed;
        public Picker() { DoubleBuffered=true;Cursor=Cursors.Cross;AccessibleName=L.Picker; }
        public void Set(Color c) {
            double max=Math.Max(c.R,Math.Max(c.G,c.B)),min=Math.Min(c.R,Math.Min(c.G,c.B));
            v=max/255;s=max==0?0:1-min/max;
            if(s>0) h=c.GetHue()/360.0;
            Invalidate();
        }
        static Color Hsv(double h,double s,double v) {
            double hh=h*6;
            int k=(int)Math.Floor(hh);double f=hh-k;
            int a=(int)Math.Round(255*v),b=(int)Math.Round(255*v*(1-s)),
                c=(int)Math.Round(255*v*(1-s*f)),d=(int)Math.Round(255*v*(1-s*(1-f)));
            switch(k%6) {
                case 0:return Color.FromArgb(a,d,b);
                case 1:return Color.FromArgb(c,a,b);
                case 2:return Color.FromArgb(b,a,d);
                case 3:return Color.FromArgb(b,c,a);
                case 4:return Color.FromArgb(d,b,a);
                default:return Color.FromArgb(a,b,c);
            }
        }
        Rectangle Field {get{return new Rectangle(0,0,Width-UI.S(37),Height);}}
        Rectangle Hue {get{return new Rectangle(Width-UI.S(23),0,UI.S(23),Height);}}
        protected override void OnPaint(PaintEventArgs e) {
            var g=e.Graphics;var field=Field;var hue=Hue;
            using(var b=new LinearGradientBrush(field,Color.White,Hsv(h,1,1),0f)) g.FillRectangle(b,field);
            using(var b=new LinearGradientBrush(field,Color.FromArgb(0,0,0,0),Color.Black,90f)) g.FillRectangle(b,field);
            using(var b=new LinearGradientBrush(hue,Color.Red,Color.Red,90f)) {
                b.InterpolationColors=new ColorBlend(7) { Colors=new[]{Color.Red,Color.Yellow,Color.Lime,Color.Cyan,Color.Blue,Color.Magenta,Color.Red},
                    Positions=new[]{0f,1f/6,2f/6,.5f,4f/6,5f/6,1f}};
                g.FillRectangle(b,hue);
            }
            g.SmoothingMode=SmoothingMode.AntiAlias;
            int x=(int)Math.Round(s*(field.Width-1)),y=(int)Math.Round((1-v)*(Height-1));
            int pos=Math.Max(2,Math.Min(Height-3,(int)Math.Round(h*(Height-1))));
            int r=UI.S(6);
            using(var p=new Pen(Color.Black,UI.S(4)))
            using(var w=new Pen(Color.White,UI.S(2))) {
                foreach(var pen in new[]{p,w}) {
                    g.DrawEllipse(pen,x-r,y-r,2*r,2*r);
                    g.DrawLine(pen,hue.Left,pos,hue.Right,pos);
                }
            }
        }
        void Pick(Point p) {
            double row=Math.Max(0,Math.Min(1,p.Y/(Height-1.0)));
            if(drag==1){s=Math.Max(0,Math.Min(1,p.X/(Field.Width-1.0)));v=1-row;}
            else if(drag==2) h=row;
            else return;
            Invalidate();if(Changed!=null) Changed(Hsv(h,s,v));
        }
        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            if(e.Button!=MouseButtons.Left) return;
            drag=Field.Contains(e.Location)?1:Hue.Contains(e.Location)?2:0;
            Capture=drag!=0;Pick(e.Location);
        }
        protected override void OnMouseMove(MouseEventArgs e) {base.OnMouseMove(e);if(Capture) Pick(e.Location);}
        protected override void OnMouseCaptureChanged(EventArgs e) {if(!Capture)drag=0;base.OnMouseCaptureChanged(e);}
        protected override void OnMouseUp(MouseEventArgs e) {drag=0;Capture=false;base.OnMouseUp(e);}
    }

    sealed class Editor : Window {
        public readonly Color[] Values;
        readonly Picker picker=new Picker();
        readonly TextBox hex=new TextBox();
        readonly Label status=new Label();
        readonly Tile[] fields=new Tile[4];
        readonly Tile apply;
        int selected;
        bool writing;
        public Editor(Rectangle owner,Palette source) {
            Values=Colors.Parts(source);
            Text=L.Editor;
            ClientSize=new Size(S(408),S(442));
            PlaceInside(Screen.FromRectangle(owner).WorkingArea,owner.Left+(owner.Width-Width)/2,owner.Top+(owner.Height-Height)/2);
            Put(Text,12,8,207,32,19,true,UI.Text);
            var titles=new[]{L.Accent,L.Background,L.Cards,L.Text};
            for(int i=0;i<4;i++) {
                int index=i;
                var tab=new Tile("field",titles[i],L.English
                    ? Box(new[]{14,103,220,309}[i],48,new[]{85,113,85,85}[i],36)
                    : Box(14+i*96,48,92,36));
                tab.Click+=delegate {SelectField(index);};
                Controls.Add(tab);fields[i]=tab;
            }
            picker.Bounds=Box(14,96,380,155);
            picker.Changed=delegate(Color c) {Values[selected]=c;UpdateHex();};
            Controls.Add(picker);
            Put("HEX",12,258,41,34,13,true,UI.Sub);
            hex.Font=UI.Font(16,true);hex.BackColor=UI.Card;hex.ForeColor=UI.Text;
            hex.BorderStyle=BorderStyle.None;hex.MaxLength=7;
            hex.AccessibleName=L.Hex;hex.Bounds=Box(58,264,90,25);
            hex.TextChanged+=delegate {
                if(writing)return;
                Color val;
                if(!Colors.Parse(hex.Text,out val)) {status.Text=L.Invalid;apply.Enabled=false;return;}
                Values[selected]=val;picker.Set(val);Preview();
            };
            Controls.Add(hex);
            status.Font=UI.Font(12,false);status.TextAlign=ContentAlignment.MiddleRight;
            status.Bounds=Box(151,256,244,36);Controls.Add(status);
            var reset=new Tile("normal",L.Reset,Box(14,390,90,38));
            reset.Click+=delegate {Array.Copy(Colors.Parts(Colors.Windows()),Values,4);SelectField(0);};
            var cancel=new Tile("normal",L.Cancel,Box(177,390,94,38)){DialogResult=DialogResult.Cancel};
            apply=new Tile("save",L.Save,Box(280,390,114,38)){DialogResult=DialogResult.OK};
            Controls.AddRange(new Control[]{reset,cancel,apply});AcceptButton=apply;CancelButton=cancel;
            SelectField(0);
        }
        void SelectField(int i) {
            selected=i;picker.Set(Values[i]);UpdateHex();
        }
        void UpdateHex() {
            writing=true;hex.Text=Colors.Hex(Values[selected]);writing=false;Preview();
        }
        void Preview() {
            for(int i=0;i<4;i++) {
                fields[i].Selected=i==selected;
                fields[i].Swatch=Values[i];fields[i].Invalidate();
            }
            var p=Colors.Compose(Values,false);
            bool readable=Colors.Contrast(p.Text,p.Bg)>=2.5 && Colors.Contrast(p.Text,p.Card)>=2.5;
            apply.Enabled=true;
            status.Text=!readable?L.Contrast:Colors.Contrast(p.Accent,p.Active)<2?L.AccentContrast:L.Preview;
            status.ForeColor=readable?UI.Sub:UI.Text;
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);var p=Colors.Compose(Values,false);var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            UI.Rect(g,p.Bg,Box(14,298,380,80),10);
            UI.Rect(g,p.Card,Box(23,307,362,62),8);
            UI.DrawIcon(g,"phones",p.Accent,S(37),S(325),1.1f);
            UI.Label(g,L.Phones,15,true,p.Text,S(76),S(313),S(231),S(24),0);
            UI.Label(g,L.Output,13,false,p.Sub,S(76),S(337),S(228),S(22),0);
            UI.Label(g,"62%",14,true,p.Accent,S(288),S(320),S(45),S(34),0);
            UI.DrawIcon(g,"check",p.Accent,S(344),S(326),0.9f);
        }
    }
}
