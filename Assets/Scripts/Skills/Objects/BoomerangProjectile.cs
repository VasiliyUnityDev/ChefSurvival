using System.Collections.Generic;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Boomerang: flies forward for its range, then returns to the owner. Hits every enemy once per pass.</summary>
    public class BoomerangProjectile : Projectile
    {
        private static readonly Collider[] Buffer = new Collider[16];

        [SerializeField, Min(0.1f)] private float hitRadius = 0.6f;
        [SerializeField] private float spinSpeed = 900f;
        [Tooltip("What to spin (the model); the root flies without rotation so the trail is smooth")]
        [SerializeField] private Transform spinModel;

        private readonly HashSet<Health> hitThisPass = new HashSet<Health>();
        private Transform owner;
        private bool returning;
        private float travelled;

        public void SetOwner(Transform target) => owner = target;

        private void Update()
        {
            float step = Shot.Speed * Time.deltaTime;
            Vector3 dir;
            if (!returning)
            {
                dir = Shot.Direction;
                travelled += step;
                if (travelled >= Shot.MaxDistance)
                {
                    returning = true;
                    hitThisPass.Clear();
                }
            }
            else
            {
                if (owner == null) { Destroy(gameObject); return; }
                Vector3 toOwner = owner.position + Vector3.up * 0.9f - transform.position;
                if (toOwner.magnitude <= step + 0.3f) { Destroy(gameObject); return; }
                dir = toOwner.normalized;
            }

            transform.position += dir * step;
            (spinModel != null ? spinModel : transform).Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            HitAround();
        }

        private void HitAround()
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, hitRadius, Buffer, Shot.Mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var health = Buffer[i].GetComponentInParent<Health>();
                if (health != null && health.IsAlive && hitThisPass.Add(health)) health.TakeDamage(Shot.Damage, Shot.Source, Shot.Kind);
            }
        }
    }
}
