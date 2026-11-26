using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Flaming Spatula", fileName = "FlamingSpatula")]
    public class FlamingSpatulaDefinition : SkillDefinition<FlamingSpatulaSkill>
    {
        public float[] cooldown = { 3.2f, 3f, 2.8f, 2.6f, 2.3f };
        [Tooltip("Hit damage")]
        public float[] damage = { 60f, 80f, 80f, 110f, 110f };
        [Tooltip("Burn damage per second")]
        public float[] burnDamagePerSecond = { 25f, 30f, 35f, 40f, 50f };
        [Tooltip("How long an enemy burns")]
        public float[] burnDuration = { 3f, 3f, 3.5f, 3.5f, 4f };
        [Tooltip("Spatulas per throw (in a fan)")]
        public float[] count = { 1f, 1f, 2f, 2f, 3f };
        [Tooltip("Fan angle from the centre to the outermost spatula")]
        [Range(0f, 60f)] public float spreadAngle = 18f;
        [Min(1f)] public float range = 10f;
        [Min(1f)] public float speed = 12f;
        public FlamingSpatula prefab;
    }
}
