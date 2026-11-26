using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>
    /// Flaming spatula: flies straight, spins, pierces all enemies on its way (each once)
    /// and sets them on fire. Taken from the pool.
    /// </summary>
    public class FlamingSpatula : MonoBehaviour
    {
        private static readonly Collider[] Buffer = new Collider[32];

        [SerializeField, Min(0.1f)] private float hitRadius = 0.75f;
        [SerializeField] private float spinSpeed = 1080f;
        [Tooltip("The model that spins (the root flies straight so the fire trail is straight)")]
        [SerializeField] private Transform spinModel;
        [Tooltip("Fire that trails behind")]
        [SerializeField] private ParticleSystem trail;
        [Tooltip("Flames on a burning enemy")]
        [SerializeField] private Transform burnFx;

        private readonly HashSet<Health> hit = new HashSet<Health>();
        private Vector3 direction;
        private float speed;
        private float range;
        private float damage;
        private float burnDps;
        private float burnTime;
        private LayerMask mask;
        private float travelled;

        public void Launch(Vector3 dir, float flySpeed, float distance, float hitDamage, float burnDamagePerSecond, float burnDuration, LayerMask enemyMask)
        {
            direction = dir.normalized;
            speed = flySpeed;
            range = distance;
            damage = hitDamage;
            burnDps = burnDamagePerSecond;
            burnTime = burnDuration;
            mask = enemyMask;
            travelled = 0f;
            hit.Clear();
            if (trail != null)
            {
                trail.Clear(true);
                trail.Play(true);
            }
        }

        private void Update()
        {
            float step = speed * Time.deltaTime;
            transform.position += direction * step;
            travelled += step;
            if (spinModel != null) spinModel.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            HitAround();
            if (travelled >= range) PrefabPool.Despawn(this);
        }

        private void HitAround()
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, hitRadius, Buffer, mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var health = Buffer[i].GetComponentInParent<Health>();
                if (health == null || !health.IsAlive || !hit.Add(health)) continue;
                health.TakeDamage(damage, DamageSource.Skill, DamageKind.Fire);
                Burning.Apply(health, burnDps, burnTime, burnFx);
            }
        }
    }
}
