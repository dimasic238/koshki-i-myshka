using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace CatsAndRat
{
    class InterfaceTests
    {
        static void Check(bool ok,string what)
        {
            if(!ok) throw new Exception(what);
        }
        static void Click(Interaction ui,PointF target)
        {
            ui.Down(target); ui.Up(target);
        }
        static void Click(Interaction ui,ActionId id)
        {
            RectangleF rect=Interaction.Area(id);
            Click(ui,new PointF(rect.X+rect.Width/2,rect.Y+rect.Height/2));
        }
        static void Settle(Interaction ui)
        {
            for(int n=0;n<500 && (ui.Game.Computer || ui.Flying);n++)
            {
                ui.Tick(ui.Now+500);
                Thread.Sleep(2);
            }
            Check(!ui.Flying && !ui.Game.Computer,"Computer didn't return control");
        }
        static void Render(Scene scene,Interaction ui,int w,int h)
        {
            using(var bmp=new Bitmap(w,h))
            using(var g=Graphics.FromImage(bmp)) scene.Draw(g,bmp.Size,ui);
        }
        [STAThread]
        static void Main()
        {
            using(var scene=new Scene())
            {
                var ui=new Interaction();
                Render(scene,ui,1104,720);
                Check(ui.Page==Page.New && !ui.Started && ui.OptionLevel==Level.Medium,"Startup choice");
                Click(ui,Scene.Center(27));
                Check(ui.Game.Count==0 && !ui.OnBoard,"No movement before choosing sides");
                Click(ui,ActionId.Rules);
                Click(ui,ActionId.GotIt);
                Check(ui.Page==Page.New,"Rules before game");
                Click(ui,ActionId.HumanMouse); Click(ui,ActionId.Easy); Click(ui,ActionId.Start);
                Check(ui.Started && ui.Game.Mode==Mode.Mouse && ui.Game.Level==Level.Easy,"Easy mouse");
                Click(ui,Scene.Center(27)); Settle(ui);
                Check(ui.Game.Count==2 && ui.Game.Board.Mouse==27,"Mouse opening");
                Click(ui,ActionId.Undo);
                Check(ui.Game.Count==0 && ui.Selected==31,"Single player undo");
                Click(ui,ActionId.New);
                Render(scene,ui,1104,720);
                Click(ui,ActionId.HumanCats); Click(ui,ActionId.Hard); Click(ui,ActionId.Start);
                Settle(ui);
                Check(ui.Game.Count==1 && ui.Game.Board.Mouse==27 && ui.Game.Level==Level.Hard,"Cats opening");
                ui.Down(Scene.Center(8)); ui.MovePointer(Scene.Center(12)); ui.Up(Scene.Center(12));
                Settle(ui);
                Check(ui.Game.Count==3 && ui.Game.CatPlaces()[1]==12,"Drag");
                ui.Key(Keys.Z,true,false);
                Check(ui.Game.Count==1 && !ui.Game.CanUndo && ui.Game.CatPlaces()[1]==8,"Undo as cats");
                Click(ui,ActionId.Settings); Click(ui,ActionId.Medium); Click(ui,ActionId.Start);
                Check(ui.Game.Count==1 && ui.Game.Level==Level.Medium && ui.Game.Mode==Mode.Cats,"Change level during game");
                Click(ui,ActionId.Rules);
                Render(scene,ui,795,521);
                Click(ui,ActionId.GotIt);
                Check(ui.Page==Page.Board && !ui.Game.Board.MouseTurn,"Rules");
                ui.Key(Keys.F2,false,false); Click(ui,ActionId.Back);
                Check(ui.Game.Count==1 && ui.Page==Page.Board,"Cancel new game");
                Check(Scene.Center(31).X==Scene.BX+38 && Scene.Center(31).Y==Scene.BY+570,"Bottom left");
                Check(Scene.Hit(Scene.BX+38,Scene.BY+38)==-1,"Unplayable top left");
                Check(Scene.Hit(Scene.BX+114,Scene.BY+38)==24,"Cat at second square from left");
                for(int i=0;i<32;i++)
                {
                    PointF a=Scene.Center(i); Check(Scene.Hit(a.X,a.Y)==i,"Square mapping");
                }
                for(int side=0;side<2;side++) for(int level=0;level<3;level++)
                {
                    Click(ui,ActionId.New);
                    Click(ui,side==0 ? ActionId.HumanMouse : ActionId.HumanCats);
                    Click(ui,ActionId.Easy+level);
                    Click(ui,ActionId.Start); Settle(ui);
                    Check((int)ui.Game.Level==level && (int)ui.Game.Mode==side,"Mode and difficulty");
                    while(ui.Game.Board.Winner==Side.None)
                    {
                        Check(ui.Game.Board.MouseTurn==(side==0),"Human plays selected side");
                        Move move=Computer.Pick(ui.Game.Board,Level.Hard);
                        if(ui.Selected!=move.From) Click(ui,Scene.Center(move.From));
                        Click(ui,Scene.Center(move.To));
                        Check(ui.Flying,"Human step"); Settle(ui);
                        Check(ui.Game.Count<72,"End of game");
                    }
                    Render(scene,ui,1280,720);
                    Click(ui,ActionId.Undo);
                    Check(ui.Game.Board.Winner==Side.None,"Undo final move");
                }
                Click(ui,ActionId.Settings); Click(ui,ActionId.HumanMouse); Click(ui,ActionId.Start);
                Check(ui.Game.Count==0 && ui.Selected==31,"Reset");
                ui.Key(Keys.Up,false,false); ui.Key(Keys.Up,false,false);
                Check(ui.CursorSquare==27,"Keyboard up");
            }
            Console.WriteLine("Interface, direction, level change and six full player/AI combinations passed");
        }
    }
}
