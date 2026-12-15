using Square.Puzzle;
using UnityEngine;

namespace Square.Coast
{
    public static class Progress
    {
        // A player smoke test must neither read nor overwrite the player's records.
        static readonly bool Testing =
#if UNITY_STANDALONE_WIN
            PlayerSmoke.Active;
#else
            false;
#endif
        static readonly int[] TestScores = new int[Campaign.Levels.Length];
        static readonly string[] TestDrafts = new string[WorkshopBook.Count];
        static int testSlot;
        static string testSkin = "Coral";
        public static string Skin
        {
            get => Testing ? testSkin : PlayerPrefs.GetString("coast.skin", "Coral");
            set
            {
                if (Testing) { testSkin = value; return; }
                PlayerPrefs.SetString("coast.skin", value);
                PlayerPrefs.Save();
            }
        }
        public static int DraftSlot
        {
            get => Testing ? testSlot : Mathf.Clamp(PlayerPrefs.GetInt("coast.slot"), 0, WorkshopBook.Count - 1);
            set
            {
                if (Testing) { testSlot = value; return; }
                PlayerPrefs.SetInt("coast.slot", value);
                PlayerPrefs.Save();
            }
        }

        public static string LoadDraft(int slot)
        {
            if (Testing) return TestDrafts[slot];
            return PlayerPrefs.GetString("coast.workshop." + slot,
                slot == 0 ? PlayerPrefs.GetString("coast.draft", "") : "");
        }

        public static void SaveDraft(int slot, string layout)
        {
            if (Testing) { TestDrafts[slot] = layout; return; }
            PlayerPrefs.SetString("coast.workshop." + slot, layout);
        }

        public static void FlushDrafts()
        {
            if (!Testing) PlayerPrefs.Save();
        }

        // Never read or overwrite the user's clipboard during automatic tests.
        static string testClipboard;
        public static string BoardClipboard
        {
            get => Testing ? testClipboard : GUIUtility.systemCopyBuffer;
            set
            {
                if (Testing) testClipboard = value;
                else GUIUtility.systemCopyBuffer = value;
            }
        }

        public static int Best(int index) => Testing ? TestScores[index] : PlayerPrefs.GetInt("coast.best." + index);
        public static int Cleared
        {
            get
            {
                int n = 0;
                while (n < Campaign.Levels.Length && Best(n) > 0) n++;
                return n;
            }
        }

        public static void Record(int level, int moves)
        {
            if (Best(level) > 0 && Best(level) <= moves) return;
            if (Testing) { TestScores[level] = moves; return; }
            PlayerPrefs.SetInt("coast.best." + level, moves);
            PlayerPrefs.Save();
        }
    }
}
