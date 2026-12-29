using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;

namespace CatsAndRat
{
    // Geometry is in logical pixels. All artwork, including the taskbar icon,
    // is drawn locally so the game has no dependencies on an asset directory.
    class Art
    {
        protected static Color C(int rgb, int alpha = 255)
        {
            return Color.FromArgb(alpha, (rgb>>16)&255, (rgb>>8)&255, rgb&255);
        }
        protected static void Setup(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighSpeed;
        }
        protected static GraphicsPath Shape(string data)
        {
            var p = new GraphicsPath();
            string[] parts = data.Split(new[] {' ',','},StringSplitOptions.RemoveEmptyEntries);
            int i = 0;
            Func<float> n = delegate { return float.Parse(parts[i++],CultureInfo.InvariantCulture); };
            float x=0,y=0;
            while (i < parts.Length)
            {
                string cmd = parts[i++];
                if (cmd=="M") { p.StartFigure(); x=n(); y=n(); }
                else if (cmd=="L") { float a=n(),b=n(); p.AddLine(x,y,a,b); x=a; y=b; }
                else if (cmd=="C")
                {
                    float a=n(),b=n(),c=n(),d=n(),e=n(),f=n();
                    p.AddBezier(x,y,a,b,c,d,e,f); x=e; y=f;
                }
                else if (cmd=="Z") p.CloseFigure();
                else throw new FormatException(cmd);
            }
            return p;
        }
        protected static GraphicsPath Round(float x, float y, float w, float h, float r)
        {
            var p = new GraphicsPath();
            if (r <= 0) { p.AddRectangle(new RectangleF(x,y,w,h)); return p; }
            float d = Math.Min(Math.Min(w,h),2*r);
            p.AddArc(x,y,d,d,180,90); p.AddArc(x+w-d,y,d,d,270,90);
            p.AddArc(x+w-d,y+h-d,d,d,0,90); p.AddArc(x,y+h-d,d,d,90,90);
            p.CloseFigure();
            return p;
        }
        protected static Pen PenOf(Color c, float w)
        {
            return new Pen(c,w) { LineJoin=LineJoin.Round, StartCap=LineCap.Round, EndCap=LineCap.Round };
        }
        protected static void Fill(Graphics g, GraphicsPath p, Color c)
        {
            using (var b = new SolidBrush(c)) g.FillPath(b,p);
        }
        protected static void Stroke(Graphics g, GraphicsPath p, Color c, float w)
        {
            using (var pen = PenOf(c,w)) g.DrawPath(pen,p);
        }
        protected static void Line(Graphics g, Color c, float w, params float[] xy)
        {
            var pts = new PointF[xy.Length/2];
            for (int j=0; j<pts.Length; j++) pts[j]=new PointF(xy[2*j],xy[2*j+1]);
            using (var pen = PenOf(c,w)) g.DrawLines(pen,pts);
        }
        protected static void Tint(Graphics g, GraphicsPath p, Color top, Color bottom)
        {
            RectangleF bounds = p.GetBounds(); bounds.Inflate(1,1);
            using (var b = new LinearGradientBrush(bounds,top,bottom,90f)) g.FillPath(b,p);
        }
        protected static void Box(Graphics g,float x,float y,float w,float h,float r,Color c)
        {
            using (var p = Round(x,y,w,h,r)) Fill(g,p,c);
        }
        protected static void Oval(Graphics g,float x,float y,float rx,float ry,Color c)
        {
            using (var b = new SolidBrush(c)) g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
        }
        protected static void Ring(Graphics g,float x,float y,float r,Color c,float width)
        {
            using (var pen=PenOf(c,width)) g.DrawEllipse(pen,x-r,y-r,2*r,2*r);
        }
        protected static void Glow(Graphics g, float x, float y, float r, Color c)
        {
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(x-r,y-r,r*2,r*2);
                using (var b=new PathGradientBrush(p))
                {
                    b.CenterColor=c; b.SurroundColors=new[] { Color.FromArgb(0,c) };
                    g.FillPath(b,p);
                }
            }
        }
        protected static void Paint(Graphics g,string path, Color c)
        {
            using (var p=Shape(path)) Fill(g,p,c);
        }
        protected static void Ink(Graphics g,string path, Color c, float width)
        {
            using (var p=Shape(path)) Stroke(g,p,c,width);
        }
        protected static void Star(Graphics g, float x, float y, float r, Color color)
        {
            var s=g.Save(); g.TranslateTransform(x,y); g.ScaleTransform(r,r);
            Paint(g,"M 0 -1 C 0.15 -0.24 0.2 -0.18 0.8 0 C 0.2 0.17 0.14 0.25 0 1 C -0.15 0.25 -0.22 0.17 -0.8 0 C -0.22 -0.18 -0.15 -0.24 0 -1 Z",color);
            g.Restore(s);
        }
        protected static void Paw(Graphics g,float x,float y,float size,float angle,Color c)
        {
            var s=g.Save(); g.TranslateTransform(x,y); g.RotateTransform(angle); g.ScaleTransform(size/40,size/40);
            Paint(g,"M -14 9 C -13 4 -6 -3 0 -3 C 6 -3 13 4 14 9 C 16 18 8 17 3 15 C -3 13 -8 19 -13 15 C -15 14 -15 11 -14 9 Z",c);
            Oval(g,-6,-12,4.4f,6.3f,c); Oval(g,6,-12,4.4f,6.3f,c);
            g.RotateTransform(-24); Oval(g,-14,-10,4.2f,5.6f,c);
            g.RotateTransform(48); Oval(g,14,-10,4.2f,5.6f,c);
            g.Restore(s);
        }
        static void Eye(Graphics g, float x, float y, bool mouse)
        {
            float r = mouse ? 5.35f : 5.85f;
            Oval(g,x,y,r,7.4f,C(0x271e31));
            Oval(g,x+0.3f,y+4,r*0.68f,2.1f,C(0x83544a,160));
            Oval(g,x-1.6f,y-3,2,2,C(0xffffff));
            Oval(g,x+2.5f,y+2,0.9f,0.9f,C(0xffeee0));
        }
        static void Smile(Graphics g, float y, bool mouse)
        {
            var s=g.Save(); g.TranslateTransform(0,y);
            Color ink=C(0x422838);
            Ink(g,"M -7 3 C -7 8 -1 8 0 3 C 1 8 7 8 7 3 M 0 0 L 0 3",ink,2);
            using (var p=Shape("M -4 -1 C -4.8 -4 -0.8 -4.4 0 -4.4 C 2 -4.4 5 -4 4 -1 C 3 1 1 2.7 0 2.7 C -1 2.7 -3 1 -4 -1 Z"))
            {
                Fill(g,p,mouse ? C(0xe26b80) : C(0x733437));
                Stroke(g,p,ink,1.2f);
            }
            Oval(g,-1,-2.5f,1.6f,0.7f,C(0xffc6bc));
            g.Restore(s);
        }
        static void Cat(Graphics g,int coat)
        {
            int[] tops={0xffc357,0x48546d,0xfff5de,0xb3c4da};
            int[] bottoms={0xfb8234,0x242941,0xffd6a1,0x7186a6};
            int[] marks={0xd85a25,0x272c42,0xd5803b,0x435979};
            Color marking=C(marks[coat]), ink=C(0x492c36);
            using (var head=Shape("M -39 -9 C -41 -15 -41 -38 -36 -40 C -31 -43 -19 -35 -12 -29 C -4 -31 4 -31 12 -29 C 20 -36 31 -43 36 -40 C 41 -38 41 -15 39 -8 C 51 20 33 37 0 37 C -33 37 -51 20 -39 -9 Z"))
            {
                Stroke(g,head,C(0xfff7e9),9.7f);
                Tint(g,head,C(tops[coat]),C(bottoms[coat]));
                var s=g.Save(); g.SetClip(head,CombineMode.Intersect);
                if (coat==2)
                {
                    Paint(g,"M -48 -42 L 16 -46 C -18 -28 -10 8 -46 12 Z",C(0xf18d41));
                    Paint(g,"M 46 -44 L 0 -43 C 14 -21 16 -2 45 1 Z",C(0x4b4452));
                    Oval(g,38,16,13,12,C(0xee8741));
                }
                if (coat==0 || coat==3)
                {
                    Paint(g,"M -5 -33 C -5 -5 5 -5 5 -33 Z M -17 -31 C -14 -8 -7 -10 -10 -32 Z M 17 -31 C 14 -8 7 -10 10 -32 Z",marking);
                    Paint(g,"M -44 -7 C -26 -4 -29 2 -44 0 Z M -44 2 C -25 3 -27 10 -44 10 Z M 44 -7 C 26 -4 29 2 44 0 Z M 44 2 C 25 3 27 10 44 10 Z",marking);
                }
                if (coat==1)
                    Paint(g,"M 0 -19 C 8 -16 2 8 42 14 L 38 40 L -40 40 L -42 14 C -2 8 -8 -16 0 -19 Z",C(0xfff5df));
                else
                    Paint(g,"M 0 6 C 19 5 16 19 38 22 L 29 42 L -32 42 L -38 22 C -15 19 -20 5 0 6 Z",C(0xfff5df));
                Ink(g,"M -41 14 C -30 45 30 45 41 14",C(0x8d4b34,45),8);
                g.Restore(s);
                Stroke(g,head,coat==3 || coat==1 ? C(0x2b2740) : ink,2.6f);
            }
            for (int sign=-1;sign<=1;sign+=2)
            {
                var s=g.Save(); g.ScaleTransform(sign,1);
                Paint(g,"M 20 -25 C 24 -29 32 -34 34 -33 C 36 -31 36 -21 35 -15 C 31 -20 26 -23 20 -25 Z",C(0xff9391));
                Ink(g,"M 35 -19 C 35 -31 35 -34 33 -33 C 30 -33 27 -31 24 -29",C(0xc15361),1.6f);
                Oval(g,24,11,6.4f,3.7f,C(0xff8681,coat==1?180:157));
                Ink(g,"M 29 12 L 44 9 M 30 16 L 43 18",coat==1 ? C(0xffedd5) : C(0x5d3440),1.8f);
                g.Restore(s);
                if (coat==1) Oval(g,16*sign,3,7.4f,8.55f,C(0xffda87));
                Eye(g,16*sign,3,false);
            }
            Smile(g,11,false);
        }
        static void Mouse(Graphics g)
        {
            Color dark=C(0x352f51);
            using (var head=Shape("M -36 4 C -58 -10 -44 -44 -22 -38 C -13 -36 -10 -31 -8 -25 C -4 -26 4 -26 8 -25 C 10 -31 13 -36 22 -38 C 44 -44 58 -10 36 4 C 41 26 20 39 0 39 C -20 39 -41 26 -36 4 Z"))
            {
                Stroke(g,head,C(0xfff9ea),9.5f);
                Tint(g,head,C(0xe2e0ff),C(0x9595c4));
                Stroke(g,head,dark,2.7f);
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                Oval(g,26*sign,-17,13.7f,14.6f,C(0xd96c8c));
                Oval(g,26*sign,-15.5f,13.4f,12.9f,C(0xff9eb1));
                Oval(g,28*sign,-19,7.2f,6.5f,C(0xffb4bd));
            }
            using (var face=Shape("M -36 5 C -31 -12 -18 -25 0 -25 C 18 -25 31 -12 36 5 C 41 26 20 39 0 39 C -20 39 -41 26 -36 5 Z"))
            {
                Tint(g,face,C(0xe1deff),C(0xabaedd));
                Stroke(g,face,dark,2.6f);
            }
            Paint(g,"M 0 8 C 9 8 14 22 31 21 C 18 43 -18 43 -31 21 C -14 22 -9 8 0 8 Z",C(0xfff7eb));
            Ink(g,"M -8 -24 C -5 -29 -1 -29 1 -29 M 0 -24 C 2 -28 5 -28 8 -28",dark,2.3f);
            for(int sign=-1;sign<=1;sign+=2)
            {
                Eye(g,14*sign,4,true);
                Oval(g,22*sign,12,5.8f,3.3f,C(0xff879a,188));
                Line(g,dark,1.7f,24*sign,16,42*sign,12);
                Line(g,dark,1.7f,24*sign,19,41*sign,22);
            }
            Box(g,-3.7f,19,7.4f,7,2,C(0x90607a)); Box(g,-3,19,6,6,1.5f,Color.White);
            Smile(g,14,true);
        }
        public static Bitmap Sticker(int id, int size)
        {
            var bmp = new Bitmap(size,size,PixelFormat.Format32bppPArgb);
            using (var g=Graphics.FromImage(bmp))
            {
                Setup(g); g.TranslateTransform(size/2f,size/2f+size/100f);
                g.ScaleTransform(size/104f,size/104f);
                if (id==4) Mouse(g); else Cat(g,id);
            }
            return bmp;
        }
    }
}
