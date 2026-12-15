using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Square.Coast
{
    public static class CoastUI
    {
        public static readonly Color Ink = new Color32(18, 54, 85, 255);
        static readonly Dictionary<string, Sprite> Sprites = new();
        static Font font;

        public static Sprite Art(string key)
        {
            if (Sprites.TryGetValue(key, out var cached) && cached) return cached;
            var tex = Resources.Load<Texture2D>("Coast/" + key);
            var border = tex.width == 128 ? Vector4.one * 39 : Vector4.zero;
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect, border);
            sprite.name = key;
            return Sprites[key] = sprite;
        }

        public static RectTransform Node(Transform parent, string name, float x, float y, float w, float h)
        {
            var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            r.SetParent(parent, false);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x, y);
            return r;
        }

        public static Image Pic(Transform parent, string key, float x, float y, float w, float h)
        {
            var image = Node(parent, key ?? "Shade", x, y, w, h).gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            if (key != null)
            {
                image.sprite = Art(key);
                if (image.sprite.border.x > 0) image.type = Image.Type.Sliced;
            }
            return image;
        }

        public static Text Label(Transform parent, string text, float x, float y, int size, float width, bool light = false)
        {
            if (!font) font = Resources.Load<Font>("Coast/LilitaOne-Regular");
            var label = Node(parent, "Label", x, y, width, size * 1.45f).gameObject.AddComponent<Text>();
            label.raycastTarget = false;
            label.font = font;
            label.fontSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = light ? Color.white : Ink;
            label.text = text;
            return label;
        }

        public static Button ActionButton(Transform parent, string text, string icon, float x, float y,
            float width, float height, Action action, string skin = "cream", int size = 34)
        {
            var image = Pic(parent, skin, x, y, width, height);
            image.name = text.Length == 0 ? icon : text;
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.highlightedColor = new Color(.88f, 1, 1);
            colors.pressedColor = new Color(.73f, .86f, .94f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(.68f, .78f, .85f);
            colors.fadeDuration = .075f;
            button.colors = colors;
            float iconWidth = Mathf.Min(height * .57f, width * .58f);
            bool both = text.Length > 0 && icon != null;
            if (icon != null) Pic(image.transform, "i-" + icon, both ? -width * .31f : 0, 4, iconWidth, iconWidth);
            if (text.Length > 0) Label(image.transform, text, both ? width * .1f : 0, 5,
                size, width * (both ? .60f : .86f));
            button.onClick.AddListener(() => { Chimes.Play(1); action(); });
            image.gameObject.AddComponent<ButtonFeel>();
            return button;
        }

        public static void Focus(Button first)
        {
            EventSystem.current.SetSelectedGameObject(first ? first.gameObject : null);
        }
    }

    public sealed class ButtonFeel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        bool down, over, focused;
        public void OnPointerDown(PointerEventData e) => down = true;
        public void OnPointerUp(PointerEventData e) => down = false;
        public void OnPointerEnter(PointerEventData e) => over = true;
        public void OnPointerExit(PointerEventData e) => over = false;
        public void OnSelect(BaseEventData e) => focused = true;
        public void OnDeselect(BaseEventData e) => focused = false;

        void Update()
        {
            float target = down ? .92f : over || focused ? 1.055f : 1;
            float scale = Mathf.MoveTowards(transform.localScale.x, target, Time.unscaledDeltaTime * 2.5f);
            if (scale != transform.localScale.x) transform.localScale = Vector3.one * scale;
        }
    }
}
