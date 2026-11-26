using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Melee enemy: walks right up to the target and bites at the interval from the config.
    /// Damage lands with a delay to match the animation - if the target has moved away, the bite misses.
    /// </summary>
    public class MeleeEnemy : EnemyBase
    {
        private float attackTimer;
        private float hitTimer = -1f;
        private Targetable hitTarget;

        protected override void Tick(float dt)
        {
            UpdatePendingHit(dt);

            if (!MoveTowards(Target, dt))
            {
                attackTimer = Mathf.Min(attackTimer, config.attackInterval * 0.25f);
                attackTimer -= dt;
                return;
            }

            attackTimer -= dt;
            if (attackTimer > 0f) return;
            attackTimer = config.attackInterval;
            Attack();
        }

        protected virtual void Attack()
        {
            if (View != null) View.PlayAttack();
            hitTarget = Target;
            hitTimer = config.hitDelay;
        }

        private void UpdatePendingHit(float dt)
        {
            if (hitTimer < 0f) return;
            hitTimer -= dt;
            if (hitTimer > 0f) return;
            hitTimer = -1f;

            if (hitTarget == null || !hitTarget.IsAlive || !InReach(hitTarget)) return;
            if (hitTarget.TryGetComponent(out IDamageable damageable)) damageable.TakeDamage(config.attackDamage, DamageSource.Enemy);
        }

        private bool InReach(Targetable target)
        {
            Vector3 delta = target.Position - transform.position;
            delta.y = 0f;
            float reach = config.stopDistance + target.Radius + config.attackReach;
            return delta.sqrMagnitude <= reach * reach;
        }
    }
}
