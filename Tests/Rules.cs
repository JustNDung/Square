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

var draft = new WorkshopDraft("S...." + ".#..." + "....." + "...o." + ".....");
Check(draft.Layout == "S..../.#.../...../...o./.....", "Keep incomplete legacy draft");
Check(draft.Stamp(1, 'o') == null && draft.Stamp(2, 'o') != null, "Pair limit");
Check(draft.Stamp(0, '#') != null && draft.Stamp(4, 'S') == null, "Move protected start");
draft.Stamp(5, 'T');
draft.Stamp(6, 'T');
Check(draft.Cells[5] == '.' && draft.Cells[6] == 'T', "Only one twin");
draft.Stamp(7, '>');
draft.Stamp(7, '>');
draft.Stamp(8, '-');
draft.Stamp(8, '-');
Check(draft.Cells[7] == 'v' && draft.Cells[8] == '|', "Rotate tools");
string beforeResize = draft.Layout;
draft.Resize(3, 8);
Check(draft.Cells.Length == 24 && draft.Cells.Count(c => c == 'S') == 1, "Keep start on crop");
draft.Undo();
Check(draft.Layout == beforeResize, "Resize undo");
draft.Redo();
Check(draft.Width == 3 && draft.Height == 8, "Resize redo");
draft.Undo();
draft.Reset();
Check(!draft.CanRedo && draft.Cells[0] == 'S', "New edit drops redo");
draft.Undo();
Check(draft.Layout == beforeResize, "Undo clear");
var pasted = new WorkshopDraft();
Check(pasted.Import("SQ1:S!./T../###") == null && pasted.Code == "SQ1:S!./T../###", "Share round trip");
Check(pasted.Par() == 2 && pasted.Width == 3 && pasted.Height == 3, "Twin anchor par");
foreach (string bad in new[] { "", "SQ1:TT./.../...", "SQ1:Soo/o.o/...", "SQ1:S?./.../...",
         "SQ1:S.o/.../...", "SQ1:S../###/...", "SQ1:S../..", new string('!', 1024) })
    Check(pasted.Import(bad) != null && pasted.Code == "SQ1:S!./T../###", "Reject invalid import");
pasted.Undo();
Check(pasted.Width == 5, "Undo import");
var example = new WorkshopDraft();
Check(example.Import("SQ1:S..o./..#../-.!.v/..#../.o..T") == null && example.Par() == 8,
    "Workshop example");
var large = new WorkshopDraft();
large.Resize(8, 8);
for (int i = 56; i < 64; i++) large.Stamp(i, '#', i > 56);
Check(large.Layout.EndsWith("/########"), "Full stroke");
large.Undo();
Check(large.Width == 8 && !large.Layout.Contains('#'), "One stroke is one edit");
large.Redo();
Check(large.Cells[63] == '#', "Redo full stroke");
for (int i = 0; i < 104; i++) large.Stamp(2, '>');
int undos = 0;
while (large.CanUndo) { large.Undo(); undos++; }
Check(undos == 100 && large.Cells[63] == '#', "Bounded history");
Console.WriteLine("Workshop checks passed");

Check(Campaign.Levels.Length == Campaign.PerIsland * Campaign.Islands.Length, "Island size");
Check(Campaign.Levels.Distinct().Count() == Campaign.Levels.Length, "Duplicate levels");
Check(Campaign.Islands.Distinct().Count() == Campaign.Islands.Length, "Duplicate island");
var random = new Random(42);
int trials = 0;
foreach (var layout in Campaign.Levels)
{
    var imported = new WorkshopDraft();
    Check(imported.Import("SQ1:" + layout) == null && imported.Layout == layout, "Campaign code round trip");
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
