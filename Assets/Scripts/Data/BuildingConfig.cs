using SurvivalGame.Buildings;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Common building parameters: name, description, icon, prefab, level prices.</summary>
    public abstract class BuildingConfig : ScriptableObject
    {
        public string displayName = "Building";
        [TextArea] public string description;
        [Tooltip("What each level gives. Index 0 = level 1")]
        [TextArea] public string[] levelDescriptions;
        public Sprite icon;
        public Color color = Color.white;
        public Building prefab;
        [Tooltip("Destroyed version: replaces the building until it is restored in the morning. Can be left empty")]
        public GameObject ruinPrefab;
        [Tooltip("Price of each level. Array length = maximum level")]
        public int[] levelCosts = { 30, 60, 100 };
        [Tooltip("Building health per level (rats gnaw it). Index 0 = level 1")]
        public float[] maxHealth = { 300f };

        public int MaxLevel => levelCosts.Length;
        public float HealthFor(int level) =>
            maxHealth == null || maxHealth.Length == 0 ? 300f : maxHealth[Mathf.Clamp(level - 1, 0, maxHealth.Length - 1)];

        public int CostFor(int level) => levelCosts[Mathf.Clamp(level - 1, 0, levelCosts.Length - 1)];

        public string DescriptionFor(int level)
        {
            if (levelDescriptions == null || levelDescriptions.Length == 0) return description;
            return levelDescriptions[Mathf.Clamp(level - 1, 0, levelDescriptions.Length - 1)];
        }
    }
}
