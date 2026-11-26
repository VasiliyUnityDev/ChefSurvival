using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Cheese Bait", fileName = "CheeseBait")]
    public class CheeseBaitDefinition : SkillDefinition<CheeseBaitSkill>
    {
        public float[] cooldown = { 6.5f, 6.5f, 6.5f, 6.5f, 6.5f };
        public float[] damage = { 240f, 240f, 360f, 360f, 520f };
        public float[] radius = { 2.6f, 3.3f, 3.3f, 3.3f, 3.3f };
        public float[] count = { 1f, 1f, 1f, 2f, 2f };
        [Tooltip("How many seconds after landing it explodes")]
        [Min(0.3f)] public float fuse = 3f;
        [Tooltip("Rats within this radius run to the cheese")]
        [Min(0.5f)] public float lureRadius = 7f;
        [Tooltip("Looks for rats within this radius from the chef")]
        [Min(1f)] public float searchRange = 9f;
        [Tooltip("Throw distance: a fraction of the way to the rat, but within min..max")]
        [Range(0.1f, 1f)] public float throwFraction = 0.55f;
        public Vector2 throwDistance = new Vector2(2.5f, 5f);
        [Tooltip("Angle between two baits")]
        [Range(0f, 90f)] public float spreadAngle = 40f;
        [Min(0.1f)] public float flightTime = 0.5f;
        [Min(0f)] public float jumpPower = 2f;
        public CheeseBait prefab;
    }
}
