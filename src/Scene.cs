using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace CatsAndRat
{
    partial class Scene : Art
    {
        public const int W=1104, H=720, Left=44, Top=32, Edge=24, Tile=76;
        public const int BX=Left+Edge, BY=Top+Edge, Grid=Tile*8, Frame=Grid+Edge*2;
        public const int Panel=740, Width=320, Mid=Panel+Width/2;
        public static PointF Center(int index)
        {
            return new PointF(BX+Tile*(Position.X(index)+0.5f), BY+Tile*(Position.Y(index)+0.5f));
        }
        public static int Hit(float x,float y)
        {
            return Position.At((int)Math.Floor((x-BX)/Tile),(int)Math.Floor((y-BY)/Tile));
        }
        static void Pine(Graphics g,float x,float y,float height,Color color, Random random)
        {
            var s=g.Save(); g.TranslateTransform(x,y); g.ScaleTransform(height/100,height/100);
            using (var b=new SolidBrush(color))
            {
                g.FillRectangle(b,-1.7f,-82,3.4f,85);
                for(int i=0;i<6;i++)
                {
                    float a=4+i*2.55f+random.Next(3), t=-100+i*10.7f, k=21+i*1.8f;
                    g.FillPolygon(b,new[] { new PointF(0,t),new PointF(a*0.54f,t+k*0.58f),
                      new PointF(a*0.84f,t+k*0.78f),new PointF(a*0.66f,t+k*0.76f),
                      new PointF(a,t+k),new PointF(a*0.4f,t+k*0.91f),new PointF(a*0.48f,t+k),
                      new PointF(0,t+k*0.91f),new PointF(-a*1.08f,t+k*1.06f),
                      new PointF(-a*0.7f,t+k*0.83f),new PointF(-a*0.96f,t+k*0.88f),
                      new PointF(-a*0.46f,t+k*0.52f) });
                }
            }
            g.Restore(s);
        }
        static void Leaf(Graphics g,float x,float y,float h,float angle,Color c)
        {
            var s=g.Save(); g.TranslateTransform(x,y); g.RotateTransform(angle);
            g.ScaleTransform(h/80,h/80);
            Paint(g,"M 0 0 C -18 -34 -13 -61 0 -80 C 14 -51 13 -22 0 0 Z",c);
            Paint(g,"M 0 0 C -18 -34 -13 -61 0 -80 Z",C(0x5894a2,32));
            g.Restore(s);
        }
        static void Night(Graphics g, RectangleF view)
        {
            float lo=view.Left-2, hi=view.Right+2;
            using (var b = new LinearGradientBrush(new RectangleF(lo,view.Top-8,view.Width+4,view.Height+16),
                C(0x132446),C(0xfeae84),90f))
            {
                b.InterpolationColors = new ColorBlend {
                    Colors=new[] {C(0x101e40),C(0x233c69),C(0x63649b),C(0xf5a58e),C(0x684677)},
                    Positions=new float[] {0,0.36f,0.57f,0.76f,1}
                };
                g.FillRectangle(b,lo,view.Top-2,view.Width+4,view.Height+4);
            }
            var rng=new Random(82);
            for (int i=0;i<(hi-lo)*0.21f;i++)
            {
                float x=lo+(float)rng.NextDouble()*(hi-lo), y=view.Top+(float)rng.NextDouble()*(405-view.Top);
                float r=rng.Next(5,19)*0.1f;
                Oval(g,x,y,r,r,C(0xfff6df,rng.Next(72,223)));
                if(i%23==0) Star(g,x,y,r*3.2f,C(0xfff1be,180));
            }
            Glow(g,1060,61,68,C(0xfce2ab,32));
            Paint(g,"M 1065 37 C 1046 49 1054 75 1079 72 C 1066 89 1038 79 1039 58 C 1039 46 1052 36 1065 37 Z",C(0xffecb0));
            Star(g,1076,50,5,C(0xffeeab)); Star(g,1030,30,3.2f,C(0xfff5de));
            for (int i=0;i<15;i++)
            {
                float x=lo+(float)rng.NextDouble()*(hi-lo), y=rng.Next(305,465);
                float r=rng.Next(32,115);
                Box(g,x,y,r,4,2,C(0xffdecb,34)); Box(g,x+r*0.4f,y+8,r*0.9f,2,1,C(0xffdbbf,35));
            }
            for(int layer=0;layer<4;layer++)
            {
                int[] col={0x545386,0x333c6c,0x1b3056,0x122443};
                Color c=C(col[layer]);
                var points=new System.Collections.Generic.List<PointF>();
                float y=0;
                for(float x=lo-90;x<hi+150;x+=10)
                {
                    float q=(float)(Math.Sin(x*0.013+layer*4.2)*34+Math.Sin(x*0.031+layer*2.3)*13);
                    y=467+layer*54+q+rng.Next(-3,4);
                    points.Add(new PointF(x,y));
                    if(layer>0) Pine(g,x,y+7,rng.Next(12,37)*layer*0.96f,c,rng);
                }
                points.Add(new PointF(hi+150,view.Bottom+8));points.Add(new PointF(lo-90,view.Bottom+8));
                using(var b=new SolidBrush(c)) g.FillPolygon(b,points.ToArray());
            }
            for (float x=lo-100; x<hi+190;x+=92)
                if (x < Left+15 || x>W-20) Pine(g,x,725,rng.Next(270,480),C(0x0f203e),rng);
            Pine(g,1101,715,396,C(0x0e203d),rng); Pine(g,1083,748,299,C(0x101d34),rng);
            Pine(g,9,700,470,C(0x10223f),rng); Pine(g,711,707,183,C(0x11213e),rng);
            for(float x=lo-40;x<hi+80;x+=11)
            {
                float y=H+20+(float)Math.Sin(x/49)*21;
                if(x<40 || x>W-35) y-=50;
                Leaf(g,x,y,rng.Next(26,105),rng.Next(-66,67),C(0x162e49));
                Leaf(g,x,y+16,rng.Next(34,94),rng.Next(-57,64),C(0x0c1b35));
            }
            Box(g,lo,H+8,hi-lo,Math.Max(view.Bottom-H,1),0,C(0x0c1b35));
            for(int i=0;i<(hi-lo)/19;i++)
            {
                float x=(float)rng.NextDouble()*(hi-lo)+lo, y=rng.Next(461,729);
                Glow(g,x,y,10,C(0xffcc6e,55)); Oval(g,x,y,1.6f,1.6f,C(0xffdf81,220));
            }
        }
        static void Plank(Graphics g,float x,float y,float size,float radius,int a,int b)
        {
            using (var p=Round(x,y,size,size,radius)) Tint(g,p,C(a),C(b));
        }
        static void Board(Graphics g)
        {
            var save=g.Save();
            g.TranslateTransform(Left,Top);
            for(int i=13;i>0;i-=2) Box(g,-i,7-i,Frame+i*2,Frame+i*2,28+i,C(0x040e24,15));
            Plank(g,-2,-2,Frame+4,29,0x3d2330,0x26192b);
            Plank(g,0,-1,Frame,27,0xffdea2,0xb86636);
            Plank(g,2,2,Frame-4,25,0xec9b52,0xad572c);
            Plank(g,4,4,Frame-8,23,0xffc578,0xe19350);
            Plank(g,5,5,Frame-10,22,0xf1ad61,0xc4733e);
            var rng=new Random(42);
            for(int side=0;side<4;side++)
            {
                var s=g.Save(); g.TranslateTransform(Frame/2,Frame/2); g.RotateTransform(side*90);
                g.TranslateTransform(-Frame/2,-Frame/2);
                for (int i=0;i<17;i++)
                {
                    int x=rng.Next(22,Frame-74), y=rng.Next(6,20), len=Math.Min(rng.Next(45,230),Frame-22-x);
                    using(var pen=PenOf(i%2==0 ? C(0x8f3d20,46) : C(0xffdd94,71),rng.Next(7,19)*0.1f))
                        g.DrawBezier(pen,x,y,x+len*0.53f,y+4,x+len*0.7f,y-4,x+len,y);
                }
                Oval(g,15,16,5.3f,5.3f,C(0xffd683));
                Oval(g,15,15,5.3f,5.3f,C(0x884426));
                Oval(g,15,14.4f,3.7f,3.7f,C(0xffc661));
                Oval(g,14.5f,13.3f,2.5f,1.5f,C(0xffed96));
                g.Restore(s);
            }
            Plank(g,18,18,Frame-36,13,0xe68e41,0xffcc79);
            Plank(g,20,20,Frame-40,12,0x633322,0x8d492b);
            Plank(g,22,22,Frame-44,10,0x382728,0x623023);
            for(int i=0;i<4;i++)
            {
                int x=Edge+Tile+Tile/2+Tile*2*i;
                Line(g,C(0x8c4225),6,x-6,14,x,8,x+6,14);
                Line(g,C(0xffde84),3,x-6,14,x,8,x+6,14);
            }
            g.TranslateTransform(Edge,Edge);
            using(var p=Round(0,0,Grid,Grid,7))
            {
                g.SetClip(p,CombineMode.Intersect);
                g.SmoothingMode=SmoothingMode.None;
                using(var light=new LinearGradientBrush(new RectangleF(-1,-1,Grid+2,Grid+2),C(0xffedc7),C(0xf5d5a2),70f))
                using(var deep=new LinearGradientBrush(new RectangleF(-1,-1,Grid+2,Grid+2),C(0x549794),C(0x31686e),70f))
                {
                    g.FillRectangle(light,-1,-1,Grid+2,Grid+2);
                    for(int r=0;r<8;r++) for(int c=1-r%2;c<8;c+=2)
                        g.FillRectangle(deep,c*Tile,r*Tile,Tile,Tile);
                }
                for (int i=1;i<8;i++)
                {
                    Line(g,C(0x3c211e,25),1,0,i*Tile,Grid,i*Tile);
                    Line(g,C(0x3c211e,25),1,i*Tile,0,i*Tile,Grid);
                }
                g.SmoothingMode=SmoothingMode.AntiAlias;
                for (int i=0;i<10;i++) Stroke(g,p,C(0x341224,6),i*2+1);
            }
            g.Restore(save);
        }
        // Add a very fine paper grain to the cached artwork, never to text or controls.
        static void Grain(Bitmap image)
        {
            var data=image.LockBits(new Rectangle(Point.Empty,image.Size),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
            try
            {
                byte[] row=new byte[image.Width*4];
                uint v=97;
                for(int y=0;y<image.Height;y++)
                {
                    IntPtr address=IntPtr.Add(data.Scan0,y*data.Stride);
                    Marshal.Copy(address,row,0,row.Length);
                    for(int j=0;j<row.Length;j+=4)
                    {
                        v=unchecked(v*1664525+1013904223);
                        int n=(int)(v>>29)-3;
                        for(int ch=j;ch<j+3;ch++) row[ch]=(byte)Math.Max(0,Math.Min(255,row[ch]+n));
                    }
                    Marshal.Copy(row,0,address,row.Length);
                }
            }
            finally { image.UnlockBits(data); }
        }
        public static float Scale(Size size) { return Math.Min((float)size.Width/W,(float)size.Height/H); }
        public static void Fit(Graphics g,Size size)
        {
            float scale=Scale(size);
            g.TranslateTransform((size.Width-W*scale)/2f,(size.Height-H*scale)/2f);
            g.ScaleTransform(scale,scale);
            Setup(g);
        }
        public static Bitmap Background(Size size)
        {
            var bmp=new Bitmap(size.Width,size.Height,PixelFormat.Format32bppPArgb);
            using (Graphics g=Graphics.FromImage(bmp))
            {
                Fit(g,size);
                Night(g,g.VisibleClipBounds);
                Board(g);
                Title(g);
            }
            Grain(bmp);
            return bmp;
        }
    }
}
