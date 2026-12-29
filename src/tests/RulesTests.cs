using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace CatsAndRat
{
    class RulesTests
    {
        static void Check(bool ok, string message)
        {
            if (!ok) throw new Exception(message);
        }
        static uint Cats(params int[] places)
        {
            uint bits = 0;
            foreach (int i in places) bits |= Position.Bit(i);
            return bits;
        }
        static void Main()
        {
            Position start = Position.Initial;
            Check(start.Mouse==31 && start.Cats==Cats(0,8,16,24),"start");
            Check(start.Mouse==Position.At(0,7),"mouse at bottom left");
            Check(start.Cats==Cats(Position.At(1,0),Position.At(3,0),Position.At(5,0),Position.At(7,0)),"top row cats");
            Check(start.Legal(new Move(Position.At(0,7),Position.At(1,6))),"mouse steps up");
            Check(start.Moves().Count==1 && start.Legal(new Move(31,27)),"opening");
            Check(!start.Legal(new Move(31,22)) && !start.Legal(new Move(0,4)),"jump or out of turn");
            Check(!new Position(27,start.Cats,true).Legal(new Move(27,26)),"straight");
            Check(new Position(27,start.Cats,true).Legal(new Move(27,31)),"backtrack");
            Check(!new Position(27,Cats(0,8,16,31),true).Legal(new Move(27,31)),"occupied");
            Check(!new Position(27,Cats(0,8,16,31),false).Legal(new Move(31,27)),"capture");
            Check(!new Position(27,Cats(0,8,16,4),false).Legal(new Move(4,0)),"backward cat");
            Check(new Position(31,Cats(0,8,16,27),true).Winner==Side.Cats,"corner trap");
            Check(new Position(13,Cats(9,10,17,18),true).Winner==Side.Cats,"central trap");
            Check(new Position(8,Cats(0,4,12,24),false).Winner==Side.Mouse,"escape at edge");
            Position skipped = new Position(18,Cats(7,15,23,31),true).After(new Move(18,13));
            Check(skipped.MouseTurn && skipped.Winner==Side.None,"immobile cats");
            for(int i=0;i<32;i++)
            {
                uint b = Position.Bit(i);
                Check(Position.At(Position.X(i),Position.Y(i))==i && Position.Take(ref b)==i,"coordinates");
                for(int j=0;j<32;j++)
                {
                    uint occ = 0;
                    for(int k=0,n=0;n<4;k++)
                        if (k!=i && k!=j) { occ |= Position.Bit(k); ++n; }
                    bool diagonal = Math.Abs(Position.X(i)-Position.X(j))==1 && Math.Abs(Position.Y(i)-Position.Y(j))==1;
                    Check(((new Position(i,occ,true).Escape & Position.Bit(j))!=0)==diagonal,"mouse geometry");
                    Check(((new Position((j+1)%32,occ,false).CatSteps(i) & Position.Bit(j))!=0)
                        ==(diagonal && Position.Y(j)>Position.Y(i)),"cat geometry");
                }
            }
            var game = new Match(Mode.Mouse,Level.Medium);
            game.Play(new Move(31,27)); game.Play(new Move(0,4)); game.Undo();
            Check(game.Count==0 && game.Board.Mouse==31 && !game.CanUndo,"undo pair");
            var sw = Stopwatch.StartNew();
            for(int trial=0;trial<50;trial++)
            {
                game = new Match(Mode.Cats,Level.Hard);
                while (game.Board.Winner==Side.None)
                {
                    Level l = trial==0 ? Level.Hard : (Level)((trial+ (game.Board.MouseTurn?0:trial/3))%3);
                    Move m = Computer.Pick(game.Board,l);
                    if (trial==0 && game.Count==1) Console.WriteLine("Opening computed at {0} ms",sw.ElapsedMilliseconds);
                    Check(game.Play(m) && game.Count<=70,"invalid move or endless game");
                    Check(Cats(game.CatPlaces())==game.Board.Cats,"coats");
                    if (game.Count==1) Check(!game.CanUndo,"AI opening");
                }
                if (trial==0) Console.WriteLine("Hard game ended after {0} moves with {1}",game.Count,game.Board.Winner);
            }
            Console.WriteLine("Rules, undo, geometry and 50 games passed in {0} ms",sw.ElapsedMilliseconds);
        }
    }
}
