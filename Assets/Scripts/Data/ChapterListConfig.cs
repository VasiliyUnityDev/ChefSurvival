using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Menu chapters in order. A chapter opens once the previous one is completed.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Chapter List", fileName = "ChapterList")]
    public class ChapterListConfig : ScriptableObject
    {
        [System.Serializable]
        public class Chapter
        {
            public string title = "First Raid";
            public Sprite diorama;
            [Tooltip("Location prefab played in this chapter (empty - the previous chapter's)")]
            public SurvivalGame.Level.Location location;
        }

        public List<Chapter> chapters = new List<Chapter>();
    }
}
