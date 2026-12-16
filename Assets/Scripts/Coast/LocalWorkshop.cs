using Square.Puzzle;
using UnityEngine;
using UnityEngine.UI;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public sealed class LocalWorkshop : MonoBehaviour
    {
        const string Tools = ".#ST!>o-";
        static readonly string[] Names = { "Erase", "Rock", "Start", "Twin", "Anchor", "Arrow", "Portal", "Rail" };
        readonly Button[] tools = new Button[Tools.Length];
        InitSceneUIManager app;
        WorkshopBook book;
        WorkshopDraft draft;
        WorkshopGrid grid;
        Text tip, title;
        Button undo, redo;
        bool strokeEdited;
        char Tool => Tools[book.Brush];

        public void Open(InitSceneUIManager owner, WorkshopBook drafts)
        {
            app = owner;
            book = drafts;
            draft = book.Current;
            ActionButton(transform, "", "home", -267, 442, 85, 85, app.Home);
            Pic(transform, "cream", -53, 442, 317, 87);
            Label(transform, "Workshop", -53, 447, 45, 279);
            ActionButton(transform, "Boards", "levels", 216, 442, 196, 85,
                () => WorkshopPanels.Boards(app, book), "ice", 29);

            undo = ActionButton(transform, "", "undo", -263, 347, 85, 79, () => History(false));
            redo = ActionButton(transform, "", "undo", 263, 347, 85, 79, () => History(true));
            redo.name = "redo";
            redo.transform.GetChild(0).localScale = new Vector3(-1, 1, 1);
            Pic(transform, "dark", 0, 347, 391, 70);
            title = Label(transform, "", 0, 351, 32, 350, true);
            Pic(transform, "dark", 0, -244, 614, 65);
            tip = Label(transform, "", 0, -240, 27, 575, true);
            for (int i = 0; i < Tools.Length; i++)
            {
                int choice = i;
                var b = ActionButton(transform, "", null, (i-3.5f)*80, -330, 78, 96, () => Select(choice));
                b.name = Names[i];
                WorkshopGrid.Tile(b.transform, Tools[i], 0, 15, 47);
                Label(b.transform, Names[i], 0, -18, 21, 59);
                tools[i] = b;
            }
            ActionButton(transform, "Size", null, -231, -434, 151, 90, () => WorkshopPanels.Size(app, draft));
            var test = ActionButton(transform, "Test board", "play", 0, -434, 285, 92, Test, "gold", 33);
            ActionButton(transform, "Share", null, 231, -434, 151, 90, () => WorkshopPanels.Share(app, draft));
            BuildGrid();
            Select(book.Brush);
            Focus(test);
        }

        void BuildGrid()
        {
            if (grid)
            {
                grid.gameObject.SetActive(false);
                Destroy(grid.gameObject);
            }
            grid = WorkshopGrid.Create(transform, draft, Stamp, EndStroke);
            title.text = $"Board {book.Active+1}     {draft.Width} x {draft.Height}";
            UpdateHistory();
        }

        void Select(int choice)
        {
            if (grid.Dragging) return;
            book.Brush = choice;
            for (int i = 0; i < tools.Length; i++)
                tools[i].image.sprite = Art(i == choice ? "gold" : "cream");
            tip.text = Tool switch
            {
                '>' or '-' => "Tap again to rotate",
                'o' => "Place two portals to make a pair",
                'S' => "Tap a tile to move the start",
                'T' => "Tap to place a twin. Erase to remove.",
                '!' => "Anchors stop a slide and take paint",
                '.' => "Tap or drag to erase tiles",
                _ => "Tap or drag to place rocks"
            };
        }

        void Stamp(int cell, bool drag)
        {
            if (drag && (Tool == 'S' || Tool == 'T' || Tool == 'o'))
            {
                tip.text = $"Tap to place {Names[book.Brush].ToLowerInvariant()}";
                return;
            }
            string previous = draft.Layout;
            string error = draft.Stamp(cell, Tool, drag && strokeEdited);
            if (error != null) { tip.text = error; return; }
            if (previous == draft.Layout) return;
            if (!strokeEdited) Chimes.Play(3);
            strokeEdited = true;
            grid.Draw(draft);
            tip.text = Tool switch
            {
                'o' when draft.Cells.IndexOf('o') == draft.Cells.LastIndexOf('o') => "Place the second portal",
                'o' => "Portal pair ready",
                '>' or '-' => "Tap again to rotate",
                'T' => "The starred twin follows your swipe",
                _ => $"Board {book.Active+1} updated"
            };
        }

        void EndStroke()
        {
            if (strokeEdited) Progress.FlushDrafts();
            strokeEdited = false;
            UpdateHistory();
        }

        void UpdateHistory()
        {
            undo.interactable = draft.CanUndo;
            redo.interactable = draft.CanRedo;
        }

        void History(bool forward)
        {
            if (grid.Dragging) return;
            int w = draft.Width, h = draft.Height;
            if (forward) draft.Redo();
            else draft.Undo();
            if (w != draft.Width || h != draft.Height) BuildGrid();
            else grid.Draw(draft);
            tip.text = forward ? "Edit restored" : "Edit undone";
            UpdateHistory();
            Progress.FlushDrafts();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Z) && draft.CanUndo) History(false);
            if (Input.GetKeyDown(KeyCode.Y) && draft.CanRedo) History(true);
        }

        void OnDisable()
        {
            if (strokeEdited) Progress.FlushDrafts();
        }

        public void Back() => app.Home();

        void Test()
        {
            if (grid.Dragging) return;
            string error = draft.Check(out _);
            if (error == null) app.StartLevel(-1, draft.Layout);
            else { tip.text = error; Chimes.Play(0); }
        }
    }
}
