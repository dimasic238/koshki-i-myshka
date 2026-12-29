using System;
using System.Collections.Generic;

namespace CatsAndRat
{
    static class Computer
    {
        // Four indistinguishable cat positions have C(32,4) possible arrangements.
        // A nonzero table entry stores a solved result from the mouse's perspective.
        static readonly int[,] choose = new int[32,5];
        static readonly sbyte[] solved = new sbyte[35960 * 32 * 2];
        static Computer()
        {
            for (int i = 0; i < 32; ++i)
            {
                choose[i,0] = 1;
                for (int k = 1; k <= 4 && k <= i; k++)
                    choose[i,k] = choose[i-1,k-1] + choose[i-1,k];
            }
        }
        static int Key(Position p)
        {
            uint cats = p.Cats;
            int rank = 0;
            for (int k = 1; k <= 4; k++) rank += choose[Position.Take(ref cats),k];
            return (rank*32 + p.Mouse)*2 + (p.MouseTurn ? 1 : 0);
        }
        static int Count(uint bits)
        {
            int n = 0;
            while (bits != 0) { bits &= bits-1; ++n; }
            return n;
        }
        static int Evaluate(Position p)
        {
            int x = Position.X(p.Mouse), y = Position.Y(p.Mouse);
            int min = 8, max = -1, behind = 0, sum = 0, pressure = 0;
            uint cats = p.Cats;
            while (cats != 0)
            {
                int i = Position.Take(ref cats), cx = Position.X(i), cy = Position.Y(i);
                min = Math.Min(min,cy); max = Math.Max(max,cy);
                sum += cy;
                if (cy >= y) behind++;
                if (cy < y) pressure += Math.Max(0,5 - Math.Max(y-cy, Math.Abs(x-cx)));
            }
            return (7-y)*11 + Count(p.Escape)*5 + behind*13 - sum*2
                   + (max-min)*7 - pressure*3 + (y<=min ? 110 : 0);
        }
        static int Search(Position p, int depth, int alpha, int beta)
        {
            if (p.Winner == Side.Mouse) return 1000+depth;
            if (p.Winner == Side.Cats) return -1000-depth;
            if (depth == 0) return Evaluate(p);
            int best = p.MouseTurn ? -2000 : 2000;
            uint pieces = p.MouseTurn ? Position.Bit(p.Mouse) : p.Cats;
            while (pieces != 0)
            {
                int from = Position.Take(ref pieces);
                uint to = p.Targets(from);
                while (to != 0)
                {
                    Move move = new Move(from,Position.Take(ref to));
                    int score = Search(p.After(move),depth-1,alpha,beta);
                    if (p.MouseTurn) { best = Math.Max(best,score); alpha = Math.Max(alpha,best); }
                    else { best = Math.Min(best,score); beta = Math.Min(beta,best); }
                    if (alpha >= beta) return best;
                }
            }
            return best;
        }
        static int Solve(Position p)
        {
            if (p.Winner == Side.Mouse) return 100;
            if (p.Winner == Side.Cats) return -100;
            int k = Key(p);
            if (solved[k] != 0) return solved[k];
            // Once the mouse is level with or past all cats it can head straight out.
            // Immobile cats occupy the bottom, leaving a clear path to the top.
            int y = Position.Y(p.Mouse);
            uint cats = p.Cats;
            int first = 8;
            while (cats != 0) first = Math.Min(first, Position.Y(Position.Take(ref cats)));
            if (y <= first || (p.MouseTurn && !p.CatsCanMove)) return 100 - 2*y + (p.MouseTurn ? 1 : 0);
            int best = p.MouseTurn ? -110 : 110;
            uint pieces = p.MouseTurn ? Position.Bit(p.Mouse) : p.Cats;
            while (pieces != 0)
            {
                int from = Position.Take(ref pieces);
                uint to = p.Targets(from);
                while (to != 0)
                {
                    int score = Solve(p.After(new Move(from,Position.Take(ref to))));
                    best = p.MouseTurn ? Math.Max(score,best) : Math.Min(score,best);
                }
            }
            best += best > 0 ? -1 : 1;
            solved[k] = (sbyte)best;
            return best;
        }
        public static Move Pick(Position p, Level level)
        {
            List<Move> moves = p.Moves();
            if (moves.Count == 0) throw new InvalidOperationException("Нет ходов");
            if (moves.Count == 1) return moves[0];
            if (p.MouseTurn && !p.CatsCanMove)
                foreach (Move m in moves)
                    if (Position.Y(m.To) < Position.Y(m.From)) return m;
            Random rng = new Random();
            int high = Int32.MinValue;
            Move choice = moves[0];
            foreach (Move m in moves)
            {
                Position child = p.After(m);
                int value = level == Level.Hard ? Solve(child)
                          : Search(child, level == Level.Easy ? 0 : 4, -2000, 2000);
                if (!p.MouseTurn) value = -value;
                int score = value*100 + rng.Next(level == Level.Hard ? 100 : level == Level.Easy ? 5300 : 950);
                if (score > high) { high = score; choice = m; }
            }
            return choice;
        }
    }
}
