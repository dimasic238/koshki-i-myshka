using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CatsAndRat
{
    partial class Scene : IDisposable
    {
        readonly Bitmap[] faces=new Bitmap[5];
        readonly FontFamily ui=new FontFamily("Segoe UI");
        Bitmap backdrop;
        readonly Color white=C(0xfff9e9), sky=C(0xc5d9ef), gold=C(0xffcf62), navy=C(0x102343);
        readonly string[] levels={"Лёгкий","Средний","Сложный"};
        public Scene()
        {
            for(int i=0;i<faces.Length;i++) faces[i]=Sticker(i,320);
        }
        public void Dispose()
        {
            if(backdrop!=null) backdrop.Dispose();
            foreach(Bitmap image in faces) image.Dispose();
            ui.Dispose();
        }
        void Label(Graphics g,string text,float x,float y,float size,Color c,bool bold=false,bool center=false)
        {
            using(var font=new Font(ui,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
            using(var brush=new SolidBrush(c))
            using(var format=(StringFormat)StringFormat.GenericTypographic.Clone())
            {
                format.LineAlignment=StringAlignment.Center;
                format.Alignment=center?StringAlignment.Center:StringAlignment.Near;
                g.DrawString(text,font,brush,new PointF(x,y),format);
            }
        }
        void Face(Graphics g,int kind,float x,float y,float width, bool shadow=true)
        {
            if(shadow)
            {
                Oval(g,x,y+width*0.26f,width*0.395f,width*0.211f,C(0x112039,60));
                Oval(g,x,y+width*0.30f,width*0.343f,width*0.18f,C(0x112039,60));
            }
            g.DrawImage(faces[kind],x-width/2,y-width/2,width,width);
        }
        void TileMark(Graphics g,int i,Color c,Color edge,float line=2,float inset=3)
        {
            PointF a=Center(i);
            using(var path=Round(a.X-Tile/2+inset,a.Y-Tile/2+inset,Tile-2*inset,Tile-2*inset,10))
            {
                Fill(g,path,c);
                if(line>0) Stroke(g,path,edge,line);
            }
        }
        void Pieces(Graphics g,Interaction state)
        {
            Match game=state.Game;
            Position board=game.Board;
            bool can=state.OnBoard;
            int active=can ? state.Selected : -1;
            if(game.Count!=0)
            {
                PointF from=Center(game.Last.From);
                TileMark(g,game.Last.From,C(0xffdd70,38),Color.Transparent,0,0);
                PointF to=Center(game.Last.To);
                float direction=(float)(Math.Atan2(to.Y-from.Y,to.X-from.X)*180/Math.PI)+90;
                Paw(g,from.X,from.Y,29,direction,C(0xffefb5,115));
                if(!state.Flying && active!=game.Last.To)
                    TileMark(g,game.Last.To,C(0xffe684,53),C(0xffdf89,130),1.7f);
            }
            if(can && active>=0)
            {
                TileMark(g,active,C(0xffd66d,70),C(0xffdb65),3.8f,3);
                uint targets=board.Targets(active);
                while(targets!=0)
                {
                    int to=Position.Take(ref targets);
                    bool hover=state.Over==to || state.CursorSquare==to;
                    var a=Center(to);
                    if(hover) TileMark(g,to,C(0xffdc78,72),C(0xffe99c),2.4f);
                    Glow(g,a.X,a.Y,30,C(0xffcc57,93));
                    Ring(g,a.X,a.Y,hover?16:13,C(0xffedab),2.4f);
                    Oval(g,a.X,a.Y,hover?9:6.2f,hover?9:6.2f,C(0xffda66));
                }
            }
            if (can && state.Over>=0 && board.Targets(state.Over)!=0 && state.Over!=active && !state.Dragging)
                TileMark(g,state.Over,C(0x9ee7d8,65),C(0xfff1b5,205));
            if(can && state.CursorSquare>=0)
                TileMark(g,state.CursorSquare,C(0xffffff,13),Color.White,2.1f,7);
            if(board.Winner==Side.Mouse && !state.Flying)
                TileMark(g,board.Mouse,C(0xffdc67,100),gold,4);
            int[] cats=game.CatPlaces();
            int moving=-1;
            for(int id=0;id<=4;id++)
            {
                int i=id==4 ? board.Mouse:cats[id];
                if ((state.Flying && state.Flight.To==i) || (state.Dragging && state.Drag==i))
                { moving=id; continue; }
                PointF a=Center(i);
                float w=i==active?66:69;
                float rise=can && state.Over==i && board.Targets(i)!=0 ? 2:0;
                Face(g,id,a.X,a.Y-rise,w+rise);
            }
            if(moving>=0)
            {
                if(state.Dragging) Face(g,moving,state.Pointer.X,state.Pointer.Y-4,76);
                else
                {
                    PointF a=Center(state.Flight.From),b=Center(state.Flight.To);
                    float f=state.Progress;
                    float lift=4*f*(1-f); float t=f*f*(3-2*f);
                    float x=a.X+(b.X-a.X)*t,y=a.Y+(b.Y-a.Y)*t;
                    Oval(g,x,y+21,24-lift*5,11-lift*3,C(0x122643,65));
                    Face(g,moving,x,y-lift*12,69+lift*6,false);
                }
            }
            if(state.Notice!=null)
            {
                Box(g,BX+102,BY+Grid-61,Grid-204,45,22,C(0x122140,238));
                Label(g,state.Notice,BX+Grid/2,BY+Grid-39,18,white,true,true);
            }
        }
        static void Icon(Graphics g,string name,float x,float y,float size,Color color)
        {
            var saved=g.Save(); g.TranslateTransform(x,y); g.ScaleTransform(size/24,size/24);
            switch(name)
            {
                case "return":
                    Ink(g,"M -3 -9 L -10 -2 L -3 5 M -9 -2 L 2 -2 C 7 -2 10 2 10 8",color,2.45f);
                    break;
                case "new":
                    Ink(g,"M -10 -9 L -10 -2 L -3 -2 M -10 -2 C -8 -10 2 -13 8 -6 C 14 2 5 15 -5 9 C -7 8 -9 6 -9 5",color,2.5f);
                    break;
                case "book":
                    Ink(g,"M 0 -6 C -3 -8 -7 -9 -11 -8 L -11 8 C -7 7 -3 8 0 10 C 3 8 7 7 11 8 L 11 -8 C 7 -9 3 -8 0 -6 Z M 0 -6 L 0 10",color,2.1f);
                    break;
                case "play":
                    Paint(g,"M -6 -9 C -6 -11 -4 -12 -2 -10 L 10 -2 C 12 -1 12 1 10 2 L -2 10 C -4 12 -6 11 -6 9 Z",color);
                    break;
                case "cross": Line(g,color,2.4f,-7,-7,7,7); Line(g,color,2.4f,-7,7,7,-7); break;
                case "bot":
                    using(var p=Round(-10,-6,20,15,4)) Stroke(g,p,color,2);
                    Line(g,color,2,0,-7,0,-10); Oval(g,0,-10,1.7f,1.7f,color);
                    Line(g,color,2.4f,-4,0,-4,2); Line(g,color,2.4f,4,0,4,2);
                    Line(g,color,2,-12,0,-12,3); Line(g,color,2,12,0,12,3); break;
                case "gear":
                    Ring(g,0,0,8,color,2.6f); Ring(g,0,0,3,color,2);
                    for (int i=0;i<8;i++) { Line(g,color,3.4f,0,-8,0,-10); g.RotateTransform(45); }
                    break;
            }
            g.Restore(saved);
        }
        void Card(Graphics g,float x,float y,float w,float h,float radius)
        {
            Box(g,x,y+5,w,h,radius,C(0x0b1735,130));
            using(var p=Round(x,y,w,h,radius))
            {
                Tint(g,p,C(0x1d345b,248),C(0x142548,250));
                Stroke(g,p,C(0x617ba4,220),1.6f);
            }
        }
        void Button(Graphics g,Interaction state,ActionId id,string text,string icon,bool primary,bool enabled=true)
        {
            RectangleF r=Interaction.Area(id);
            bool hot=enabled && (state.Hot==id || state.Focus==id);
            float press=hot && state.Pressed==id ? 3:0;
            float x=r.X,y=r.Y+press,w=r.Width,h=r.Height,cy=y+h/2-1;
            Box(g,x-1,y+3-press,w+2,h+4,18,C(0x0b1430,175));
            Box(g,x,y+5-press,w,h,17,primary ? C(0xbc672a) : C(0x101e3c));
            using(var p=Round(x,y,w,h,17))
            {
                if(primary) Tint(g,p,C(hot?0xffec96:0xffdc74),C(hot?0xffbf47:0xffad39));
                else if(!enabled) Tint(g,p,C(0x2b3d5e),C(0x223353));
                else Tint(g,p,C(hot?0x496794:0x364f7c),C(hot?0x354f7d:0x253d67));
                Stroke(g,p,primary?C(0xffeb99):C(enabled?(hot?0xa3c9ec:0x6f8eb8):0x455e81),1.8f);
            }
            Color ink=primary ? C(0x512d26) : enabled ? white : C(0x93a8c4);
            float fontSize=primary?24:21;
            float tw;
            using(var font=new Font(ui,fontSize,FontStyle.Bold,GraphicsUnit.Pixel))
                tw=g.MeasureString(text,font,1000,StringFormat.GenericTypographic).Width;
            Icon(g,icon,x+w/2-tw/2-6,cy+1,primary?25:23,ink);
            Label(g,text,x+w/2+18,cy,fontSize,ink,true,true);
        }
        void Status(Graphics g,Interaction state)
        {
            Match game=state.Game;
            Position board=game.Board;
            bool mouse=board.MouseTurn;
            Side result=board.Winner;
            Card(g,Panel,246,Width,188,24);
            if (result!=Side.None)
            {
                bool win=result==Side.Mouse;
                if(win) Face(g,4,Mid,289,73);
                else for(int i=0;i<4;i++) Face(g,i,Mid-88+i*59,289+(i==0||i==3?4:0),60);
                bool victory=win==(game.Mode==Mode.Mouse);
                Label(g,victory?"Вы победили!":"Вы проиграли",Mid,352,27,gold,true,true);
                Label(g,win?"Мышка добралась до края":"У мышки нет ходов",Mid,391,19,white,false,true);
                return;
            }
            float x=Panel+54;
            Oval(g,x,301,37,37,C(0x0b1d3b));
            Ring(g,x,301,37,C(0x5a729c),1.6f);
            if(mouse) Face(g,4,x,301,65);
            else Face(g,0,x,301,66);
            Label(g,game.Computer?(mouse?"Ход мышки":"Ход кошек"):"Ваш ход",Panel+105,279,26,white,true);
            string a,b;
            if(game.Computer) { a="Компьютер"; b="выбирает ход…"; }
            else if(mouse) { a="Доберитесь до"; b="верхнего ряда"; }
            else { a="Заприте мышку,"; b="двигаясь вниз"; }
            Label(g,a,Panel+106,310,17.5f,sky);
            Label(g,b,Panel+106,332,17.5f,sky);
            bool hot=state.Hot==ActionId.Settings || state.Focus==ActionId.Settings;
            if(hot) Box(g,Panel+6,358,Width-12,70,17,C(0x6aa1d4,44));
            Line(g,C(0x728fba,126),1.3f,Panel+21,354,Panel+Width-21,354);
            Icon(g,"bot",Panel+40,393,27,gold);
            Label(g,game.Mode==Mode.Mouse?"Вы за мышку":"Вы за кошек",Panel+69,381,18.5f,white,true);
            Label(g,levels[(int)game.Level]+" уровень",Panel+69,405,16,sky);
            Icon(g,"gear",Panel+Width-35,394,23,hot?gold:sky);
        }
        void Controls(Graphics g,Interaction state)
        {
            Status(g,state);
            bool end=state.Game.Board.Winner!=Side.None;
            Button(g,state,end?ActionId.Again:ActionId.New,"Новая игра","new",true);
            Button(g,state,ActionId.Undo,"Отменить ход","return",false,state.Game.CanUndo);
            Button(g,state,ActionId.Rules,"Правила","book",false);
        }
        static void Confetti(Graphics g,float progress)
        {
            var r=new Random(801);
            int[] palette={0xff8875,0xffd856,0x72daca,0xfff3d0,0xb6aaff};
            for (int i=0;i<75;i++)
            {
                float t=progress-r.Next(0,28)*0.01f;
                if(t<0) continue;
                float x=r.Next(30,W-30)+55*(float)Math.Sin(t*6+i);
                float y=t*(r.Next(890,1440))-13;
                var s=g.Save();
                g.TranslateTransform(x,y);g.RotateTransform(i*26+480*t);
                Box(g,-4,-6,8,12,2,C(palette[i%palette.Length],(int)(240*(1-progress*progress))));
                g.Restore(s);
            }
        }
        public void Draw(Graphics g,Size size,Interaction state)
        {
            if(size.Width<=0 || size.Height<=0) return;
            if(backdrop==null || backdrop.Size!=size)
            {
                if(backdrop!=null) backdrop.Dispose();
                backdrop=Background(size);
            }
            g.DrawImageUnscaled(backdrop,0,0);
            var save=g.Save();
            Fit(g,size);
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            Pieces(g,state);
            if(state.Page==Page.New || !state.Started) Options(g,state);
            else Controls(g,state);
            float finish=(state.Now-state.FinishTime)/1800f;
            if(state.Page==Page.Board && finish>=0 && finish<1) Confetti(g,finish);
            if(state.Page==Page.Rules) Dialog(g,state);
            g.Restore(save);
        }
    }
}
