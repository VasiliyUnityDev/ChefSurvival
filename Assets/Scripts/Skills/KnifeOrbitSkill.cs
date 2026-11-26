using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Knife whirl: every few seconds spinning knives appear around the chef and vanish after a while.</summary>
    public class KnifeOrbitSkill : Skill<KnifeOrbitDefinition>
    {
        private float timer = 0.3f;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = Value(Config.cooldown) + Config.duration;

            var ring = Instantiate(Config.prefab, transform.position, Quaternion.identity, Host.Context.ProjectilesRoot);
            ring.Launch(transform, Mathf.Max(1, Mathf.RoundToInt(Value(Config.count))), Value(Config.damage),
                Config.radius, Config.duration, Config.speed, Host.EnemyMask);
        }
    }
}
