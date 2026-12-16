using System;
using System.Collections.Generic;
using System.Linq;

namespace Square.Puzzle
{
    // Drafts may be unsolved or have one portal. Shared codes must be playable.
    public sealed class WorkshopDraft
    {
        public const int Min = 3, Max = 8;
        const int Limit = 100;
        const string Prefix = "SQ1:";
        const string Arrows = ">v<^";
        readonly List<string> edits = new List<string>();
        int cursor;
        public string Layout => edits[cursor];
        public string Code => Prefix + Layout;
        public int Width => Layout.IndexOf('/');
        public string Cells => Layout.Replace("/", "");
        public int Height => (Layout.Length + 1) / (Width + 1);
        public bool CanUndo => cursor > 0;
        public bool CanRedo => cursor + 1 < edits.Count;
        public event Action<string> Changed;

        public WorkshopDraft(string saved = "")
        {
            // Before the resizable editor, local saves were a flat string of 25 cells.
            if (saved != null && saved.Length == 25 && !saved.Contains("/")) saved = Rows(saved, 5);
            edits.Add(Valid(saved) ? saved : Blank(5, 5));
        }

        static bool Valid(string layout)
        {
            if (string.IsNullOrEmpty(layout) || layout.Length > Max * (Max + 1) - 1) return false;
            var rows = layout.Split('/');
            int width = rows[0].Length;
            return width >= Min && width <= Max && rows.Length >= Min && rows.Length <= Max &&
                rows.All(r => r.Length == width && r.All(c => c == 'S' || c == 'T' || Board.Symbols.IndexOf(c) >= 0)) &&
                layout.Count(c => c == 'S') == 1 && layout.Count(c => c == 'T') <= 1 &&
                layout.Count(c => c == 'o') <= 2;
        }

        static string Rows(string cells, int width) => string.Join("/",
            Enumerable.Range(0, cells.Length / width).Select(i => cells.Substring(i * width, width)));

        static string Blank(int w, int h) => Rows("S".PadRight(w * h, '.'), w);

        void Commit(string next, bool continueStroke = false)
        {
            if (next == Layout) return;
            if (CanRedo) edits.RemoveRange(cursor + 1, edits.Count - cursor - 1);
            if (continueStroke && CanUndo) edits[cursor] = next;
            else
            {
                edits.Add(next);
                if (edits.Count > Limit + 1) edits.RemoveAt(0);
                cursor = edits.Count - 1;
            }
            Changed?.Invoke(Layout);
        }

        public void Undo()
        {
            if (!CanUndo) return;
            cursor--;
            Changed?.Invoke(Layout);
        }

        public void Redo()
        {
            if (!CanRedo) return;
            cursor++;
            Changed?.Invoke(Layout);
        }

        public void Reset() => Commit(Blank(Width, Height));

        public void Resize(int width, int height)
        {
            if (width < Min || width > Max || height < Min || height > Max)
                throw new ArgumentOutOfRangeException();
            var source = Cells;
            var cells = new string('.', width * height).ToCharArray();
            for (int row = 0; row < Math.Min(height, Height); row++)
                source.CopyTo(row * Width, cells, row * width, Math.Min(width, Width));
            if (Array.IndexOf(cells, 'S') < 0)
            {
                int open = Array.IndexOf(cells, '.');
                cells[open >= 0 ? open : Array.FindIndex(cells, c => c != 'T')] = 'S';
            }
            Commit(Rows(new string(cells), width));
        }

        public string Stamp(int i, char tool, bool continueStroke = false)
        {
            var cells = Cells.ToCharArray();
            if ((uint)i >= cells.Length || ".#ST>o-!".IndexOf(tool) < 0) return "Choose a valid tile";
            if (cells[i] == 'S') return "Use Start to move the leader";
            if (tool == 'o' && cells[i] != 'o' && cells.Count(c => c == 'o') == 2)
                return "Erase a portal before placing another";
            if (tool == 'S' || tool == 'T')
            {
                int other = Array.IndexOf(cells, tool);
                if (other >= 0) cells[other] = '.';
            }
            if (tool == '>') tool = Arrows[(Arrows.IndexOf(cells[i]) + 1) % Arrows.Length];
            if (tool == '-' && cells[i] == '-') tool = '|';
            cells[i] = tool;
            Commit(Rows(new string(cells), Width), continueStroke);
            return null;
        }

        public int Par()
        {
            var board = new Board(Layout);
            return Solver.Distance(board, board.Start, out _, out _);
        }

        public string Check(out int par)
        {
            par = -1;
            try { par = Par(); }
            catch (ArgumentException e) { return e.Message; }
            return par > 0 ? null : par == -1 ? "No solution yet. Try moving a tile." : "Too complex. Try a simpler board.";
        }

        public string Import(string code)
        {
            if (code == null || code.Length > 100) return "Copy a Square board code first";
            code = code.Trim();
            if (!code.StartsWith(Prefix, StringComparison.Ordinal)) return "Copy a Square board code first";
            string layout = code.Substring(Prefix.Length);
            if (!Valid(layout)) return "Invalid board code";
            string error = new WorkshopDraft(layout).Check(out _);
            if (error == null) Commit(layout);
            return error;
        }
    }
}
