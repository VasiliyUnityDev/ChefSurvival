using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Spice volley: every N-th chef shot adds a fan of peppers towards the target.</summary>
    public class SpiceVolleySkill : Skill<SpiceVolleyDefinition>
    {
        private int shots;

        protected override void OnLearned() => Host.Shooter.Fired += OnFired;

        private void OnDestroy()
        {
            if (Host != null && Host.Shooter != null) Host.Shooter.Fired -= OnFired;
        }

        private void OnFired(Health target, Vector3 direction)
        {
            if (++shots < Mathf.RoundToInt(Value(Config.shotsPerVolley))) return;
            shots = 0;

            int count = Mathf.Max(1, Mathf.RoundToInt(Value(Config.pellets)));
            Vector3 origin = Host.Shooter.Muzzle.position;
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : i / (count - 1f);
                Vector3 dir = Quaternion.Euler(0f, Mathf.Lerp(-Config.spreadAngle, Config.spreadAngle, t) * 0.5f, 0f) * direction;
                var pellet = Utils.PrefabPool.Spawn(Config.prefab, origin, Quaternion.LookRotation(dir), Host.Context.ProjectilesRoot);
                pellet.Launch(new ProjectileShot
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
