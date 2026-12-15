using System;
using System.Linq;
using Square.Puzzle;
using UnityEngine;
using UnityEngine.UI;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public sealed class LocalWorkshop : MonoBehaviour
    {
        const int Side = 5;
        const string Tools = ".#S>o-";
        static readonly string[] ToolNames = { "Erase", "Rock", "Start", "Arrow", "Portal", "Rail" };
        readonly RectTransform[] slots = new RectTransform[Side*Side];
        readonly Button[] tools = new Button[Tools.Length];
        InitSceneUIManager app;
        char[] layout;
        Text tip;
        int brush;

        public void Open(InitSceneUIManager owner)
        {
            app = owner;
            string saved = Progress.Draft;
            layout = (saved.Length == Side*Side && saved.Count(c => c == 'S') == 1 &&
                saved.All(c => c == 'S' || Board.Symbols.Contains(c.ToString())) ? saved : "S".PadRight(Side*Side, '.')).ToCharArray();
            ActionButton(transform, "", "home", -264, 438, 90, 90, app.Home);
            Pic(transform, "cream", 0, 438, 388, 96);
            Label(transform, "Workshop", 0, 444, 48, 356);
            ActionButton(transform, "", "undo", 264, 438, 90, 90, Undo);
            Pic(transform, "dark", 0, 338, 604, 76);
            tip = Label(transform, "", 0, 343, 28, 571, true);
            Pic(transform, "dark", 0, 27, 523, 525);
            for (int i = 0; i < slots.Length; i++)
            {
                int cell = i;
                var hit = Pic(transform, null, (i%Side-2)*98, 30+(2-i/Side)*98, 98, 98);
                hit.name = "Cell " + i;
                hit.color = Color.clear;
                hit.raycastTarget = true;
                var b = hit.gameObject.AddComponent<Button>();
                b.targetGraphic = hit;
                b.onClick.AddListener(() => Stamp(cell));
                slots[i] = hit.rectTransform;
                Draw(i);
            }
            for (int i = 0; i < tools.Length; i++)
            {
                int choice = i;
                tools[i] = ActionButton(transform, ToolNames[i], null, (i-2.5f)*102, -304, 98, 84,
                    () => Select(choice), "cream", 26);
            }
            var test = ActionButton(transform, "Test board", "play", 0, -429, 375, 101, Test, "gold", 39);
            Select(1);
            Focus(test);
        }

        void Select(int tool)
        {
            brush = tool;
            for (int i = 0; i < tools.Length; i++)
                tools[i].image.sprite = Art(i == brush ? "gold" : "cream");
            tip.text = Tools[brush] switch
            {
                '>' or '-' => "Tap again to rotate",
                'o' => "Place two portals to make a pair",
                'S' => "Tap a tile to move the start",
                '.' => "Tap a tile to clear it",
                _ => "Tap to place rocks. Your draft saves locally."
            };
        }

        void Draw(int i)
        {
            var slot = slots[i];
            foreach (Transform old in slot) Destroy(old.gameObject);
            bool cat = layout[i] == 'S';
            var kind = cat ? TileType.None : (TileType)Board.Symbols.IndexOf(layout[i]);
            var cell = BoardView.Cell(slot, kind, 0, 0, 98);
            var button = slot.GetComponent<Button>();
            button.targetGraphic = cell;
            var colors = button.colors;
            colors.selectedColor = new Color(.6f, .95f, 1);
            colors.highlightedColor = new Color(.75f, .95f, 1);
            button.colors = colors;
            if (cat) Pic(slot, null, 0, 5, 88, 88).sprite = Wardrobe.Face();
        }

        readonly System.Collections.Generic.Stack<string> history = new();

        void Stamp(int i)
        {
            char mark = Tools[brush];
            if (layout[i] == 'S') { tip.text = "Use Start to move the cat"; return; }
            if (mark == 'o' && layout.Count(c => c == 'o') >= 2)
            { tip.text = "Erase an existing portal first"; return; }
            history.Push(new string(layout));
            if (mark == 'S')
            {
                int old = Array.IndexOf(layout, 'S');
                layout[old] = '.';
                Draw(old);
            }
            if (mark == '>') mark = ">v<^"[(">v<^".IndexOf(layout[i])+1)%4];
            if (mark == '-' && layout[i] == '-') mark = '|';
            layout[i] = mark;
            Draw(i);
            Save();
            Select(brush);
            Chimes.Play(3);
        }

        void Undo()
        {
            if (history.Count == 0) { tip.text = "No changes to undo"; return; }
            layout = history.Pop().ToCharArray();
            for (int i = 0; i < layout.Length; i++) Draw(i);
            Save();
            Select(brush);
        }

        void Save()
        {
            Progress.Draft = new string(layout);
        }

        void Test()
        {
            string map = string.Join("/", Enumerable.Range(0, Side).Select(i => new string(layout, i*Side, Side)));
            try
            {
                int par = InitSceneUIManager.Par(new Board(map));
                if (par > 0) app.StartLevel(-1, map);
                else tip.text = par == -1 ? "No solution yet. Try moving a tile." : "Too complex to verify. Simplify the board.";
            }
            catch (ArgumentException e) { tip.text = e.Message; }
        }
    }
}
