using System;
using System.Linq;
using Square.Puzzle;

static void Check(bool ok, string message)
{
    if (!ok) throw new Exception(message);
}

var run = new Run(new Board("S../..."));
Check(run.Move(Direction.Left) == null && run.Count == 0, "Blocked swipe");
Check(run.Move(Direction.Right).SequenceEqual(new[] { 1, 2 }), "Slide to edge");
Check(run.Move(Direction.Left) == null, "No crossing ink");
run.Move(Direction.Down);
run.Move(Direction.Left);
Check(run.Won && run.Count == 3, "Complete");
run.Undo();
Check(!run.Won && run.Count == 2 && run.State.Head == 5, "Undo win");
run.Restart();
Check(run.Count == 0 && run.State.Head == 0, "Restart");
Check(new Run(new Board("S.v/##.")).Move(Direction.Right).Last() == 5, "Turn");
Check(new Run(new Board("So#/###/#o.")).Move(Direction.Right).SequenceEqual(new[] {1,7,8}), "Portal");
Check(new Run(new Board("S|./...")).Move(Direction.Right) == null, "Rail");
Check(new Run(new Board("S>v/#^</...")).Move(Direction.Right) == null, "Cycle rejected");
Console.WriteLine("Rules passed");


