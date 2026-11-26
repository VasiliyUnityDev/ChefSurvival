using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Steam Burst", fileName = "SteamBurst")]
    public class SteamBurstDefinition : SkillDefinition<SteamBurstSkill>
    {
        public float[] cooldown = { 4f, 3.6f, 3.2f, 2.8f, 2.4f };
        public float[] radius = { 3f, 3.4f, 3.8f, 4.3f, 4.8f };
        public float[] damage = { 12f, 16f, 22f, 28f, 36f };
        [Min(0f)] public float knockback = 2.2f;
        public ScaleFadeEffect ringEffect;
    }
}
