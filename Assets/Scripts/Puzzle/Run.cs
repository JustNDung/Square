using System.Collections.Generic;

namespace Square.Puzzle
{
    public sealed class Run
    {
        readonly Stack<Position> history = new Stack<Position>();
        public Board Board { get; }
        public Position State { get; private set; }
        public int Count => history.Count;
        public bool Won => Board.Complete(State);

        public Run(Board board) { Board = board; Restart(); }
        public void Restart() { history.Clear(); State = Board.Start; }
        public void Undo() { if (Count > 0) State = history.Pop(); }

        public List<int> Move(Direction d, List<int> twinPath = null)
        {
            if (Won) return null;
            var path = new List<int>();
            var next = Board.Slide(State, d, path, twinPath);
            if (State.Equals(next)) return null;
            history.Push(State);
            State = next;
            return path;
        }
    }

    public static class Solver
    {
        // Breadth first, returning the first swipe of a shortest route.
        // A limit protects the UI when testing arbitrary workshop layouts.
        public static int Distance(Board board, Position start, out Direction hint, out int explored)
        {
            var queue = new Queue<(Position state, int depth, Direction first)>();
            var seen = new HashSet<Position> { start };
            queue.Enqueue((start, 0, default));
            explored = 0;
            hint = default;
            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                explored++;
                if (board.Complete(node.state))
                {
                    hint = node.first;
                    return node.depth;
                }
                if (explored >= 50000) return -2;
                for (int i = 0; i < 4; i++)
                {
                    var next = board.Slide(node.state, (Direction)i);
                    if (seen.Add(next))
                        queue.Enqueue((next, node.depth + 1, node.depth == 0 ? (Direction)i : node.first));
                }
            }
            return -1;
        }
    }
}
