using UnityEditor;
using UnityEngine;

namespace SurvivalGame.EditorTools
{
    /// <summary>Editor menu: wipe saved progress to test the first launch again.</summary>
    public static class ProgressTools
    {
        [MenuItem("SurvivalGame/Reset Progress (first launch)")]
        private static void ResetProgress()
        {
            foreach (var key in new[] { "meta.coins", "meta.dollars", "meta.level", "meta.chapters", "meta.introSeen", "meta.selectedChapter" })
                PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
            Debug.Log("Progress reset: next launch starts with the intro.");
        }
    }
}
