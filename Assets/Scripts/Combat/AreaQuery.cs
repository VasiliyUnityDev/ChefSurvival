using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Finds living targets in a radius. Shared by skills and area-damage projectiles.</summary>
    public static class AreaQuery
    {
        private static readonly Collider[] Buffer = new Collider[128];

        public static void Living(Vector3 center, float radius, LayerMask mask, List<Health> results)
        {
            results.Clear();
            int count = Physics.OverlapSphereNonAlloc(center, radius, Buffer, mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var health = Buffer[i].GetComponentInParent<Health>();
                if (health != null && health.IsAlive && !results.Contains(health)) results.Add(health);
            }
        }

        public static Health Nearest(Vector3 center, float radius, LayerMask mask)
        {
            int count = Physics.OverlapSphereNonAlloc(center, radius, Buffer, mask, QueryTriggerInteraction.Collide);
            Health best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                var health = Buffer[i].GetComponentInParent<Health>();
                if (health == null || !health.IsAlive) continue;
                Vector3 delta = health.transform.position - center;
                delta.y = 0f;
                if (delta.sqrMagnitude >= bestSqr) continue;
                bestSqr = delta.sqrMagnitude;
                best = health;
            }
            return best;
        }
    }
}
