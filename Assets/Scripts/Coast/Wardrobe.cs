using System;
using UnityEngine;
using UnityEngine.UI;
using static Square.Coast.CoastUI;

namespace Square.Coast
{
    public enum Mood { Idle, Blink, Happy }

    public static class Wardrobe
    {
        const int PageSize = 9;
        static readonly string[] Groups =
            { "Beach buddies", "Lagoon", "Picnic", "Harbor jobs", "Sky", "Celebrations" };
        static readonly string[] Names =
        {
            "Coral", "Cherry", "Panda", "Cinnamon", "Peaches", "Biscuit", "Maple", "Mochi", "Tango",
            "Spout", "Inky", "Reef", "Kelp", "Lotus", "Pebble", "Chomp", "Pip", "Skipper",
            "Berry", "Clementine", "Melon", "Guac", "Sunny", "Kiwi", "Custard", "Sprinkles", "Onigiri",
            "Captain", "Scuba", "Chef", "Black Fin", "Lookout", "Painter", "Scout", "Medic", "Builder",
            "Beacon", "Orbit", "Luna", "Ray", "Mystic", "Ember", "Prism", "Sentry", "Nova",
            "Squash", "Count", "Wisp", "Honey", "Dot", "Lily", "Noel", "Snowcap", "Ribbon"
        };
        static readonly Sprite[,] Frames = new Sprite[Names.Length, 3];
        static int current = -1;
        static int Current
        {
            get
            {
                if (current < 0) current = Mathf.Max(0, Array.IndexOf(Names, Progress.Skin));
                return current;
            }
        }
        public static Sprite Face(Mood mood = Mood.Idle) => Frame(Current, mood);

        static Sprite Frame(int id, Mood mood)
        {
            if (id == 0)
                return Art(mood == Mood.Idle ? "cat" : mood == Mood.Happy ? "happy" : "blink");
            int index = (int)mood;
            if (Frames[id, index]) return Frames[id, index];
            string key = Names[id].ToLowerInvariant().Replace(' ', '-');
            var sheet = Resources.Load<Texture2D>("Coast/Skins/" + key);
            if (!sheet || sheet.width != sheet.height*3)
                throw new InvalidOperationException("Invalid skin strip " + key);
            float side = sheet.height;
            var frame = Sprite.Create(sheet, new Rect(index*side, 0, side, side), Vector2.one*.5f,
                100, 0, SpriteMeshType.FullRect);
            frame.name = key + "-" + mood;
            return Frames[id, index] = frame;
        }

        public static void Validate()
        {
            if (Names.Length != Groups.Length*PageSize) throw new InvalidOperationException("Incomplete collection");
            for (int id = 0; id < Names.Length; id++)
                foreach (Mood mood in Enum.GetValues(typeof(Mood)))
                    if (!Frame(id, mood)) throw new InvalidOperationException("Missing skin " + Names[id]);
        }

        public static void Open(InitSceneUIManager app, int collection = -1)
        {
            if (collection < 0) collection = Current / PageSize;
            var page = app.Page("Wardrobe", app.Home);
            ActionButton(page, "", "home", -264, 437, 90, 90, app.Home);
            Pic(page, "cream", 0, 436, 386, 95);
            Label(page, "Skins", 0, 441, 51, 327);
            Pic(page, "panel", 0, 5, 583, 721);
            Label(page, Groups[collection], 0, 304, 47, 520);
            for (int slot = 0; slot < PageSize; slot++)
            {
                int id = collection * PageSize + slot;
                bool equipped = Current == id;
                var button = ActionButton(page, "", null, (slot%3-1)*176, 162-slot/3*169, 158, 153, () =>
                {
                    current = id;
                    Progress.Skin = Names[id];
                    Chimes.Play(4);
                    Open(app, collection);
                }, equipped ? "gold" : "ice");
                button.name = Names[id];
                Pic(button.transform, null, 0, 5, 130, 130).sprite = Frame(id, Mood.Idle);
                if (equipped)
                {
                    var badge = Pic(button.transform, "mint", 56, 54, 49, 49);
                    Pic(badge.transform, "i-check", 0, 2, 33, 33);
                }
                if (equipped || (slot == 0 && Current/PageSize != collection)) Focus(button);
            }
            Label(page, $"{collection+1} / {Groups.Length}", 0, -303, 32, 166);
            int count = Groups.Length;
            ActionButton(page, "", "back", -222, -429, 110, 94,
                () => Open(app, (collection+count-1)%count));
            ActionButton(page, "", "right", 222, -429, 110, 94,
                () => Open(app, (collection+1)%count));
            var done = ActionButton(page, Names[Current], null, 0, -429, 292, 95, app.Home, "gold", 35);
            done.name = "Done";
            done.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(34, 5);
            done.GetComponentInChildren<Text>().rectTransform.sizeDelta = new Vector2(179, 52);
            Pic(done.transform, null, -91, 4, 72, 72).sprite = Face(Mood.Happy);
        }
    }
}
