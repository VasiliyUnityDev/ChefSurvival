using SurvivalGame.Buildings;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>
    /// Chef command: turrets within the chef's firing range shoot faster.
    /// Ties the hero to the base - it pays off for the chef to stay near the defence.
    /// </summary>
    public class ChefCommandSkill : Skill<ChefCommandDefinition>
    {
        private const float RefreshInterval = 0.2f;

        private float timer;

        protected override void OnActiveChanged(bool active)
        {
            if (!active) ResetTowers();
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = RefreshInterval;

            float radius = Host.Shooter.Range;
            float radiusSqr = radius * radius;
            float boosted = 1f + Value(Config.fireRateBonus);
            foreach (var tower in Tower.All)
            {
                Vector3 delta = tower.transform.position - transform.position;
                delta.y = 0f;
                tower.Shooter.FireRateMultiplier = delta.sqrMagnitude <= radiusSqr ? boosted : 1f;
            }
        }

        private void OnDestroy() => ResetTowers();

        private static void ResetTowers()
        {
            foreach (var tower in Tower.All) tower.Shooter.FireRateMultiplier = 1f;
        }
    }
}
