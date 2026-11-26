using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Tower: shooting parameters for each level.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Tower Config", fileName = "TowerConfig")]
    public class TowerConfig : BuildingConfig
    {
        [Tooltip("Shooting per level, index 0 = level 1")]
        public ShooterConfig[] levels;

        public ShooterConfig ForLevel(int level) =>
            levels == null || levels.Length == 0 ? null : levels[Mathf.Clamp(level - 1, 0, levels.Length - 1)];
    }
}
