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
var twins = new Run(new Board("S!./T.."));
var trail = new System.Collections.Generic.List<int>();
Check(twins.Move(Direction.Right, trail).SequenceEqual(new[] {1}), "Dock stops leader");
Check(trail.SequenceEqual(new[] {4,5}) && twins.State.Twin == 5, "Twin moves independently");
twins.Move(Direction.Right);
Check(twins.Won, "Shared goal");
twins.Undo();
Check(twins.State.Head == 1 && twins.State.Twin == 5 && !twins.Won, "Rewind pair");
var solo = new Run(new Board("S##/T.."));
Check(solo.Move(Direction.Right).Count == 0 && solo.Won, "Twin can move alone");
foreach (string invalid in new[] { "S", "S.S", "S../..", "S.o", "..", "S?.", "ST", "STT." })
{
    bool rejected = false;
    try { _ = new Board(invalid); }
    catch (ArgumentException) { rejected = true; }
    Check(rejected, "Invalid map accepted " + invalid);
}
var blocked = new Board("S../###/...");
Check(Solver.Distance(blocked, blocked.Start, out _, out _) == -1, "Detect dead end");
var full = new Board("S......./......../......../......../......../......../......../........");
var edge = full.Slide(full.Slide(full.Start, Direction.Right), Direction.Down);
Check(edge.Contains(63) && edge.Head == 63, "Last cell in 64-bit board");
Console.WriteLine("Rules passed");

Check(Campaign.Levels.Length == Campaign.PerIsland * Campaign.Islands.Length, "Island size");
Check(Campaign.Levels.Distinct().Count() == Campaign.Levels.Length, "Duplicate levels");
Check(Campaign.Islands.Distinct().Count() == Campaign.Islands.Length, "Duplicate island");
var random = new Random(42);
int trials = 0;
foreach (var layout in Campaign.Levels)
{
    var board = new Board(layout);
    var game = new Run(board);
    int par = Solver.Distance(board, game.State, out _, out int explored);
    Console.WriteLine($"{layout}   par {par}, explored {explored}");
    Check(par > 0, "Unsolvable board");
    for (int i = 0; i < 50; i++)
    {
        var before = game.State;
        var choices = Enum.GetValues<Direction>().Where(d => !board.Slide(before, d).Equals(before)).ToArray();
        if (choices.Length == 0 || game.Won) { game.Restart(); i--; continue; }
        var move = choices[random.Next(choices.Length)];
        var count = game.Count;
        game.Move(move);
        game.Undo();
        Check(game.State.Equals(before) && game.Count == count, "Exact undo");
        game.Move(move);
        trials++;
    }
    game.Restart();
    for (int n = par; n > 0; n--)
    {
        Check(Solver.Distance(board, game.State, out var d, out _) == n, "Remaining distance");
        Check(game.Move(d) != null, "Valid hint");
    }
    Check(game.Won && game.Count == par, "Replay");
}
Console.WriteLine($"All boards solved, {trials} undo checks passed");
