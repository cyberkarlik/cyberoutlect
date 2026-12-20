using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Zvuk {
    sealed class Palette {
        public readonly string Id,Name;
        public readonly Color Bg,Card,Hover,Accent,Text,Sub,Active,Over,Line;
        public Palette(string id,string name,int bg,int card,int hover,int accent,int text,int sub,int active,int over,int line) {
            Id=id;Name=name;Bg=UI.C(bg);Card=UI.C(card);Hover=UI.C(hover);Accent=UI.C(accent);
            Text=UI.C(text);Sub=UI.C(sub);Active=UI.C(active);Over=UI.C(over);Line=UI.C(line);
        }
    }
    static class UI {
        public static float Scale=1;
        public static int S(int n) { return (int)Math.Round(n*Scale); }
        public static Color C(int rgb) { return Color.FromArgb(unchecked((int)0xff000000)|rgb); }
        public static Palette[] Themes=CreateThemes();
        public static Palette[] CreateThemes() {return new Palette[]{
            new Palette("dark",L.Dark,0x191d24,0x242a34,0x303744,0x67e6ce,0xf5f7fb,0xb2bfcd,0x183a3c,0x215155,0x414956),
            new Palette("light",L.Light,0xeef2f7,0xffffff,0xdfe7f3,0x135bbe,0x152036,0x495c71,0xddeaff,0xcddfff,0xc2cddb),
            new Palette("violet",L.Purple,0x1b1629,0x2a233e,0x3c3153,0xccafff,0xf9f6ff,0xc4b9d8,0x402c60,0x513b76,0x51436a),
            new Palette("mono",L.Mono,0x090a0d,0x1b1d21,0x282b30,0xf7f8fa,0xf7f8fa,0xc0c3ca,0x34383e,0x42464e,0x474b53)
        };}
        public static Palette Current=Themes[0];
        public static void SetTheme(string id) { Current=id=="system"?Colors.Windows():id=="custom"?Colors.Custom():(Array.Find(Themes,p=>p.Id==id)??Themes[0]); }
        public static Color Bg {get{return Current.Bg;}}
        public static Color Card {get{return Current.Card;}}
        public static Color Hover {get{return Current.Hover;}}
        public static Color Teal {get{return Current.Accent;}}
        public static Color Text {get{return Current.Text;}}
        public static Color Sub {get{return Current.Sub;}}
        public static Color Active {get{return Current.Active;}}
        public static Font Font(int size,bool bold) {
            return new Font(bold?"Segoe UI Semibold":"Segoe UI",size*Scale,FontStyle.Regular,GraphicsUnit.Pixel);
        }
        public static void Rect(Graphics g,Color color,Rectangle r,int radius) {
            int d=S(radius*2);
            using(var path=new GraphicsPath())
            using(var b=new SolidBrush(color)) {
                path.AddArc(r.X,r.Y,d,d,180,90); path.AddArc(r.Right-d,r.Y,d,d,270,90);
                path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);path.AddArc(r.X,r.Bottom-d,d,d,90,90);
                path.CloseFigure();g.FillPath(b,path);
            }
        }
        public static void Label(Graphics g,string value,int size,bool bold,Color color,
                                 int x,int y,int w,int h,TextFormatFlags align) {
            using(var font=Font(size,bold)) TextRenderer.DrawText(g,value,font,new Rectangle(x,y,w,h),color,
                TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|
                TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|align);
        }
        public static void DrawIcon(Graphics g,string name,Color color,int x,int y,float scale) {
            var state=g.Save();
            g.TranslateTransform(x,y);g.ScaleTransform(Scale*scale,Scale*scale);
            using(var p=new Pen(color,1.8f)) {
                p.StartCap=LineCap.Round;p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
                switch(name) {
                    case "bt":
                        g.DrawLines(p,new[]{new Point(5,6),new Point(17,17),new Point(11,22),new Point(11,2),new Point(17,7),new Point(5,18)});break;
                    case "phones":
                        g.DrawArc(p,3,3,18,18,180,180);g.DrawRectangle(p,3,12,4,8);g.DrawRectangle(p,17,12,4,8);break;
                    case "screen":
                        g.DrawRectangle(p,2,4,20,13);g.DrawLine(p,12,17,12,21);g.DrawLine(p,8,21,16,21);break;
                    case "digital":
                        g.DrawRectangle(p,3,5,18,14);g.DrawLine(p,8,10,16,10);g.DrawLine(p,10,14,14,14);break;
                    case "hide":
                        g.DrawBezier(p,2,12,7,3,17,3,22,12);
                        g.DrawBezier(p,2,12,7,21,17,21,22,12);
                        g.DrawEllipse(p,9,9,6,6);g.DrawLine(p,3,3,21,21);break;
                    case "pencil":
                        g.DrawPolygon(p,new[]{new Point(4,16),new Point(16,4),new Point(20,8),new Point(8,20),new Point(3,21)});
                        g.DrawLine(p,13,7,17,11);break;
                    case "check":
                        p.Width=2.6f;g.DrawLines(p,new[]{new Point(4,12),new Point(10,18),new Point(21,6)});break;
                    case "mute":
                        g.DrawPolygon(p,new[]{new Point(2,9),new Point(6,9),new Point(11,4),new Point(11,20),new Point(6,15),new Point(2,15)});
                        g.DrawLine(p,16,9,22,15);g.DrawLine(p,16,15,22,9);break;
                    case "exit":
                        g.DrawArc(p,3,3,18,18,-54,288);g.DrawLine(p,12,2,12,12);break;
                    case "undo":
                        g.DrawLines(p,new[]{new Point(9,4),new Point(3,10),new Point(9,16)});
                        g.DrawLine(p,3,10,15,10);g.DrawArc(p,10,10,10,10,-90,180);break;
                    default:
                        g.DrawRectangle(p,5,2,14,20);g.DrawEllipse(p,8,11,8,8);g.DrawEllipse(p,11,6,2,2);break;
                }
            }
            g.Restore(state);
        }
    }

    sealed class Tile : Button {
        public DeviceInfo Item;
        public Palette Sample;
        public Color Swatch;
        public bool Selected,On;
        public string Kind;
        public Action Edit;
        public Action<Point> Options;
        bool hot,overEdit,pressedEdit;
        public Tile(string kind,string name,Rectangle bounds) {
            Kind=kind; Text=name;AccessibleName=name; Bounds=bounds;
            Cursor=Cursors.Hand;DoubleBuffered=true;
            FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;UseVisualStyleBackColor=false;
            BackColor=UI.Bg;ForeColor=UI.Text;
        }
        protected override void OnMouseEnter(EventArgs e) { hot=true;Invalidate();base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot=overEdit=false;Invalidate();base.OnMouseLeave(e); }
        protected override void OnMouseMove(MouseEventArgs e) {
            bool edit=Edit!=null && e.X>=Width-UI.S(42);
            if(edit!=overEdit) { overEdit=edit;Invalidate(); }
            base.OnMouseMove(e);
        }
        protected override void OnMouseDown(MouseEventArgs e) {
            pressedEdit=Edit!=null && e.Button==MouseButtons.Left && e.X>=Width-UI.S(42);
            base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            pressedEdit=false;
            if(Options!=null && e.Button==MouseButtons.Right && ClientRectangle.Contains(e.Location)) Options(PointToScreen(e.Location));
        }
        protected override void OnClick(EventArgs e) {
            var mouse=e as MouseEventArgs;
            if(Edit!=null && (pressedEdit || (mouse!=null && mouse.X>=Width-UI.S(42)))) Edit();
            else base.OnClick(e);
        }
        protected override void OnKeyDown(KeyEventArgs e) {
            if(Options!=null && (e.KeyCode==Keys.Apps || e.KeyData==(Keys.Shift|Keys.F10))) {
                e.Handled=true;Options(PointToScreen(new Point(Width/2,Height/2)));return;
            }
            if(Edit!=null && e.KeyCode==Keys.F2) {e.Handled=true; Edit();return;}
            base.OnKeyDown(e);
        }
        static int S(int n) {return UI.S(n);}
        protected override void OnPaint(PaintEventArgs ev) {
            var g=ev.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(UI.Bg);
            bool hover=hot || (Focused && ShowFocusCues);
            var area=new Rectangle(0,0,Width-1,Height-1);
            if(Kind=="field") {
                UI.Rect(g,Selected?UI.Active:hover?UI.Hover:UI.Card,area,7);
                using(var b=new SolidBrush(Swatch)) g.FillEllipse(b,S(7),S(11),S(14),S(14));
                using(var p=new Pen(UI.Sub,1)) g.DrawEllipse(p,S(7),S(11),S(14),S(14));
                UI.Label(g,Text,12,true,Selected?UI.Teal:UI.Text,S(26),0,Width-S(27),Height,0);
                if(Selected) using(var p=new Pen(UI.Teal,S(2))) g.DrawLine(p,S(10),Height-S(2),Width-S(10),Height-S(2));
            } else if(Sample!=null) {
                UI.Rect(g,hover?UI.Hover:Selected?UI.Active:UI.Card,area,9);
                UI.Rect(g,Sample.Bg,new Rectangle(S(10),S(8),S(53),S(32)),6);
                UI.Rect(g,Sample.Accent,new Rectangle(S(18),S(16),S(9),S(16)),4);
                UI.Rect(g,Sample.Text,new Rectangle(S(31),S(16),S(9),S(16)),4);
                UI.Rect(g,Sample.Sub,new Rectangle(S(44),S(16),S(9),S(16)),4);
                UI.Label(g,Text,14,true,Selected?UI.Teal:UI.Text,S(76),0,Width-S(118),Height,0);
                if(Selected) UI.DrawIcon(g,"check",UI.Teal,Width-S(35),S(14),0.8f);
            } else if(Item!=null) {
                UI.Rect(g,Selected?(hover?UI.Current.Over:UI.Active):hover?UI.Hover:UI.Card,area,10);
                UI.DrawIcon(g,Item.Symbol,Selected?UI.Teal:UI.Text,S(14),S(18),1);
                int textEnd=Width-S(124);
                UI.Label(g,Text,15,true,Selected?UI.Teal:UI.Text,S(51),S(7),textEnd-S(51),S(23),0);
                UI.Label(g,Item.Detail,12,false,UI.Sub,S(51),S(29),Width-S(99),S(21),0);
                string percent=Item.E.Percent<0?"":Item.E.Percent+"%";
                UI.Label(g,percent,13,false,Selected?UI.Teal:UI.Sub,Width-S(121),S(7),S(46),S(23),TextFormatFlags.Right);
                if(Item.E.Muted==true) UI.DrawIcon(g,"mute",UI.Sub,Width-S(67),S(10),0.73f);
                else if(Selected) UI.DrawIcon(g,"check",UI.Teal,Width-S(67),S(10),0.75f);
                if(overEdit) UI.Rect(g,UI.Current.Line,new Rectangle(Width-S(38),S(13),S(32),S(32)),7);
                UI.DrawIcon(g,"pencil",overEdit?UI.Text:UI.Sub,Width-S(31),S(20),0.72f);
            } else {
                bool save=Kind=="save";
                if(hover || save || Kind=="normal") UI.Rect(g,save?UI.Teal:hover?UI.Hover:UI.Card,area,8);
                if(Kind=="auto") {
                    UI.Rect(g,On?UI.Teal:UI.C(0x586371),new Rectangle(S(8),S(10),S(32),S(18)),9);
                    using(var brush=new SolidBrush(On?Colors.Ink(UI.Teal):Color.White)) g.FillEllipse(brush,S(On?25:11),S(13),S(12),S(12));
                    UI.Label(g,Text,13,false,UI.Text,S(50),0,Width-S(53),Height,0);
                } else if(Kind=="exit" || Kind=="undo" || Kind=="pencil" || Kind=="hide") {
                    UI.DrawIcon(g,Kind,UI.Sub,S(9),S(10),0.75f);
                    UI.Label(g,Text,13,false,UI.Text,S(34),0,Width-S(36),Height,0);
                } else if(Kind=="restore") {
                    UI.Rect(g,hover?UI.Hover:UI.Card,area,8);
                    UI.Label(g,Text,14,true,UI.Text,S(12),S(3),Width-S(110),S(22),0);
                    UI.Label(g,AccessibleDescription,12,false,UI.Sub,S(12),S(24),Width-S(110),S(20),0);
                    UI.Label(g,L.Restore,13,true,UI.Teal,Width-S(90),0,S(80),Height,TextFormatFlags.HorizontalCenter);
                } else UI.Label(g,Text,13,save,save?Colors.Ink(UI.Teal):UI.Text,0,0,Width,Height,TextFormatFlags.HorizontalCenter);
            }
            if(!Enabled) using(var veil=new SolidBrush(Color.FromArgb(120,UI.Bg))) g.FillRectangle(veil,area);
            if(Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(area,-3,-3),UI.Text,UI.Bg);
        }
    }
}
