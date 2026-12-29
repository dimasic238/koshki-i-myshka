using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CatsAndRat
{
    partial class Scene
    {
        void Option(Graphics g,Interaction state,ActionId id,string text,bool selected)
        {
            RectangleF r=Interaction.Area(id);
            float cx=r.X+r.Width/2;
            bool hover=state.Hot==id || state.Focus==id;
            bool side=id==ActionId.HumanMouse || id==ActionId.HumanCats;
            using(var p=Round(r.X,r.Y,r.Width,r.Height,side?15:12))
            {
                if(selected) Tint(g,p,C(hover?0x50688e:0x405d89),C(0x263f68));
                else Fill(g,p,C(hover?0x334e79:0x112442));
                Stroke(g,p,selected?gold:hover?sky:C(0x49668b),selected?2.6f:1.5f);
            }
            if(id==ActionId.HumanMouse) Face(g,4,cx,r.Y+39,65);
            if(id==ActionId.HumanCats) {Face(g,3,cx-20,r.Y+34,52);Face(g,0,cx+17,r.Y+44,58);}
            if(side && selected)
            {
                float x=r.Right-14,y=r.Y+14;
                Oval(g,x,y,9,9,gold);
                Line(g,navy,2,x-4,y,x-1,y+3,x+4,y-3);
            }
            Label(g,text,cx,r.Y+(side?85:22),side?18:16,selected?gold:white,true,true);
        }
        void Options(Graphics g,Interaction state)
        {
            Card(g,Panel,234,Width,283,23);
            Label(g,"Выберите сторону",Mid,258,21,white,true,true);
            Option(g,state,ActionId.HumanMouse,"За мышку",state.OptionMode==Mode.Mouse);
            Option(g,state,ActionId.HumanCats,"За кошек",state.OptionMode==Mode.Cats);
            Icon(g,"bot",Panel+43,425,23,gold);
            Label(g,"Уровень компьютера",Mid+14,425,18,white,true,true);
            for(int i=0;i<3;i++)
                Option(g,state,ActionId.Easy+i,levels[i],(int)state.OptionLevel==i);
            string action=state.KeepGame ? "Продолжить" : state.Editing ? "Начать заново" : "Начать игру";
            Button(g,state,ActionId.Start,action,"play",true);
            if(state.Started) Button(g,state,ActionId.Back,"Отмена","return",false);
            else Button(g,state,ActionId.Rules,"Правила","book",false);
        }
        void Rules(Graphics g,Interaction state)
        {
            Label(g,"Правила игры",W/2,166,32,white,true,true);
            Face(g,4,348,252,78);
            Label(g,"Мышка ходит первой",405,213,21,gold,true);
            Label(g,"Ходите по диагонали вверх или вниз.",405,244,17.5f,white);
            Label(g,"Чтобы выиграть, доберитесь до любой",405,268,17.5f,white);
            Label(g,"свободной клетки верхнего ряда.",405,292,17.5f,white);
            Face(g,0,348,369,75);
            Label(g,"Кошки идут только вниз",405,330,21,gold,true);
            Label(g,"За ход передвиньте одну кошку вниз",405,359,17.5f,white);
            Label(g,"по диагонали. Кошки побеждают,",405,383,17.5f,white);
            Label(g,"когда у мышки не остаётся ходов.",405,407,17.5f,white);
            Line(g,C(0x506587),1,309,432,795,432);
            Label(g,"За ход можно пройти одну свободную клетку.",W/2,455,18,sky,true,true);
            Label(g,"Брать фигуры и прыгать через них нельзя.",W/2,481,18,sky,false,true);
            Button(g,state,ActionId.GotIt,"Понятно","play",true);
        }
        void Dialog(Graphics g,Interaction state)
        {
            using (var b=new SolidBrush(C(0x06132b,165))) g.FillRectangle(b,g.VisibleClipBounds);
            Card(g,275,121,554,478,28);
            bool hover=state.Hot==ActionId.Close || state.Focus==ActionId.Close;
            Oval(g,797,158,18,18,C(hover?0x526b90:0x2d4569));
            Icon(g,"cross",797,158,20,hover?white:sky);
            Rules(g,state);
        }
    }
}
