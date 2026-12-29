using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CatsAndRat
{
    partial class Scene
    {
        // Hand-lettered Cyrillic title. Round caps keep the silhouette readable
        // even when the game is scaled down to a small laptop screen.
        static GraphicsPath Lettering(string word,float[] widths,float[] turns,int gap)
        {
            var result=new GraphicsPath();
            float x=0;
            for(int i=0;i<word.Length;i++)
            {
                string path="";
                switch(word[i])
                {
                    case 'К': path="M 0 -15 L 0 47 M 39 -15 L 4 19 L 41 47"; break;
                    case 'о': path="M 20 1 C 47 1 47 47 20 47 C -7 47 -7 1 20 1 Z"; break;
                    case 'ш': path="M 0 1 L 0 44 C 14 45 40 45 54 44 L 54 1 M 27 2 L 27 44"; break;
                    case 'к': path="M 0 2 L 0 47 M 35 1 L 4 23 L 36 47"; break;
                    case 'и': path="M 0 1 L 0 46 C 12 36 27 17 38 1 L 38 46"; break;
                    case 'м': path="M 0 46 L 6 1 L 27 34 L 47 1 L 53 46"; break;
                    case 'ы': path="M 0 1 L 0 45 C 19 49 32 44 32 32 C 32 21 19 17 0 22 M 56 1 L 56 46"; break;
                    case 'а': path="M 38 2 L 38 46 M 38 22 C 38 -6 0 -8 0 24 C 0 55 38 54 38 22 Z"; break;
                }
                if(path.Length>0)
                {
                    using(var p=Shape(path))
                    using(var m=new Matrix())
                    {
                        float dist=(i-(word.Length-1)/2f);
                        m.Translate(x,dist*dist*1.1f); m.RotateAt(turns[i],new PointF(widths[i]/2,25));
                        p.Transform(m); result.AddPath(p,false);
                    }
                }
                x+=widths[i]+gap;
            }
            return result;
        }
        static void Word(Graphics g,GraphicsPath p,float y,float width,float scaleY,bool yellow)
        {
            var s=g.Save();
            RectangleF rect=p.GetBounds();
            g.TranslateTransform(Mid,y);
            g.ScaleTransform(width/rect.Width,scaleY);
            g.TranslateTransform(-rect.Left-rect.Width/2,-rect.Top);
            var lower=g.Save(); g.TranslateTransform(0,6);
            Stroke(g,p,C(0x0a1730,140),31);
            g.Restore(lower);
            lower=g.Save();g.TranslateTransform(0,3.5f);
            Stroke(g,p,C(0x0e1b38),31);
            g.Restore(lower);
            Stroke(g,p,C(0x0e1b38),30);
            lower=g.Save();g.TranslateTransform(0,3.5f);
            Stroke(g,p,C(yellow?0xc86323:0x9daacc),20);
            g.Restore(lower);
            var bounds=rect; bounds.Inflate(16,16);
            using(var brush=new LinearGradientBrush(bounds,C(yellow?0xffeb88:0xffffff),C(yellow?0xffaf35:0xffefd0),90f))
            using(var pen=new Pen(brush,19) { StartCap=LineCap.Round,EndCap=LineCap.Round, LineJoin=LineJoin.Round })
                g.DrawPath(pen,p);
            g.Restore(s);
        }
        static void Title(Graphics g)
        {
            Paw(g,757,72,34,-24,C(0xffb94f));
            Star(g,783,43,7,C(0xffdd87)); Star(g,1025,101,6,C(0xffea97));
            using(var p=Lettering("Кошки",new float[]{41,40,54,36,38},new float[]{-7,-4,0,4,7},27))
                Word(g,p,62,237,0.96f,true);
            using(var p=Lettering("и мышка",new float[]{38,0,53,56,54,36,38},new float[]{-7,0,-4,2,0,5,7},27))
                Word(g,p,150,290,0.91f,false);
            Star(g,738,218,7,C(0xffe28b)); Star(g,1049,222,5,C(0xffd989));
        }
    }
}
