using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Ice Cubes", fileName = "IceCubes")]
    public class IceCubesDefinition : SkillDefinition<IceCubesSkill>
    {
        public float[] cooldown = { 2.6f, 2.4f, 2.2f, 2f, 1.8f };
        [Tooltip("Cubes per volley (each at its own nearest enemy)")]
        public float[] count = { 2f, 3f, 3f, 4f, 5f };
        public float[] damage = { 30f, 35f, 45f, 50f, 60f };
        [Tooltip("Chance to freeze the enemy on hit")]
        public float[] freezeChance = { 0.3f, 0.35f, 0.4f, 0.45f, 0.5f };
        [Tooltip("How many seconds the enemy stays frozen")]
        public float[] freezeDuration = { 1.5f, 1.8f, 2f, 2.2f, 2.5f };
        [Min(1f)] public float range = 8f;
        [Min(1f)] public float speed = 16f;
        public IceCubeShot prefab;
    }
}
