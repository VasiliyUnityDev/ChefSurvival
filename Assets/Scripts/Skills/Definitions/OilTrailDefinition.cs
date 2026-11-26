using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Oil Trail", fileName = "OilTrail")]
    public class OilTrailDefinition : SkillDefinition<OilTrailSkill>
    {
        [Tooltip("How many metres of running before the chef leaves a new puddle (per level: more often with upgrades)")]
        public float[] dropDistance = { 4.5f, 4f, 3.4f, 2.8f, 2.2f };
        public float[] lifetime = { 3f, 3.5f, 4f, 4.5f, 5f };
        public float[] radius = { 1.1f, 1.25f, 1.4f, 1.55f, 1.7f };
        public float[] damagePerSecond = { 6f, 9f, 12f, 16f, 20f };
        public float[] slow = { 0.3f, 0.35f, 0.4f, 0.45f, 0.5f };
        public OilPuddle prefab;
    }
}
