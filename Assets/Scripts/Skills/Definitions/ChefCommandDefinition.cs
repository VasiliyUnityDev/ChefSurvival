using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Chef Command", fileName = "ChefCommand")]
    public class ChefCommandDefinition : SkillDefinition<ChefCommandSkill>
    {
        [Tooltip("Fire rate bonus for turrets within the chef's firing range: 0.3 = +30%")]
        public float[] fireRateBonus = { 0.3f, 0.4f, 0.5f, 0.65f, 0.8f };
    }
}
