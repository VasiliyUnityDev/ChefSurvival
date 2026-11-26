using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Salt Mark", fileName = "SaltMark")]
    public class SaltMarkDefinition : SkillDefinition<SaltMarkSkill>
    {
        public float[] duration = { 3f, 3.5f, 4f, 4.5f, 5f };
        [Tooltip("Bonus damage from towers and skills to a marked enemy: 0.3 = +30%")]
        public float[] bonusDamage = { 0.3f, 0.4f, 0.55f, 0.7f, 0.9f };
        public GameObject markPrefab;
    }
}
