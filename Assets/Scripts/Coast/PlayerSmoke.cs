#if UNITY_STANDALONE_WIN
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Square.Puzzle;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Square.Coast
{
    // Opt-in player checks. Screenshots go alongside the executable, outside Square_Data.
    public sealed class PlayerSmoke : MonoBehaviour
    {
        public static readonly bool Active = Environment.GetCommandLineArgs().Contains("-square-smoke");

        [RuntimeInitializeOnLoadMethod]
        static void Boot()
        {
            if (Active) new GameObject("Smoke checks").AddComponent<PlayerSmoke>();
        }

        void OnEnable()
        {
            Application.runInBackground = true;
            Application.logMessageReceived += Check;
        }

        void OnDisable() => Application.logMessageReceived -= Check;
        void Check(string msg, string stack, LogType kind)
        {
            if (kind == LogType.Exception || kind == LogType.Error || kind == LogType.Assert)
                Application.Quit(1);
        }

        static void Press(string key)
        {
            // In a hidden player, layout may not have run since the preceding screen change.
            Canvas.ForceUpdateCanvases();
            var b = FindObjectsByType<Button>(FindObjectsSortMode.None).First(x => x.name == key && x.interactable);
            var center = RectTransformUtility.WorldToScreenPoint(null, b.transform.position);
            var data = new PointerEventData(EventSystem.current) { position = center };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, hits);
            if (hits.Count == 0 || hits[0].gameObject.GetComponentInParent<Button>() != b)
                throw new InvalidOperationException($"Unreachable button {key} at {center}. Hits " +
                    string.Join(", ", hits.Select(h => h.gameObject.name)));
            ExecuteEvents.Execute(b.gameObject, data, ExecuteEvents.pointerClickHandler);
        }

        static IEnumerator Capture(string name)
        {
            yield return new WaitForSecondsRealtime(.2f);
            yield return new WaitForEndOfFrame();
            var frame = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            var rect = new Rect(0, 0, Screen.width, Screen.height);
            var canvas = FindFirstObjectByType<InitSceneUIManager>().GetComponent<Canvas>();
            var cam = Camera.main;
            var surface = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
            var old = RenderTexture.active;
            cam.targetTexture = surface;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = surface;
            frame.ReadPixels(rect, 0, 0);
            RenderTexture.active = old;
            cam.targetTexture = null;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            RenderTexture.ReleaseTemporary(surface);
            if (frame.GetPixel(10, 10).maxColorComponent < .02f)
                throw new InvalidOperationException("Empty frame " + name);
            var path = Path.Combine(Application.dataPath, "..", $"check-{Screen.width}-{name}.png");
            File.WriteAllBytes(path, frame.EncodeToPNG());
            Destroy(frame);
        }

        static void CheckWorkshopStroke()
        {
            var grid = FindFirstObjectByType<WorkshopGrid>();
            var data = new PointerEventData(EventSystem.current) { pointerId = 8 };
            Vector2 Point(int i) => RectTransformUtility.WorldToScreenPoint(null, grid.transform.Find("Cell " + i).position);
            data.pressPosition = Point(20);
            data.position = Point(24);
            grid.OnBeginDrag(data);
            grid.OnDrag(data);
            grid.OnEndDrag(data);
            if (!Progress.LoadDraft(0).EndsWith("/#####")) throw new Exception("Missed tiles in stroke");
            Press("undo");
            if (Progress.LoadDraft(0).Contains("#")) throw new Exception("Stroke undo failed");
        }

        IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(.65f);
            var shell = FindFirstObjectByType<InitSceneUIManager>();
            Wardrobe.Validate();
            yield return Capture("home");
            Press("Skins");
            yield return Capture("skins");
            Press("Cherry");
            yield return Capture("equipped");
            Press("right");
            yield return Capture("lagoon");
            Press("right");
            yield return Capture("picnic");
            Press("right");
            yield return Capture("jobs");
            Press("Captain");
            yield return Capture("captain");
            Press("Done");
            if (Progress.Skin != "Captain" || Wardrobe.Face().name != "captain-Idle")
                throw new InvalidOperationException("Skin selection did not persist");
            yield return Capture("newhome");
            Press("Levels");
            yield return Capture("levels");
            Press("Islands");
            yield return Capture("index");
            Press("1");
            yield return Capture("first");
            Press("1");
            yield return Capture("play");
            var swipe = FindFirstObjectByType<SwipeArea>();
            var e = new PointerEventData(EventSystem.current) { position = new Vector2(200,200) };
            swipe.OnPointerDown(e);
            e.position += Vector2.right * Screen.width * .25f;
            swipe.OnPointerUp(e);
            yield return new WaitForSecondsRealtime(.55f);
            Press("Undo");
            yield return null;
            Press("Hint");
            Press("pause");
            yield return Capture("pause");
            Press("Resume");
            var play = FindFirstObjectByType<PlaySession>();
            foreach (var d in new[] { Direction.Right, Direction.Down, Direction.Left, Direction.Up, Direction.Right })
            {
                play.Move(d);
                yield return new WaitForSecondsRealtime(.42f);
            }
            yield return Capture("win");
            if (Progress.Best(0) != 5) throw new InvalidOperationException("Score was not recorded");
            Press("Next level");
            yield return Capture("next");
            Press("levels");
            yield return Capture("progress");
            Press("home");
            yield return Capture("continue");
            Press("Workshop");
            yield return Capture("workshop");
            CheckWorkshopStroke();
            Press("Portal");
            Press("Cell 1");
            Press("Test board");
            yield return Capture("invalid");
            if (!FindFirstObjectByType<LocalWorkshop>()) throw new InvalidOperationException("Unpaired portal accepted");
            Press("undo");
            yield return null;
            Press("Test board");
            yield return Capture("test");
            Press("edit");
            yield return Capture("returned");
            Press("redo");
            Press("undo");
            Press("Size");
            yield return Capture("size");
            Press("Narrower");
            Press("Narrower");
            Press("Shorter");
            Press("Shorter");
            Press("Apply size");
            yield return Capture("resized");
            Press("Anchor");
            Press("Cell 1");
            Press("Twin");
            Press("Cell 3");
            Press("Rock");
            Press("Cell 6");
            Press("Cell 7");
            Press("Cell 8");
            yield return Capture("custom");
            Press("Share");
            yield return Capture("codes");
            Press("Copy code");
            if (Progress.BoardClipboard != "SQ1:S!./T../###") throw new Exception("Invalid share code");
            Press("back");
            yield return Capture("editor");
            Press("Boards");
            yield return Capture("boards");
            Press("Board 2");
            yield return Capture("second");
            Press("Share");
            yield return Capture("paste");
            Press("Paste code");
            yield return Capture("pasted");
            if (new WorkshopBook().Current.Layout != "S!./T../###") throw new Exception("Board reload failed");
            Press("Test board");
            yield return Capture("duo");
            var testSession = FindFirstObjectByType<PlaySession>();
            testSession.Move(Direction.Right);
            testSession.Move(Direction.Right);
            yield return new WaitForSecondsRealtime(1.6f);
            yield return Capture("customwin");
            Press("Edit");
            yield return Capture("editagain");
            Press("undo");
            if (Progress.LoadDraft(1).Contains("T") || !Progress.LoadDraft(0).Contains("T"))
                throw new Exception("Test return lost undo or changed another slot");
            Press("Size");
            yield return Capture("expand");
            for (int i = 0; i < 3; i++)
            {
                Press("Wider");
                Press("Taller");
            }
            Press("Apply size");
            yield return Capture("large");
            Press("Anchor");
            Press("Cell 63");
            if (new WorkshopBook().Current.Cells[63] != '!') throw new Exception("Last cell inaccessible");
            Press("undo");
            Press("undo");
            yield return Capture("restored");
            Press("Twin");
            Press("Cell 24");
            Press("Portal");
            Press("Cell 3");
            Press("Cell 21");
            Press("Rock");
            Press("Cell 7");
            Press("Cell 17");
            Press("Anchor");
            Press("Cell 12");
            Press("Rail");
            Press("Cell 10");
            Press("Arrow");
            Press("Cell 14");
            Press("Cell 14");
            if (Progress.LoadDraft(1) != "S..o./..#../-.!.v/..#../.o..T")
                throw new Exception("Workshop tools failed");
            yield return Capture("palette");
            shell.StartLevel(24);
            yield return Capture("dock");
            shell.StartLevel(60);
            yield return Capture("pair");
            shell.StartLevel(Campaign.Levels.Length-1);
            yield return Capture("last");
            var final = new Run(new Board(Campaign.Levels[Campaign.Levels.Length-1]));
            var session = FindFirstObjectByType<PlaySession>();
            while (!final.Won)
            {
                if (Solver.Distance(final.Board, final.State, out var dir, out _) < 1)
                    throw new InvalidOperationException("No final route");
                final.Move(dir);
                session.Move(dir);
                float deadline = Time.unscaledTime + 4;
                while (session.Animating && Time.unscaledTime < deadline) yield return null;
                if (session.Animating) throw new InvalidOperationException("Animation stalled");
            }
            yield return Capture("complete");
            if (Progress.Best(Campaign.Levels.Length-1) != final.Count)
                throw new InvalidOperationException("Final score mismatch");
            Debug.Log("SQUARE SMOKE PASSED");
            Application.Quit();
        }
    }
}
#endif
