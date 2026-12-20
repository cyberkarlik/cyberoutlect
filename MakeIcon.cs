using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class MakeIcon {
    static void Main() {
        var sizes=new[]{16,20,24,32,40,48,64,128,256};
        using(var file = new BinaryWriter(File.Create("cyberoutlect.ico"))) {
            file.Write((short)0); file.Write((short)1); file.Write((short)sizes.Length);
            int off=6+16*sizes.Length;
            foreach (int size in sizes) {
                using(var b=new Bitmap(size,size))
                using(var g=Graphics.FromImage(b))
                using(var data=new MemoryStream())
                using(var disc=new SolidBrush(Color.FromArgb(242,246,251)))
                using(var ink=new SolidBrush(Color.FromArgb(5,9,15)))
                using(var path=new GraphicsPath()) {
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                    g.ScaleTransform(size/64f,size/64f);
                    g.FillEllipse(ink,0,0,64,64);
                    g.FillEllipse(disc,1.8f,1.8f,60.4f,60.4f);
                    // Cat ears, a curved headset band, and the two rounded earcups.
                    using(var band=new Pen(ink,size<24?4.6f:3.7f)) {
                        g.DrawArc(band,10.5f,8,43,48,178,184);
                    }
                    path.AddBezier(16,35,16,30,17,28,19,25);
                    path.AddBezier(19,25,18,22,18,18,19,16);
                    path.AddBezier(19,16,23,17,26,19,28,21);
                    path.AddBezier(28,21,30,20,34,20,36,21);
                    path.AddBezier(36,21,38,19,41,17,45,16);
                    path.AddBezier(45,16,46,18,46,22,45,25);
                    path.AddBezier(45,25,47,28,48,30,48,35);
                    path.AddBezier(48,35,48,43,42,49,32,49);
                    path.AddBezier(32,49,22,49,16,43,16,35);
                    path.CloseFigure();g.FillPath(ink,path);
                    for(int i=0;i<2;i++) {
                        float x=i==0?6:51;
                        g.FillEllipse(ink,x,27,7,7);
                        g.FillRectangle(ink,x,30,7,10);
                        g.FillEllipse(ink,x,36,7,7);
                    }
                    if(size>=24) {
                        using(var mic=new Pen(ink,3.3f)) {
                            mic.EndCap=LineCap.Round;
                            g.DrawBezier(mic,54,39,54,49,44,54,34,54);
                        }
                        g.FillEllipse(ink,28,51,10,6);
                    }
                    b.Save(data,ImageFormat.Png);
                    file.Write((byte)size);file.Write((byte)size);file.Write((short)0);
                    file.Write((short)1);file.Write((short)32);
                    file.Write((int)data.Length);file.Write(off);
                    long pos=file.BaseStream.Position; file.BaseStream.Position=off;
                    file.Write(data.ToArray());off+=(int)data.Length;
                    file.BaseStream.Position=pos;
                }
            }
        }
    }
}
