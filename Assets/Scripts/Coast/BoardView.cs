using UnityEngine;
using UnityEngine.UI;
using Square.Puzzle;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public sealed class BoardView
    {
        readonly Board board;
        readonly Image[] cells;
        public readonly Image Cat, Twin;
        public readonly float Pitch;
        public readonly RectTransform Tray;

        public BoardView(Transform parent, Board board, float y = 0, float span = 538)
        {
            this.board = board;
            Pitch = span / Mathf.Max(board.Height, board.Width);
            Tray = Pic(parent, "dark", 0, y, Pitch * board.Width + 36, Pitch * board.Height + 42).rectTransform;
            cells = new Image[board.Size];
            for (int i = 0; i < board.Size; i++)
            {
                Vector2 v = Center(i);
                cells[i] = Cell(Tray, board[i], v.x, v.y, Pitch);
            }
            Cat = Pic(Tray, null, 0, 0, Pitch * .93f, Pitch * .93f);
            if (board.Paired)
            {
                Twin = Pic(Tray, null, 0, 0, Pitch * .88f, Pitch * .88f);
                Pic(Twin.transform, "i-star", Pitch * .32f, Pitch * .31f, Pitch * .38f, Pitch * .38f);
            }
            Show(board.Start);
        }

        public static Image Cell(Transform parent, TileType kind, float x, float y, float pitch)
        {
            string texture = kind switch
            {
                TileType.Obstacle => "rock",
                TileType.Teleport => "gate",
                TileType.None => "tile",
                TileType.Dock => "dock",
                _ => "arrow"
            };
            var image = Pic(parent, texture, x, y, pitch, pitch);
            if (texture == "arrow")
            {
                bool rail = kind == TileType.Horizontal || kind == TileType.Vertical;
                var icon = Pic(image.transform, rail ? "i-rail" : "i-right", 0, pitch * .04f, pitch*.72f, pitch*.72f);
                int angle = kind == TileType.Left ? 180 : kind == TileType.Down ? -90 :
                    kind == TileType.Up || kind == TileType.Vertical ? 90 : 0;
                icon.transform.localEulerAngles = Vector3.forward * angle;
            }
            return image;
        }

        public Vector2 Center(int i) => new Vector2(
            (i % board.Width - (board.Width - 1)*.5f)*Pitch,
            ((board.Height - 1)*.5f - i / board.Width)*Pitch + 4);

        public void Paint(int i)
        {
            if (board[i] == TileType.None || board[i] == TileType.Dock) cells[i].sprite = Art("paint");
        }

        public void Show(Position state)
        {
            for (int i = 0; i < board.Size; i++)
                if (board[i] == TileType.None || board[i] == TileType.Dock)
                    cells[i].sprite = Art(state.Contains(i) ? "paint" : board[i] == TileType.Dock ? "dock" : "tile");
            Cat.rectTransform.anchoredPosition = Center(state.Head) + Vector2.up*Pitch*.08f;
            Cat.transform.localScale = Vector3.one;
            Cat.sprite = Wardrobe.Face(board.Complete(state) ? Mood.Happy : Mood.Idle);
            if (Twin)
            {
                Twin.rectTransform.anchoredPosition = Center(state.Twin) + Vector2.up*Pitch*.08f;
                Twin.transform.localScale = Vector3.one;
                Twin.sprite = Cat.sprite;
            }
        }
    }
}
