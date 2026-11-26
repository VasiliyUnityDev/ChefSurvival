using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Steam burst: the chef periodically releases a cloud of steam - damage and knockback around.</summary>
    public class SteamBurstSkill : Skill<SteamBurstDefinition>
    {
        private readonly List<Health> hits = new List<Health>();
        private float timer;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = Value(Config.cooldown);
            Pulse();
        }

        private void Pulse()
        {
            float radius = Value(Config.radius);
            Vector3 center = transform.position;
            AreaQuery.Living(center, radius, Host.EnemyMask, hits);

            foreach (var health in hits)
            {
                health.TakeDamage(Value(Config.damage), DamageSource.Skill);
                if (!health.IsAlive || !health.TryGetComponent(out EnemyBase enemy)) continue;
                Vector3 away = enemy.transform.position - center;
                away.y = 0f;
                enemy.Push(away.normalized * Config.knockback);
            }

            if (Config.ringEffect != null)
                Instantiate(Config.ringEffect, center + Vector3.up * 0.05f, Quaternion.identity, Host.Context.EffectsRoot).Play(radius * 2f);
        }
    }
}
