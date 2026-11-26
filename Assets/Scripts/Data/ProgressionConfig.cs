using System.Collections.Generic;
using SurvivalGame.Skills;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Experience, levels and the skill pool of the run.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Progression Config", fileName = "ProgressionConfig")]
    public class ProgressionConfig : ScriptableObject
    {
        [Tooltip("Experience to the next level: index 0 - from level 1 to 2")]
        public int[] xpToNextLevel = { 4, 6, 9, 12, 15, 18, 22, 26, 30 };
        [Tooltip("Added to the threshold for every level beyond the table")]
        [Min(0)] public int xpGrowthAfterTable = 5;
        [Tooltip("Maximum level per run (0 - no limit)")]
        [Min(0)] public int maxLevel = 6;

        [Header("Skills")]
        [Min(1)] public int maxSkills = 4;
        [Min(1)] public int choicesPerLevel = 3;
        public List<SkillDefinition> skillPool = new List<SkillDefinition>();

        public int XpFor(int level)
        {
            int index = level - 1;
            if (index < xpToNextLevel.Length) return xpToNextLevel[index];
            int last = xpToNextLevel.Length > 0 ? xpToNextLevel[xpToNextLevel.Length - 1] : 10;
            return last + (index - xpToNextLevel.Length + 1) * xpGrowthAfterTable;
        }
    }
}
