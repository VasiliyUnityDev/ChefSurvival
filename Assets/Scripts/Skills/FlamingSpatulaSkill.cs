using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Flaming spatula: once per cooldown the chef launches a spatula (or a fan) where he is looking.</summary>
    public class FlamingSpatulaSkill : Skill<FlamingSpatulaDefinition>
    {
        private float timer = 0.6f;

        protected override void OnLearned()
        {
            if (Config.prefab != null) PrefabPool.Prewarm(Config.prefab, 3, Host.Context.ProjectilesRoot);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f || Config.prefab == null) return;
            timer = Value(Config.cooldown);
            Throw();
        }

        private void Throw()
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            int count = Mathf.Max(1, Mathf.RoundToInt(Value(Config.count)));

            for (int i = 0; i < count; i++)
            {
                float angle = count == 1 ? 0f : Mathf.Lerp(-Config.spreadAngle, Config.spreadAngle, i / (float)(count - 1));
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * forward.normalized;
                var spatula = PrefabPool.Spawn(Config.prefab, transform.position + Vector3.up * 0.9f + dir * 0.4f, Quaternion.LookRotation(dir), Host.Context.ProjectilesRoot);
                spatula.Launch(dir, Config.speed, Config.range, Value(Config.damage), Value(Config.burnDamagePerSecond), Value(Config.burnDuration), Host.EnemyMask);
            }
        }
    }
}
