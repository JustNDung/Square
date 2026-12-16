using System;
using Square.Coast;
using Square.Puzzle;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Square.Coast.CoastUI;

public sealed class InitSceneUIManager : MonoBehaviour
{
    RectTransform sea, safe, page;
    CanvasScaler scaler;
    Rect previousSafe;
    Vector2 previousSize;
    Action back;
    Image mascot;
    PlaySession session;
    public int Island { get; private set; }


    void Start()
    {
        Application.targetFrameRate = 60;
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.captureAllKeyboardInput = false;
#endif
        Chimes.Init(gameObject);
        scaler = GetComponent<CanvasScaler>();
        sea = Pic(transform, "sea", 0, 0, 2048, 1152).rectTransform;
        safe = Node(transform, "Safe area", 0, 0, 670, 1010);
        Fit();
        Home();
    }

    void Fit()
    {
        Rect area = Screen.safeArea;
        Vector2 size = new Vector2(Screen.width, Screen.height);
        if (area == previousSafe && size == previousSize) return;
        previousSafe = area;
        previousSize = size;
        float scale = Mathf.Max(.01f, Mathf.Min(area.width / 670, area.height / 1010));
        scaler.scaleFactor = scale;
        safe.anchoredPosition = (area.center - size * .5f) / scale;
        sea.sizeDelta = new Vector2(2048, 1152) * Mathf.Max(size.x / 2048, size.y / 1152) / scale;
    }

    void Update()
    {
        Fit();
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1))
        {
            back?.Invoke();
            return;
        }
        if (session) session.ReadControls();
        if (mascot && Chimes.Motion)
        {
            float t = Time.unscaledTime;
            mascot.rectTransform.anchoredPosition = Vector2.up * (44 + 9 * Mathf.Sin(t * 2.8f));
            mascot.transform.localEulerAngles = Vector3.forward * (5 * Mathf.Sin(t * 1.8f));
            mascot.sprite = Wardrobe.Face(t % 3.7f < .13f ? Mood.Blink : Mood.Idle);
        }
    }

    public RectTransform Page(string name, Action onBack)
    {
        if (page)
        {
            page.gameObject.SetActive(false);
            Destroy(page.gameObject);
        }
        mascot = null;
        session = null;
        back = onBack;
        EventSystem.current.sendNavigationEvents = true;
        page = Node(safe, name, 0, 0, 670, 1010);
        return page;
    }

    public void Home()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Page("Home", null);
#else
        Page("Home", Quit);
        ActionButton(page, "", "close", -269, 439, 85, 85, Quit);
#endif
        int cleared = Progress.Cleared;
        Island = Mathf.Min(cleared / Campaign.PerIsland, Campaign.Islands.Length - 1);
        ActionButton(page, "Skins", "shirt", 0, 439, 218, 82, () => Wardrobe.Open(this), "cream", 35);
        ActionButton(page, "", Chimes.Enabled ? "sound" : "mute", 269, 439, 85, 85, Settings);
        Pic(page, "title", 0, 280, 665, 210);
        Pic(page, "dark", 0, -65, 385, 104);
        for (int i = -1; i <= 1; i++) Pic(page, i > 0 ? "tile" : "paint", i*117, -60, 117, 77);
        mascot = Pic(page, null, 0, 44, 218, 218);
        mascot.sprite = Wardrobe.Face();
        mascot.raycastTarget = true;
        var change = mascot.gameObject.AddComponent<Button>();
        change.navigation = new Navigation { mode = Navigation.Mode.None };
        change.onClick.AddListener(() => Wardrobe.Open(this));
        Pic(page, "spark", -165, 80, 68, 68);
        Pic(page, "spark", 146, 112, 54, 54);
        Pic(page, "spark", 183, 65, 32, 32);
        bool finished = cleared == Campaign.Levels.Length;
        var play = ActionButton(page, cleared == 0 ? "PLAY" : finished ? "REPLAY" : "CONTINUE",
            "play", 0, -220, 420, 123, () => StartLevel(finished ? 0 : cleared), "gold", 56);
        ActionButton(page, "Levels", "levels", -139, -348, 260, 91, () => Levels(Island));
        ActionButton(page, "Workshop", "edit", 139, -348, 260, 91, Workshop);
        Label(page, $"{cleared} / {Campaign.Levels.Length} levels cleared", 0, -438, 29, 480, true);
        Focus(play);
    }

    void Settings()
    {
        Page("Settings", Home);
        Pic(page, "panel", 0, 0, 560, 625);
        Label(page, "Settings", 0, 220, 58, 450);
        var sound = ActionButton(page, Chimes.Enabled ? "Sound on" : "Sound off",
            Chimes.Enabled ? "sound" : "mute", 0, 83, 417, 91, () => Toggle("sound", Chimes.Enabled), "ice");
        ActionButton(page, Chimes.Motion ? "Motion on" : "Motion off", null, 0, -30, 417, 91,
            () => Toggle("motion", Chimes.Motion), "ice");
        ActionButton(page, "Done", "check", 0, -189, 350, 101, Home, "gold", 42);
        Focus(sound);
    }

    void Toggle(string key, bool wasOn)
    {
        PlayerPrefs.SetInt("coast." + key, wasOn ? 0 : 1);
        PlayerPrefs.Save();
        Settings();
    }

    void Quit()
    {
        Page("Quit", Home);
        Pic(page, "panel", 0, 0, 535, 326);
        Label(page, "Leave Square?", 0, 68, 56, 480);
        var stay = ActionButton(page, "Stay", null, -116, -59, 207, 92, Home, "gold");
        ActionButton(page, "Quit", null, 116, -59, 207, 92, () => Application.Quit());
        Focus(stay);
    }

    public void Levels(int island)
    {
        Page("Levels", Home);
        Island = island;
        ActionButton(page, "", "home", -264, 432, 90, 90, Home);
        ActionButton(page, "Islands", "levels", 184, 432, 246, 90, IslandIndex);
        Pic(page, "panel", 0, 0, 600, 715);
        Label(page, $"ISLAND {island+1}", 0, 276, 31, 340);
        Label(page, Campaign.Islands[island], 0, 210, 58, 485);
        int cleared = Progress.Cleared;
        Button first = null;
        for (int slot = 0; slot < Campaign.PerIsland; slot++)
        {
            int index = island*Campaign.PerIsland + slot;
            bool locked = index > cleared;
            int best = Progress.Best(index);
            var b = ActionButton(page, locked ? "" : (index+1).ToString(), locked ? "lock" : null,
                (slot%3 - 1)*172, 58 - slot/3*172, 147, 145, () => StartLevel(index),
                locked ? "ice" : best > 0 ? "mint" : "gold", 55);
            b.interactable = !locked;
            if (best > 0)
            {
                int par = Par(new Board(Campaign.Levels[index]));
                Pic(b.transform, best <= par ? "i-star" : "i-check", 49, 49, 48, 48);
            }
            if (index == cleared || (!locked && !first)) first = b;
        }
        Label(page, "Gold star for matching par", 0, -266, 30, 495);
        var prev = ActionButton(page, "", "back", -176, -428, 109, 89, () => Levels(island-1));
        prev.interactable = island > 0;
        var next = ActionButton(page, "", "right", 176, -428, 109, 89, () => Levels(island+1));
        next.interactable = island+1 < Campaign.Islands.Length;
        Label(page, $"{island+1} / {Campaign.Islands.Length}", 0, -429, 39, 180, true);
        Focus(first ? first : prev);
    }

    void IslandIndex()
    {
        Page("Island index", () => Levels(Island));
        ActionButton(page, "", "back", -264, 437, 90, 90, () => Levels(Island));
        Label(page, "All islands", 0, 437, 55, 400);
        Pic(page, "panel", 0, -45, 598, 821);
        int cleared = Progress.Cleared;
        Button selected = null;
        for (int i = 0; i < Campaign.Islands.Length; i++)
        {
            int index = i;
            int start = i * Campaign.PerIsland;
            string skin = cleared >= start+Campaign.PerIsland ? "mint" : cleared >= start ? "gold" : "ice";
            var b = ActionButton(page, (i+1).ToString(), null, (i%5-2)*109, 292-i/5*95,
                98, 86, () => Levels(index), skin, 36);
            if (i == Island) selected = b;
        }
        Focus(selected);
    }

    public static int Par(Board board) => Solver.Distance(board, board.Start, out _, out _);

    public void StartLevel(int index, string custom = null)
    {
        if (index >= 0) Island = index / Campaign.PerIsland;
        var board = new Board(custom ?? Campaign.Levels[index]);
        Page("Game", () => session.Back());
        Focus(null);
        EventSystem.current.sendNavigationEvents = false;
        session = page.gameObject.AddComponent<PlaySession>();
        session.Setup(this, index, board);
    }

    WorkshopBook drafts;
    public void Workshop()
    {
        drafts ??= new WorkshopBook();
        LocalWorkshop workshop = null;
        Page("Workshop", () => workshop.Back());
        workshop = page.gameObject.AddComponent<LocalWorkshop>();
        workshop.Open(this, drafts);
    }
}
