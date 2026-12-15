using Square.Puzzle;
using UnityEngine;

namespace Square.Coast
{
    public static class Progress
    {
        public static int Best(int index) => PlayerPrefs.GetInt("coast.best." + index);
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
            PlayerPrefs.SetInt("coast.best." + level, moves);
            PlayerPrefs.Save();
        }
    }
}
