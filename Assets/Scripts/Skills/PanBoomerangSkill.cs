using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Frying pan boomerang: flies to the nearest enemy, pierces everyone on its way and returns to the chef. Several pans fly in a fan.</summary>
    public class PanBoomerangSkill : Skill<PanBoomerangDefinition>
    {
        private float timer = 0.5f;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;

            Health target = AreaQuery.Nearest(transform.position, Config.range * 1.2f, Host.EnemyMask);
            if (target == null) return;
            timer = Value(Config.cooldown);
            Throw(target.transform.position);
        }

        private void Throw(Vector3 targetPosition)
        {
            Vector3 aim = targetPosition - transform.position;
            aim.y = 0f;
            int count = Mathf.Max(1, Mathf.RoundToInt(Value(Config.count)));

            for (int i = 0; i < count; i++)
            {
                // Fan around the aim direction: 1 - straight, 2 - plus/minus half the angle, 3 - centre and edges.
                float angle = count == 1 ? 0f : Mathf.Lerp(-Config.spreadAngle, Config.spreadAngle, i / (float)(count - 1));
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * aim.normalized;
                var boomerang = Instantiate(Config.prefab, transform.position + Vector3.up * 0.9f, Quaternion.LookRotation(dir), Host.Context.ProjectilesRoot);
                boomerang.SetOwner(transform);
                boomerang.Launch(new ProjectileShot
                {
                    Direction = dir,
                    Speed = Config.speed,
                    Damage = Value(Config.damage),
                    Mask = Host.EnemyMask,
                    MaxDistance = Config.range,
                    Source = DamageSource.Skill
                });
            }
        }
    }
}
