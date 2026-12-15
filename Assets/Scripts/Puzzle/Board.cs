using System;
using System.Collections.Generic;

namespace Square.Puzzle
{
    public enum Direction { Right, Down, Left, Up }

    public readonly struct Position : IEquatable<Position>
    {
        public readonly int Head;
        public readonly ulong Ink;

        public Position(int head, ulong ink) { Head = head; Ink = ink; }
        public bool Contains(int cell) => (Ink & (1UL << cell)) != 0;
        public bool Equals(Position other) => Head == other.Head && Ink == other.Ink;
        public override bool Equals(object obj) => obj is Position other && Equals(other);
        public override int GetHashCode() => (Ink.GetHashCode() * 397) ^ Head;
    }

    // Bit i is the cell at (i % Width, i / Width), counting from the top left.
    public sealed class Board
    {
        public const string Symbols = ".#o><^v-|";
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
            int i = 0, start = -1, portal = -1;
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
                    int code = symbol == 'S' ? 0 : Symbols.IndexOf(symbol);
                    if (code < 0) throw new ArgumentException("Unknown cell");
                    cells[i] = (TileType)code;
                    if (cells[i] == TileType.None)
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
            if (start < 0 || Total < 2) throw new ArgumentException("Add a start and a tile");
            Start = new Position(start, 1UL << start);
        }

        static bool Allows(TileType tile, Direction d)
        {
            bool horizontal = d == Direction.Right || d == Direction.Left;
            return tile != TileType.Obstacle && tile != (horizontal ? TileType.Vertical : TileType.Horizontal);
        }

        public Position Slide(Position p, Direction d, List<int> path = null)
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
                if (next < 0 || next >= Size || (ink & (1UL << next)) != 0 || !Allows(cells[next], d)) break;
                head = next;
                path?.Add(head);
                specialSteps++;
                switch (cells[head])
                {
                    case TileType.None:
                        ink |= 1UL << head;
                        specialSteps = 0;
                        if (ink == goal) return new Position(head, ink);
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
            return specialSteps >= Size * 4 ? p : new Position(head, ink);
        }
    }
}

