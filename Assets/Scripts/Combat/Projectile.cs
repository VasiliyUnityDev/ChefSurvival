using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Base projectile: holds the shot parameters. How it flies and what it does on hit is up to subclasses. Taken from the pool.</summary>
    public abstract class Projectile : MonoBehaviour
    {
        protected ProjectileShot Shot { get; private set; }

        private TrailRenderer[] trails;

        public void Launch(ProjectileShot shot)
        {
            Shot = shot;
            // Pooled instance: clear the old trail so it does not stretch from the previous position.
            trails ??= GetComponentsInChildren<TrailRenderer>(true);
            foreach (var trail in trails) trail.Clear();
            OnLaunched();
        }

        /// <summary>Remove the projectile: return it to the pool (or destroy it if it is not pooled).</summary>
        protected void Despawn() => PrefabPool.Despawn(this);

        protected virtual void OnLaunched() { }

        protected void DealDamage(Collider other, float amount)
        {
            var target = other.GetComponentInParent<IDamageable>();
            if (target != null && target.IsAlive) target.TakeDamage(amount, Shot.Source, Shot.Kind);
        }
    }
}
