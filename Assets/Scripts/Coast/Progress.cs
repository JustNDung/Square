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
        static string testDraft = "";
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
        const string DraftKey = "coast.draft";
        public static string Draft
        {
            get => Testing ? testDraft : PlayerPrefs.GetString(DraftKey, "");
            set
            {
                if (Testing) { testDraft = value; return; }
                PlayerPrefs.SetString(DraftKey, value);
                PlayerPrefs.Save();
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
