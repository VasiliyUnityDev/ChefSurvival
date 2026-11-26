using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Second Pistol", fileName = "SecondPistol")]
    public class SecondPistolDefinition : SkillDefinition<SecondPistolSkill>
    {
        [Tooltip("Fire rate multiplier of both pistols")]
        public float[] fireRate = { 1f, 1.25f, 1.25f, 1.5f, 1.5f };
        [Tooltip("Damage multiplier of both pistols")]
        public float[] damage = { 1f, 1f, 1.3f, 1.3f, 1.6f };
        [Tooltip("Second pistol shot offset relative to the first, fraction of the interval")]
        [Range(0f, 1f)] public float offset = 0.5f;
    }
}
