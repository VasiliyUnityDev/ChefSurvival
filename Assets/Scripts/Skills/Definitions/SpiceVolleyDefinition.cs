using SurvivalGame.Combat;
using UnityEngine;
using UnityEngine.Serialization;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Spice Volley", fileName = "SpiceVolley")]
    public class SpiceVolleyDefinition : SkillDefinition<SpiceVolleySkill>
    {
        [Tooltip("Every N-th chef shot launches a volley")]
        public float[] shotsPerVolley = { 5f, 4f, 4f, 3f, 3f };
        [FormerlySerializedAs("feathers")] public float[] pellets = { 3f, 4f, 5f, 6f, 8f };
        public float[] damage = { 7f, 8f, 10f, 12f, 14f };
        [Range(5f, 180f)] public float spreadAngle = 60f;
        [Min(1f)] public float speed = 20f;
        [Min(1f)] public float range = 8f;
        public Projectile prefab;
    }
}
