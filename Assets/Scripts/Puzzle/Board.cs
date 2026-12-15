using System;
using System.Collections.Generic;

namespace Square.Puzzle
{
    public enum Direction { Right, Down, Left, Up }

    public readonly struct Position : IEquatable<Position>
    {
        public readonly int Head;
        public readonly int Twin;
        public readonly ulong Ink;

        public Position(int head, ulong ink, int twin = -1) { Head = head; Ink = ink; Twin = twin; }
        public bool Contains(int cell) => (Ink & (1UL << cell)) != 0;
        public bool Equals(Position other) => Head == other.Head && Ink == other.Ink && Twin == other.Twin;
        public override bool Equals(object obj) => obj is Position other && Equals(other);
        public override int GetHashCode() => (Ink.GetHashCode() * 397) ^ Head ^ (Twin << 6);
    }

    // Bit i is the cell at (i % Width, i / Width), counting from the top left.
    public sealed class Board
    {
        public const string Symbols = ".#o><^v-|!";
        public bool HasDocks { get; }
        public bool Paired => Start.Twin >= 0;
        readonly TileType[] cells;
        readonly int[] exits;
        readonly ulong goal;
        public int Width { get; }
        public int Height => cells.Length / Width;
        public int Size => cells.Length;
        public int Total { get; }
        public Position Start { get; }
        public TileType this[int i] => cells[i];
        public bool Complete(Position p) => p.Ink == goal;

        public Board(string layout)
        {
            var rows = layout.Split('/');
            Width = rows[0].Length;
            if (Width == 0 || Width * rows.Length > 64) throw new ArgumentException("Invalid size");
            cells = new TileType[Width * rows.Length];
            exits = new int[Size];
            int i = 0, start = -1, portal = -1, twin = -1;
            foreach (string row in rows)
            {
                if (row.Length != Width) throw new ArgumentException("Uneven rows");
                foreach (char symbol in row)
                {
                    if (symbol == 'S')
                    {
                        if (start >= 0) throw new ArgumentException("Only one start allowed");
                        start = i;
                    }
                    if (symbol == 'T')
                    {
                        if (twin >= 0) throw new ArgumentException("Only one twin allowed");
                        twin = i;
                    }
                    int code = symbol == 'S' || symbol == 'T' ? 0 : Symbols.IndexOf(symbol);
                    if (code < 0) throw new ArgumentException("Unknown cell");
                    cells[i] = (TileType)code;
                    if (cells[i] == TileType.Dock) HasDocks = true;
                    if (cells[i] == TileType.None || cells[i] == TileType.Dock)
                    {
                        goal |= 1UL << i;
                        Total++;
                    }
                    if (cells[i] == TileType.Teleport)
                    {
                        if (portal < 0) portal = i;
                        else { exits[i] = portal; exits[portal] = i; portal = -1; }
                    }
                    i++;
                }
            }
            if (portal >= 0) throw new ArgumentException("Pair the portals");
            if (start < 0 || Total < (twin >= 0 ? 3 : 2)) throw new ArgumentException("Add a start and a tile");
            Start = new Position(start, (1UL << start) | (twin < 0 ? 0UL : 1UL << twin), twin);
        }

        static bool Allows(TileType tile, Direction d)
        {
            bool horizontal = d == Direction.Right || d == Direction.Left;
            return tile != TileType.Obstacle && tile != (horizontal ? TileType.Vertical : TileType.Horizontal);
        }

        public Position Slide(Position p, Direction d, List<int> path = null, List<int> twinPath = null)
        {
            // The leader reserves its trail first. A parked character also blocks special cells.
            var first = Trace(p, d, path);
            if (!Paired || Complete(first)) return first;
            var second = Trace(new Position(first.Twin, first.Ink, first.Head), d, twinPath);
            return new Position(second.Twin, second.Ink, second.Head);
        }

        Position Trace(Position p, Direction d, List<int> path)
        {
            if (!Allows(cells[p.Head], d)) return p;
            int head = p.Head;
            ulong ink = p.Ink;
            // After the last painted cell there are at most four headings per special.
            int specialSteps = 0;
            while (specialSteps < Size * 4)
            {
                if ((d == Direction.Right && head % Width == Width - 1) ||
                    (d == Direction.Left && head % Width == 0)) break;
                int next = head + (d == Direction.Right ? 1 : d == Direction.Left ? -1 :
                                   d == Direction.Up ? -Width : Width);
                if (next < 0 || next >= Size || next == p.Twin || (ink & (1UL << next)) != 0 ||
                    !Allows(cells[next], d) || (cells[next] == TileType.Teleport && exits[next] == p.Twin)) break;
                head = next;
                path?.Add(head);
                specialSteps++;
                switch (cells[head])
                {
                    case TileType.Dock:
                    case TileType.None:
                        ink |= 1UL << head;
                        specialSteps = 0;
                        if (ink == goal || cells[head] == TileType.Dock) return new Position(head, ink, p.Twin);
                        break;
                    case TileType.Teleport:
                        head = exits[head];
                        path?.Add(head);
                        break;
                    case TileType.Up: d = Direction.Up; break;
                    case TileType.Down: d = Direction.Down; break;
                    case TileType.Left: d = Direction.Left; break;
                    case TileType.Right: d = Direction.Right; break;
                }
            }
            if (specialSteps < Size * 4 && (head != p.Head || ink != p.Ink))
                return new Position(head, ink, p.Twin);
            path?.Clear();
            return p;
        }
    }
}
