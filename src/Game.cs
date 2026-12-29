using System;
using System.Collections.Generic;

namespace CatsAndRat
{
    enum Side { None, Mouse, Cats }
    enum Mode { Mouse, Cats }
    enum Level { Easy, Medium, Hard }

    struct Move
    {
        public readonly int From, To;
        public Move(int from, int to) { From = from; To = to; }
    }

    // Four playable squares per column, numbered top to bottom from the right.
    struct Position
    {
        public readonly int Mouse;
        public readonly uint Cats;
        public readonly bool MouseTurn;
        public static readonly Position Initial = new Position(31, 0x01010101u, true);
        static readonly uint[] around = new uint[32], down = new uint[32];
        static readonly int[] log = new int[32];

        static Position()
        {
            for (int i = 0; i < 32; i++)
            {
                log[unchecked(Bit(i) * 0x077CB531u) >> 27] = i;
                for (int j = 0; j < 32; j++)
                {
                    if (Math.Abs(X(i)-X(j)) != 1 || Math.Abs(Y(i)-Y(j)) != 1) continue;
                    around[i] |= Bit(j);
                    if (Y(j) > Y(i)) down[i] |= Bit(j);
                }
            }
        }

        public Position(int mouse, uint cats, bool mouseTurn)
        {
            Mouse = mouse; Cats = cats; MouseTurn = mouseTurn;
        }
        public static int At(int x, int y)
        {
            return (x<0 || x>=8 || y<0 || y>=8 || ((x+y)&1)==0) ? -1 : (7-x)*4+y/2;
        }
        public static int X(int i) { return 7-i/4; }
        public static int Y(int i) { return 2*(i%4) + (i/4)%2; }
        public static uint Bit(int i) { return 1u << i; }
        public static int Take(ref uint bits)
        {
            uint low = bits & unchecked(0u-bits);
            bits ^= low;
            return log[unchecked(low * 0x077CB531u) >> 27];
        }
        public uint Escape { get { return around[Mouse] & ~Cats; } }
        public uint CatSteps(int cat) { return down[cat] & ~(Cats | Bit(Mouse)); }
        public bool CatsCanMove
        {
            get
            {
                uint left = Cats;
                while (left != 0) if (CatSteps(Take(ref left)) != 0) return true;
                return false;
            }
        }
        public Side Winner
        {
            get
            {
                if (Y(Mouse) == 0) return Side.Mouse;
                return Escape == 0 ? Side.Cats : Side.None;
            }
        }
        public uint Targets(int from)
        {
            if (from < 0 || from >= 32 || Winner != Side.None) return 0;
            if (MouseTurn) return from == Mouse ? Escape : 0;
            return (Cats & Bit(from)) != 0 ? CatSteps(from) : 0;
        }
        public bool Legal(Move m)
        {
            return m.To >= 0 && m.To < 32 && (Targets(m.From) & Bit(m.To)) != 0;
        }
        public Position After(Move m)
        {
            if (!MouseTurn) return new Position(Mouse, Cats ^ Bit(m.From) ^ Bit(m.To), true);
            Position next = new Position(m.To, Cats, false);
            // If all four cats are stuck, the mouse still has to reach the top row.
            return next.CatsCanMove ? next : new Position(m.To, Cats, true);
        }
        public List<Move> Moves()
        {
            var list = new List<Move>(8);
            uint pieces = MouseTurn ? Bit(Mouse) : Cats;
            while (pieces != 0)
            {
                int from = Take(ref pieces);
                uint to = Targets(from);
                while (to != 0) list.Add(new Move(from, Take(ref to)));
            }
            return list;
        }
    }

    sealed class Match
    {
        readonly List<Position> past = new List<Position>();
        readonly List<Move> steps = new List<Move>();
        public readonly Mode Mode;
        public Level Level { get; set; }
        public Position Board { get; private set; }
        public int Count { get { return steps.Count; } }
        public Move Last { get { return Count == 0 ? new Move(-1,-1) : steps[Count-1]; } }
        public Match(Mode mode, Level level)
        {
            Mode = mode; Level = level; Board = Position.Initial;
        }
        bool ComputerTurn(Position p)
        {
            return p.MouseTurn != (Mode == Mode.Mouse);
        }
        public bool Computer { get { return Board.Winner == Side.None && ComputerTurn(Board); } }
        int PreviousHuman
        {
            get
            {
                for (int i = past.Count-1; i >= 0; i--)
                    if (!ComputerTurn(past[i])) return i;
                return -1;
            }
        }
        public bool CanUndo { get { return PreviousHuman >= 0; } }
        public void Undo()
        {
            int i = PreviousHuman;
            if (i < 0) return;
            Board = past[i];
            past.RemoveRange(i, past.Count-i);
            steps.RemoveRange(i, steps.Count-i);
        }
        public bool Play(Move move)
        {
            if (!Board.Legal(move)) return false;
            past.Add(Board); steps.Add(move);
            Board = Board.After(move);
            return true;
        }
        // Preserve the individual coats of the four cats across moves and undo.
        public int[] CatPlaces()
        {
            int[] places = { 0, 8, 16, 24 };
            for (int i = 0; i < Count; i++)
                if (!past[i].MouseTurn)
                    places[Array.IndexOf(places, steps[i].From)] = steps[i].To;
            return places;
        }
    }
}
