using UnityEngine;
using UnityEngine.UI;
using Square.Puzzle;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public static class WorkshopPanels
    {
        static RectTransform Panel(InitSceneUIManager app, string title)
        {
            var page = app.Page(title, app.Workshop);
            ActionButton(page, "", "back", -261, 433, 91, 91, app.Workshop);
            Pic(page, "panel", 0, -40, 601, 809);
            Label(page, title, 0, 436, 54, 418);
            return page;
        }

        public static void Boards(InitSceneUIManager app, WorkshopBook book)
        {
            var page = Panel(app, "My boards");
            Label(page, "Each board saves on this device", 0, 303, 29, 530);
            for (int i = 0; i < WorkshopBook.Count; i++)
            {
                int index = i;
                var board = book[i];
                var b = ActionButton(page, "", null, i%2 == 0 ? -136 : 136, 156-i/2*222, 247, 207,
                    () => { book.Select(index); app.Workshop(); }, i == book.Active ? "gold" : "ice");
                b.name = "Board " + (i+1);
                var tray = Pic(b.transform, "dark", 0, 24, 139, 139);
                WorkshopGrid.Preview(tray.transform, board, 3, 116);
                Label(b.transform, $"Board {i+1}    {board.Width} x {board.Height}", 0, -61, 26, 221);
                if (i == book.Active)
                {
                    Pic(b.transform, "i-check", 91, 72, 40, 40);
                    Focus(b);
                }
            }
        }

        public static void Size(InitSceneUIManager app, WorkshopDraft draft)
        {
            var page = Panel(app, "Board size");
            int width = draft.Width, height = draft.Height;
            Label(page, "Choose between 3 and 8 tiles", 0, 286, 32, 527);
            var widthLabel = Label(page, "", 0, 168, 38, 281);
            var heightLabel = Label(page, "", 0, 49, 38, 281);
            var notice = Label(page, "", 0, -65, 26, 541);

            Button minusW = null, plusW = null, minusH = null, plusH = null;
            void Refresh()
            {
                widthLabel.text = $"Width     {width}";
                heightLabel.text = $"Height    {height}";
                minusW.interactable = width > WorkshopDraft.Min;
                plusW.interactable = width < WorkshopDraft.Max;
                minusH.interactable = height > WorkshopDraft.Min;
                plusH.interactable = height < WorkshopDraft.Max;
                notice.text = width < draft.Width || height < draft.Height ?
                    "Trims the right or bottom edge. Undo restores it." : "You can undo size changes in the editor";
            }
            minusW = ActionButton(page, "-", null, -199, 164, 91, 91, () => { width--; Refresh(); }, "ice", 55);
            plusW = ActionButton(page, "+", null, 199, 164, 91, 91, () => { width++; Refresh(); }, "ice", 50);
            minusH = ActionButton(page, "-", null, -199, 45, 91, 91, () => { height--; Refresh(); }, "ice", 55);
            plusH = ActionButton(page, "+", null, 199, 45, 91, 91, () => { height++; Refresh(); }, "ice", 50);
            minusW.name = "Narrower";
            plusW.name = "Wider";
            minusH.name = "Shorter";
            plusH.name = "Taller";
            Refresh();
            var apply = ActionButton(page, "Apply size", "check", 0, -177, 413, 99, () =>
            {
                draft.Resize(width, height);
                Progress.FlushDrafts();
                app.Workshop();
            }, "gold", 40);
            ActionButton(page, "Clear board", "reset", 0, -312, 380, 89, () =>
            {
                draft.Reset();
                Progress.FlushDrafts();
                app.Workshop();
            });
            Focus(apply);
        }

        public static void Share(InitSceneUIManager app, WorkshopDraft draft)
        {
            var page = Panel(app, "Board codes");
            var tray = Pic(page, "dark", 0, 178, 266, 266);
            WorkshopGrid.Preview(tray.transform, draft, 4, 236);
            string error = draft.Check(out int par);
            var message = Label(page, error ?? $"Ready to play    /    Par {par}", 0, -7, 33, 536);
#if UNITY_WEBGL && !UNITY_EDITOR
            var browser = page.gameObject.AddComponent<WebBoardCode>();
#endif
            var copy = ActionButton(page, "Copy code", null, 0, -104, 428, 96, () =>
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                browser.Open(draft.Code);
#else
                Progress.BoardClipboard = draft.Code;
                message.text = "Copied! Send the code to a friend.";
#endif
            }, "gold", 41);
            copy.interactable = error == null;
            void Import(string code)
            {
                string result = draft.Import(code);
                if (result != null) { message.text = result; Chimes.Play(0); return; }
                Progress.FlushDrafts();
                app.Workshop();
            }
            var paste = ActionButton(page, "Paste code", null, 0, -220, 428, 96, () =>
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                browser.Open("", Import);
#else
                Import(Progress.BoardClipboard);
#endif
            }, "ice", 41);
            Label(page, "Paste replaces this board.", 0, -313, 28, 544);
            Label(page, "Undo restores your previous draft.", 0, -352, 28, 544);
            Focus(copy.interactable ? copy : paste);
        }
    }
}
