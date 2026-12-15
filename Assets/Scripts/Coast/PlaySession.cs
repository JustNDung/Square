using System.Collections;
using System.Collections.Generic;
using Square.Puzzle;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public sealed class PlaySession : MonoBehaviour
    {
        InitSceneUIManager app;
        int level, par;
        Run game;
        BoardView view;
        RectTransform surface;
        Text counter, tip;
        Button undo;
        bool busy;
        internal bool Animating => busy;
        Direction? queued;
        bool Custom => level < 0;

        public void Setup(InitSceneUIManager owner, int index, Board board)
        {
            app = owner;
            level = index;
            game = new Run(board);
            par = InitSceneUIManager.Par(board);
            surface = Node(transform, "Board controls", 0, 0, 670, 1010);
            var swipe = Pic(surface, null, 0, 0, 10000, 10000);
            swipe.color = Color.clear;
            swipe.raycastTarget = true;
            swipe.gameObject.AddComponent<SwipeArea>().Swipe = Move;
            ActionButton(surface, "", Custom ? "edit" : "levels", -261, 435, 92, 92, Leave);
            ActionButton(surface, "", "pause", 261, 435, 92, 92, Back);
            Pic(surface, "cream", 0, 435, 371, 99);
            Label(surface, Custom ? "Test run" : $"Level {level+1}", 0, 441, 51, 340);
            Pic(surface, "dark", 0, 340, 473, 69);
            counter = Label(surface, "", 0, 344, 30, 437, true);
            view = new BoardView(surface, board);
            Pic(surface, "dark", 0, -341, 600, 67);
            tip = Label(surface, "", 0, -337, 29, 557, true);
            undo = ActionButton(surface, "Undo", "undo", -210, -438, 192, 89, Undo, "cream", 31);
            ActionButton(surface, "Reset", "reset", 0, -438, 192, 89, ResetBoard, "cream", 31);
            ActionButton(surface, "Hint", "hint", 210, -438, 192, 89, Hint, "gold", 31);
            Refresh();
        }

        void Leave()
        {
            if (Custom) app.Workshop();
            else app.Levels(app.Island);
        }

        public void Back()
        {
            if (busy) return;
            if (game.Won) { Leave(); return; }
            if (!surface.gameObject.activeSelf) { Resume(); return; }
            Modal(false);
        }

        public void ReadControls()
        {
            if (!surface.gameObject.activeSelf) return;
            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton3)) ResetBoard();
            else if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Backspace) ||
                     Input.GetKeyDown(KeyCode.JoystickButton2)) Undo();
            else if (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.JoystickButton0)) Hint();
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) Move(Direction.Right);
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) Move(Direction.Left);
            else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) Move(Direction.Up);
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Move(Direction.Down);
            else
            {
                var pad = UnityEngine.InputSystem.Gamepad.current;
                if (pad == null) return;
                if (pad.dpad.right.wasPressedThisFrame) Move(Direction.Right);
                if (pad.dpad.left.wasPressedThisFrame) Move(Direction.Left);
                if (pad.dpad.up.wasPressedThisFrame) Move(Direction.Up);
                if (pad.dpad.down.wasPressedThisFrame) Move(Direction.Down);
            }
        }

        void Refresh()
        {
            view.Show(game.State);
            undo.interactable = game.Count > 0;
            int filled = 0;
            for (int i = 0; i < game.Board.Size; i++)
                if (game.State.Contains(i)) filled++;
            counter.text = $"Moves  {game.Count}     Par  {par}     Tiles  {filled}/{game.Board.Total}";
            if (game.Won) { tip.text = "All painted!"; return; }
            int remaining = Solver.Distance(game.Board, game.State, out _, out _);
            if (remaining == -1) { tip.text = "No route left. Undo or reset."; return; }
            tip.text = level switch
            {
                0 when game.Count == 0 => "Swipe or use arrows to paint every tile",
                0 => "Keep sliding until every tile is coral",
                1 => "You can't cross your own trail",
                2 => "Try a hint if you get stuck",
                >= 6 and < 12 => "Rocks stop a slide. Leave them unpainted.",
                12 or 13 or 15 => "Arrows turn your slide automatically",
                14 or 16 or 17 => "Follow the rails in either direction",
                >= 18 and < 24 => "Portals keep you moving the same way",
                _ when game.Board.Paired && game.Board.HasDocks => "Both slide together. Anchors stop a slide.",
                _ when game.Board.Paired => "Swipe to move both. The star follows.",
                _ when game.Board.HasDocks => "Anchors paint and stop your slide",
                _ when !Custom && Campaign.Levels[level].Contains("o") => "Portals keep your direction",
                _ => "Paint every cream tile"
            };
        }

        void Undo()
        {
            if (busy || game.Count == 0) return;
            game.Undo();
            Refresh();
            Chimes.Play(2);
        }

        void ResetBoard()
        {
            if (busy) return;
            game.Restart();
            Refresh();
        }

        void Hint()
        {
            if (busy) return;
            int remaining = Solver.Distance(game.Board, game.State, out Direction d, out _);
            tip.text = remaining > 0 ? $"Slide {d.ToString().ToLowerInvariant()} next" :
                remaining == -1 ? "Undo to find a winning route" : "Try a different route";
            Chimes.Play(5);
        }

        public void Move(Direction direction)
        {
            if (!surface.gameObject.activeSelf || game.Won) return;
            if (busy) { queued = direction; return; }
            var before = game.State;
            var twinPath = game.Board.Paired ? new List<int>() : null;
            var path = game.Move(direction, twinPath);
            StartCoroutine(Animate(before, direction, path, twinPath));
        }

        IEnumerator Animate(Position before, Direction direction, List<int> path, List<int> twinPath)
        {
            busy = true;
            var cat = view.Cat.rectTransform;
            float pitch = view.Pitch;
            if (path == null)
            {
                Chimes.Play(0);
                Vector2 bump = direction switch
                {
                    Direction.Left => Vector2.left, Direction.Right => Vector2.right,
                    Direction.Up => Vector2.up, _ => Vector2.down
                };
                Vector2 start = cat.anchoredPosition;
                if (Chimes.Motion)
                    for (float t = 0; t < 1; t += Time.unscaledDeltaTime * 8)
                    {
                        cat.anchoredPosition = start + bump * (.07f * pitch * Mathf.Sin(t * Mathf.PI));
                        yield return null;
                    }
                cat.anchoredPosition = start;
            }
            else
            {
                Coroutine follow = null;
                if (twinPath != null && twinPath.Count > 0)
                    follow = StartCoroutine(Glide(view.Twin.rectTransform, before.Twin, twinPath, path.Count == 0));
                yield return Glide(cat, before.Head, path, true);
                if (follow != null) yield return follow;
                Refresh();
                if (Chimes.Motion)
                    for (float t = 0; t < 1; t += Time.unscaledDeltaTime*8)
                    {
                        float s = .13f*Mathf.Sin(t*Mathf.PI);
                        cat.localScale = new Vector3(1+s, 1-s, 1);
                        yield return null;
                    }
                cat.localScale = Vector3.one;
                if (game.Won)
                {
                    if (!Custom) Progress.Record(level, game.Count);
                    yield return new WaitForSecondsRealtime(.24f);
                    Modal(true);
                    StartCoroutine(Celebrate());
                }
            }
            busy = false;
            var next = queued;
            queued = null;
            if (next.HasValue) Move(next.Value);
        }

        IEnumerator Glide(RectTransform cat, int from, List<int> path, bool sound)
        {
            for (int i = 0; i < path.Count; i++)
            {
                int to = path[i];
                var start = cat.anchoredPosition;
                var end = view.Center(to) + Vector2.up * view.Pitch * .08f;
                bool warp = game.Board[from] == TileType.Teleport && game.Board[to] == TileType.Teleport;
                float duration = warp ? .16f : Mathf.Min(.105f, .4f/path.Count);
                if (Chimes.Motion)
                    for (float t = 0; t < 1; t += Time.unscaledDeltaTime / duration)
                    {
                        float stretch = .09f * Mathf.Sin(Mathf.PI*t);
                        if (Mathf.Abs(end.y-start.y) > .1f) stretch *= -1;
                        cat.localScale = warp ? Vector3.one * Mathf.Abs(2*t-1) :
                            new Vector3(1+stretch, 1-stretch, 1);
                        cat.anchoredPosition = warp ? (t < .5f ? start : end) : Vector2.Lerp(start, end, t);
                        yield return null;
                    }
                cat.anchoredPosition = end;
                cat.localScale = Vector3.one;
                view.Paint(to);
                if (sound && (Chimes.Motion || i == 0)) Chimes.Play(warp ? 8 : 2 + i%5);
                from = to;
            }
        }

        RectTransform dialog;
        void Resume()
        {
            dialog.gameObject.SetActive(false);
            Destroy(dialog.gameObject);
            surface.gameObject.SetActive(true);
            EventSystem.current.sendNavigationEvents = false;
            Focus(null);
        }

        void Modal(bool won)
        {
            surface.gameObject.SetActive(false);
            EventSystem.current.sendNavigationEvents = true;
            dialog = Node(transform, "Dialog", 0, 0, 665, 970);
            Pic(dialog, "panel", 0, -30, 570, 667);
            Pic(dialog, null, 0, 304, 198, 198).sprite = Wardrobe.Face(won ? Mood.Happy : Mood.Idle);
            bool last = level == Campaign.Levels.Length - 1;
            string title = !won ? "Paused" : last ? "All clear!" : game.Count == par ? "Perfect!" : "Level clear!";
            Label(dialog, title, 0, 133, 70, 520);
            if (won && game.Count == par) Pic(dialog, "i-star", 100, 246, 84, 84);
            string score = won ? $"{game.Count} moves    /    Par {par}" : "Slide to paint every cream tile";
            Label(dialog, score, 0, 49, 35, 490);
            var main = ActionButton(dialog, !won ? "Resume" : Custom ? "Edit" : last ? "Levels" : "Next level",
                !won ? "play" : "right", 0, -65, 423, 109, () =>
                {
                    if (!won) Resume();
                    else if (Custom || last) Leave();
                    else app.StartLevel(level + 1);
                }, "gold", 43);
            ActionButton(dialog, "", "home", -154, -219, 111, 103, app.Home);
            ActionButton(dialog, "", "reset", 0, -219, 111, 103, () => { Resume(); ResetBoard(); });
            ActionButton(dialog, "", Custom ? "edit" : "levels", 154, -219, 111, 103, Leave);
            Focus(main);
        }

        IEnumerator Celebrate()
        {
            for (int i = 0; i < 4; i++)
            {
                Chimes.Play(2 + i*2);
                if (Chimes.Motion)
                    for (int j = 0; j < 6; j++) StartCoroutine(Spark(i*6+j));
                yield return new WaitForSecondsRealtime(.1f);
            }
        }

        IEnumerator Spark(int i)
        {
            var star = Pic(dialog, "spark", 0, 0, 49, 49).rectTransform;
            float side = i%2 == 0 ? -1 : 1;
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime*1.15f)
            {
                star.anchoredPosition = new Vector2(side*(98+t*(134+i%5*47)), 240+t*(630+i%7*48)-1100*t*t);
                star.localScale = Vector3.one * (1-t);
                star.localEulerAngles = Vector3.forward * 270*t;
                yield return null;
            }
            Destroy(star.gameObject);
        }
    }
}
