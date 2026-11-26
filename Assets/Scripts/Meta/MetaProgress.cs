using UnityEngine;

namespace SurvivalGame.Meta
{
    /// <summary>Progress between runs (menu coins, chef level), saved in PlayerPrefs.</summary>
    public static class MetaProgress
    {
        private const string DollarsKey = "meta.dollars";
        private const string LevelKey = "meta.level";
        private const string ChaptersKey = "meta.chapters";
        private const string IntroKey = "meta.introSeen";

        /// <summary>The intro story is shown only on the very first launch.</summary>
        public static bool IntroSeen
        {
            get => PlayerPrefs.GetInt(IntroKey, 0) == 1;
            set { PlayerPrefs.SetInt(IntroKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Chapter opened by the last victory: the menu plays its unlock animation once. -1 - none.</summary>
        public static int PendingUnlock { get; set; } = -1;

        private const string SelectedKey = "meta.selectedChapter";

        /// <summary>Chapter chosen in the menu (0-based); the game run belongs to it. Saved between launches.</summary>
        public static int SelectedChapter
        {
            get => PlayerPrefs.GetInt(SelectedKey, 0);
            set { PlayerPrefs.SetInt(SelectedKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>How many chapters are completed. Chapter i is open when i &lt;= ChaptersCompleted.</summary>
        public static int ChaptersCompleted => PlayerPrefs.GetInt(ChaptersKey, 0);

        public static bool IsUnlocked(int chapter) => chapter <= ChaptersCompleted;

        public static void CompleteChapter(int chapter)
        {
            if (chapter + 1 <= ChaptersCompleted) return;
            PlayerPrefs.SetInt(ChaptersKey, chapter + 1);
            PlayerPrefs.Save();
            PendingUnlock = chapter + 1;
        }

        /// <summary>Meta currency (dollars) earned by winning chapters; shown in the menu.</summary>
        public static int Dollars => PlayerPrefs.GetInt(DollarsKey, 0);
        public static int ChefLevel => PlayerPrefs.GetInt(LevelKey, 1);

        public static void AddDollars(int amount)
        {
            if (amount <= 0) return;
            PlayerPrefs.SetInt(DollarsKey, Dollars + amount);
            PlayerPrefs.Save();
        }

        public static void LevelUp()
        {
            PlayerPrefs.SetInt(LevelKey, ChefLevel + 1);
            PlayerPrefs.Save();
        }
    }
}
