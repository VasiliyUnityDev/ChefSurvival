using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Cheese bait: the chef throws cheese with dynamite towards the rats, they gather around it and it explodes.</summary>
    public class CheeseBaitSkill : Skill<CheeseBaitDefinition>
    {
        private float timer = 1f;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;

            Health target = AreaQuery.Nearest(transform.position, Config.searchRange, Host.EnemyMask);
            if (target == null)
            {
                timer = 0.5f;
                return;
            }
            timer = Value(Config.cooldown);
            Throw(target.transform.position);
        }

        private void Throw(Vector3 targetPosition)
        {
            Vector3 aim = targetPosition - transform.position;
            aim.y = 0f;
            float distance = Mathf.Clamp(aim.magnitude * Config.throwFraction, Config.throwDistance.x, Config.throwDistance.y);
            int count = Mathf.Max(1, Mathf.RoundToInt(Value(Config.count)));

            for (int i = 0; i < count; i++)
            {
                float angle = count == 1 ? 0f : Mathf.Lerp(-Config.spreadAngle, Config.spreadAngle, i / (float)(count - 1)) * 0.5f;
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * aim.normalized;
                Vector3 landing = transform.position + dir * distance;
                landing.y = 0f;

                var bait = Instantiate(Config.prefab, transform.position + Vector3.up * 1f, Quaternion.identity, Host.Context.ProjectilesRoot);
                bait.Setup(Value(Config.damage), Value(Config.radius), Config.fuse, Config.lureRadius, Host.EnemyMask, Host.Context.EffectsRoot);
                bait.Launch(landing, Config.jumpPower, Config.flightTime);
            }
        }
    }
}
