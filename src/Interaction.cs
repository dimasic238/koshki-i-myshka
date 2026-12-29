using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CatsAndRat
{
    enum Page { Board, New, Rules }
    enum ActionId { None, New, Undo, Rules, Settings, Back, Close, HumanMouse, HumanCats,
                    Easy, Medium, Hard, Start, GotIt, Again }

    class Interaction
    {
        public Match Game = new Match(Mode.Mouse,Level.Medium);
        public Page Page=Page.New;
        public bool Started { get; private set; }
        public bool Editing { get; private set; }
        public bool KeepGame { get {return Editing && OptionMode==Game.Mode;} }
        public Mode OptionMode=Mode.Mouse;
        public Level OptionLevel=Level.Medium;
        public int Selected=31, Over=-1, CursorSquare=-1;
        public int Drag=-1;
        public PointF Pointer;
        public bool Dragging;
        public ActionId Hot, Pressed, Focus;
        public Move Flight = new Move(-1,-1);
        public float Progress=1;
        public bool Flying { get {return Progress<1;} }
        public string Notice;
        public long FinishTime=-10000;
        public long Now;
        long moveStart, waitUntil, noticeEnd;
        Task<Move> reply;
        PointF origin;
        bool wasSelected;
        public bool OnBoard { get {return Page==Page.Board && !Flying && !Game.Computer && Game.Board.Winner==Side.None;} }

        public IEnumerable<ActionId> Actions()
        {
            if(Page==Page.Board)
            {
                if(Game.Board.Winner==Side.None) yield return ActionId.Settings;
                yield return Game.Board.Winner==Side.None ? ActionId.New : ActionId.Again;
                if(Game.CanUndo) yield return ActionId.Undo;
                yield return ActionId.Rules;
            }
            else if(Page==Page.New)
            {
                yield return ActionId.HumanMouse; yield return ActionId.HumanCats;
                yield return ActionId.Easy; yield return ActionId.Medium; yield return ActionId.Hard;
                yield return ActionId.Start;
                yield return Started ? ActionId.Back : ActionId.Rules;
            }
            else { yield return ActionId.GotIt; yield return ActionId.Close; }
        }
        public static RectangleF Area(ActionId id)
        {
            switch(id)
            {
                case ActionId.Settings: return new RectangleF(Scene.Panel,354,Scene.Width,80);
                case ActionId.New:
                case ActionId.Again: return new RectangleF(Scene.Panel,463,Scene.Width,61);
                case ActionId.Undo: return new RectangleF(Scene.Panel,544,Scene.Width,55);
                case ActionId.Back:
                case ActionId.Rules: return new RectangleF(Scene.Panel,618,Scene.Width,55);
                case ActionId.Close: return new RectangleF(775,136,44,44);
                case ActionId.HumanMouse:
                case ActionId.HumanCats: return new RectangleF(Scene.Panel+14+((int)id-(int)ActionId.HumanMouse)*152,285,140,108);
                case ActionId.Easy:
                case ActionId.Medium:
                case ActionId.Hard: return new RectangleF(Scene.Panel+13+((int)id-(int)ActionId.Easy)*100,455,94,46);
                case ActionId.Start: return new RectangleF(Scene.Panel,539,Scene.Width,61);
                case ActionId.GotIt: return new RectangleF(309,513,486,58);
                default: return RectangleF.Empty;
            }
        }
        public ActionId ActionAt(PointF point)
        {
            foreach (ActionId id in Actions()) if(Area(id).Contains(point)) return id;
            return ActionId.None;
        }
        public bool Pointing
        {
            get
            {
                return Hot!=ActionId.None || Dragging || (OnBoard && Over>=0 &&
                    (Game.Board.Targets(Over)!=0 || Game.Board.Legal(new Move(Selected,Over))));
            }
        }
        void CancelPress()
        {
            Drag=-1; Dragging=false; Pressed=ActionId.None;
        }
        void ResetInput()
        {
            CancelPress(); Focus=Hot=ActionId.None; Over=CursorSquare=-1;
            Notice=null;
        }
        void Ready()
        {
            Selected = OnBoard && Game.Board.MouseTurn ? Game.Board.Mouse : -1;
            waitUntil=Now+440;
            if (Game.Board.Winner!=Side.None) FinishTime=Now;
            else FinishTime=-10000;
            if (Game.Computer)
            {
                Position pos=Game.Board;
                Level level=Game.Level;
                reply=Task.Factory.StartNew(delegate { return Computer.Pick(pos,level); });
            }
        }
        void Play(Move move)
        {
            if (!Game.Play(move)) return;
            reply=null; CancelPress(); Selected=-1; Hot=Focus=ActionId.None;
            Notice=null; Flight=move; Progress=0; moveStart=Now;
        }
        public bool Tick(long time)
        {
            Now=time;
            if (Page!=Page.Board) return false;
            bool redraw=false;
            if (Flying)
            {
                Progress = Math.Min(1f,(Now-moveStart)/220f);
                if(!Flying)
                {
                    Ready();
                    if(CursorSquare>=0 && OnBoard) CursorSquare=Game.Board.MouseTurn?Game.Board.Mouse:Game.CatPlaces()[0];
                }
                redraw=true;
            }
            if (Game.Computer && reply!=null && Now>=waitUntil && reply.IsCompleted)
            {
                var answer = reply.Status==TaskStatus.RanToCompletion ? reply.Result : Game.Board.Moves()[0];
                Play(answer); redraw=true;
            }
            if(Notice!=null && Now>=noticeEnd) { Notice=null; redraw=true; }
            return redraw || (Now-FinishTime<1850);
        }
        public void Do(ActionId id)
        {
            ResetInput();
            switch(id)
            {
                case ActionId.New:
                case ActionId.Again:
                case ActionId.Settings:
                    Editing=id==ActionId.Settings;
                    OptionMode=Game.Mode; OptionLevel=Game.Level; Page=Page.New; break;
                case ActionId.Undo:
                    if(!Game.CanUndo) break;
                    reply=null; Progress=1; Game.Undo(); Ready(); break;
                case ActionId.Rules: Page=Page.Rules; break;
                case ActionId.HumanMouse: OptionMode=Mode.Mouse; break;
                case ActionId.HumanCats: OptionMode=Mode.Cats; break;
                case ActionId.Easy: OptionLevel=Level.Easy; break;
                case ActionId.Medium: OptionLevel=Level.Medium; break;
                case ActionId.Hard: OptionLevel=Level.Hard; break;
                case ActionId.Start:
                    if (KeepGame) Game.Level=OptionLevel;
                    else Game=new Match(OptionMode,OptionLevel);
                    Started=true; Editing=false; reply=null; Page=Page.Board;
                    Progress=1; Ready(); break;
                case ActionId.Back:
                case ActionId.Close:
                case ActionId.GotIt:
                    Editing=false; Page=Started ? Page.Board : Page.New; break;
            }
        }
        public bool MovePointer(PointF point)
        {
            Pointer=point;
            ActionId button=ActionAt(point);
            int over=Page==Page.Board ? Scene.Hit(point.X,point.Y) : -1;
            if (Drag>=0 && (Math.Abs(point.X-origin.X)>5 || Math.Abs(point.Y-origin.Y)>5)) Dragging=true;
            bool changed=Hot!=button || Over!=over || Dragging;
            Hot=button; Over=over;
            return changed;
        }
        public void Down(PointF point)
        {
            MovePointer(point); Focus=ActionId.None; CursorSquare=-1; Notice=null;
            Pressed=Hot;
            if (!OnBoard || Over<0 || Pressed!=ActionId.None) return;
            origin=point;
            if (Game.Board.Targets(Over)!=0)
            {
                wasSelected=Selected==Over; Selected=Drag=Over;
            }
            else if (Game.Board.Legal(new Move(Selected,Over))) Play(new Move(Selected,Over));
            else if (Game.Board.MouseTurn) Warn("Выберите подсвеченную клетку");
            else if ((Game.Board.Cats & Position.Bit(Over))!=0) Warn("У этой кошки нет ходов");
            else if (Selected>=0) { Selected=-1; Warn("Кошки ходят вниз по диагонали"); }
            else Warn("Сначала выберите кошку");
        }
        void Warn(string message) { Notice=message; noticeEnd=Now+1700; }
        public void Up(PointF point)
        {
            MovePointer(point);
            if (Pressed!=ActionId.None && Hot==Pressed) Do(Hot);
            else if (OnBoard && Drag>=0)
            {
                if (Dragging && Game.Board.Legal(new Move(Drag,Over))) Play(new Move(Drag,Over));
                else if (!Dragging && wasSelected && !Game.Board.MouseTurn) Selected=-1;
            }
            CancelPress();
        }
        public void Cancel()
        {
            ResetInput();
            if (Page!=Page.Board) Do(ActionId.Close);
            else if(!Game.Board.MouseTurn) Selected=-1;
        }
        public void LostCapture() { CancelPress(); Over=-1; Hot=ActionId.None; }
        public void Key(Keys key, bool control, bool shift)
        {
            if (key==Keys.Escape) { Cancel(); return; }
            if (Page==Page.Board)
            {
                if (key==Keys.F2) { Do(ActionId.New); return; }
                if (key==Keys.F1) { Do(ActionId.Rules); return; }
                if (control && key==Keys.Z && Game.CanUndo) { Do(ActionId.Undo); return; }
            }
            if (key==Keys.Tab || (Page!=Page.Board && key>=Keys.Left && key<=Keys.Down))
            {
                var ids=new List<ActionId>(Actions());
                if (OnBoard) ids.Insert(0,ActionId.None);
                int i=ids.IndexOf(Focus);
                bool prev=shift || key==Keys.Left || key==Keys.Up;
                Focus=ids[(i<0 ? (prev ? ids.Count-1:0) : i+ids.Count+(prev?-1:1))%ids.Count];
                CursorSquare=Focus!=ActionId.None ? -1 : (Game.Board.MouseTurn?Game.Board.Mouse:Game.CatPlaces()[0]);
                return;
            }
            if (key==Keys.Space || key==Keys.Enter)
            {
                if (Focus!=ActionId.None)
                {
                    var id=Focus; Do(id);
                    if(Page==Page.New && id>=ActionId.HumanMouse && id<=ActionId.Hard) Focus=id;
                }
                else if(Page==Page.New) Do(ActionId.Start);
                else if(Page==Page.Rules) Do(ActionId.Close);
                else if(OnBoard && CursorSquare>=0)
                {
                    if(Game.Board.Targets(CursorSquare)!=0) Selected=CursorSquare;
                    else if(Game.Board.Legal(new Move(Selected,CursorSquare))) Play(new Move(Selected,CursorSquare));
                }
                return;
            }
            if(OnBoard && key>=Keys.Left && key<=Keys.Down)
            {
                Focus=ActionId.None;
                if(CursorSquare<0) { CursorSquare=Game.Board.MouseTurn?Game.Board.Mouse:Game.CatPlaces()[0]; return; }
                int x=Position.X(CursorSquare),y=Position.Y(CursorSquare);
                if(key==Keys.Left || key==Keys.Right) x+=key==Keys.Left?-2:2;
                else { y+=key==Keys.Up?-1:1; x+=(x%2==0)?1:-1; }
                if(Position.At(x,y)>=0) CursorSquare=Position.At(x,y);
            }
        }
    }
}
