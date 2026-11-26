using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Knife Orbit", fileName = "KnifeOrbit")]
    public class KnifeOrbitDefinition : SkillDefinition<KnifeOrbitSkill>
    {
        [Tooltip("Pause after the knives vanish before the next whirl, seconds")]
        public float[] cooldown = { 5f, 5f, 5f, 5f, 5f };
        public float[] count = { 2f, 3f, 4f, 5f, 6f };
        public float[] damage = { 80f, 80f, 80f, 80f, 80f };
        [Tooltip("How many seconds the knives spin around the chef")]
        [Min(0.5f)] public float duration = 4f;
        [Tooltip("Knife ring radius")]
        [Min(0.5f)] public float radius = 1.9f;
        [Tooltip("Rotation speed, degrees per second")]
        public float speed = 300f;
        public KnifeRing prefab;
    }
}
