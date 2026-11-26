using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Frying Pan", fileName = "FryingPan")]
    public class PanBoomerangDefinition : SkillDefinition<PanBoomerangSkill>
    {
        public float[] cooldown = { 3f, 2.7f, 2.4f, 2.2f, 2f };
        public float[] damage = { 14f, 18f, 24f, 30f, 38f };
        public float[] count = { 1f, 1f, 2f, 2f, 3f };
        [Tooltip("Fan angle for several pans (from the centre to the outermost)")]
        [Range(0f, 90f)] public float spreadAngle = 28f;
        [Min(1f)] public float range = 7f;
        [Min(1f)] public float speed = 13f;
        public BoomerangProjectile prefab;
    }
}
