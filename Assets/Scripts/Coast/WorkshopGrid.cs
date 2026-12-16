using System;
using System.Collections.Generic;
using Square.Puzzle;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public sealed class WorkshopGrid : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        int width, height;
        float pitch;
        Button[] cells;
        string drawn;
        Action<int, bool> stamp;
        Action finish;
        int? pointer;
        readonly HashSet<int> visited = new();
        Vector2 previous;
        public bool Dragging => pointer.HasValue;

        public static void Tile(Transform parent, char symbol, float x, float y, float size)
        {
            bool actor = symbol == 'S' || symbol == 'T';
            var kind = actor ? TileType.None : (TileType)Board.Symbols.IndexOf(symbol);
            var tile = BoardView.Cell(parent, kind, x, y, size);
            if (!actor) return;
            Pic(tile.transform, null, 0, size*.06f, size*.89f, size*.89f).sprite = Wardrobe.Face();
            if (symbol == 'T') Pic(tile.transform, "i-star", size*.3f, size*.29f, size*.43f, size*.43f);
        }

        public static void Preview(Transform parent, WorkshopDraft draft, float y, float span)
        {
            float step = span / Mathf.Max(draft.Width, draft.Height);
            var data = draft.Cells;
            for (int i = 0; i < data.Length; i++)
                Tile(parent, data[i], (i%draft.Width - (draft.Width-1)*.5f)*step,
                    y + ((draft.Height-1)*.5f - i/draft.Width)*step, step);
        }

        public static WorkshopGrid Create(Transform parent, WorkshopDraft draft, Action<int, bool> stamp, Action finish)
        {
            float pitch = 464f / Mathf.Max(draft.Width, draft.Height);
            var tray = Pic(parent, "dark", 0, 44, draft.Width*pitch + 28, draft.Height*pitch + 35);
            var grid = tray.gameObject.AddComponent<WorkshopGrid>();
            grid.width = draft.Width;
            grid.height = draft.Height;
            grid.pitch = pitch;
            grid.stamp = stamp;
            grid.finish = finish;
            grid.cells = new Button[grid.width * grid.height];
            for (int i = 0; i < grid.cells.Length; i++)
            {
                int index = i;
                var hit = Pic(grid.transform, null, (i%grid.width-(grid.width-1)*.5f)*pitch,
                    ((grid.height-1)*.5f-i/grid.width)*pitch + 4, pitch, pitch);
                hit.name = "Cell " + i;
                hit.color = Color.clear;
                hit.raycastTarget = true;
                var button = hit.gameObject.AddComponent<Button>();
                var colors = button.colors;
                colors.selectedColor = new Color(.65f, .95f, 1);
                colors.highlightedColor = new Color(.8f, .95f, 1);
                button.colors = colors;
                button.onClick.AddListener(() =>
                {
                    if (grid.Dragging) return;
                    stamp(index, false);
                    finish();
                });
                grid.cells[i] = button;
            }
            grid.Draw(draft);
            return grid;
        }

        public void Draw(WorkshopDraft draft)
        {
            string next = draft.Cells;
            for (int i = 0; i < cells.Length; i++)
            {
                if (drawn != null && drawn[i] == next[i]) continue;
                Transform slot = cells[i].transform;
                foreach (Transform old in slot)
                {
                    old.gameObject.SetActive(false);
                    Destroy(old.gameObject);
                }
                Tile(slot, next[i], 0, 0, pitch);
                cells[i].targetGraphic = slot.GetChild(slot.childCount-1).GetComponent<Image>();
            }
            drawn = next;
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (Dragging || e.button != PointerEventData.InputButton.Left) return;
            pointer = e.pointerId;
            visited.Clear();
            previous = Local(e.pressPosition, e.pressEventCamera);
            Paint(previous);
        }

        Vector2 Local(Vector2 screen, Camera camera)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, screen, camera, out var p);
            return new Vector2(width*.5f + p.x/pitch, height*.5f - (p.y-4)/pitch);
        }

        public void OnDrag(PointerEventData e)
        {
            if (pointer != e.pointerId) return;
            Vector2 point = Local(e.position, e.pressEventCamera);
            // Sample the segment even if the pointer jumped over a tile between frames.
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(previous, point)*3));
            for (int i = 1; i <= steps; i++) Paint(Vector2.Lerp(previous, point, i/(float)steps));
            previous = point;
        }

        void Paint(Vector2 point)
        {
            int x = Mathf.FloorToInt(point.x), y = Mathf.FloorToInt(point.y);
            if (x < 0 || x >= width || y < 0 || y >= height) return;
            int index = y*width + x;
            if (visited.Add(index)) stamp(index, true);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (pointer != e.pointerId) return;
            pointer = null;
            finish();
        }
    }
}
