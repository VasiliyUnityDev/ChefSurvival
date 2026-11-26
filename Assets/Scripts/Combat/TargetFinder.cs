using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Finds the nearest living target in a radius by layer.</summary>
    public class TargetFinder : MonoBehaviour
    {
        private const int BufferSize = 64;

        [SerializeField] private LayerMask targetMask;

        private readonly Collider[] hits = new Collider[BufferSize];

        public LayerMask TargetMask => targetMask;

        public Health FindNearest(Vector3 origin, float range)
        {
            int count = Physics.OverlapSphereNonAlloc(origin, range, hits, targetMask, QueryTriggerInteraction.Collide);
            Health best = null;
            float bestSqr = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                var health = hits[i].GetComponentInParent<Health>();
                if (health == null || !health.IsAlive) continue;

                Vector3 delta = health.transform.position - origin;
                delta.y = 0f;
                float sqr = delta.sqrMagnitude;
                if (sqr > range * range || sqr >= bestSqr) continue;

                bestSqr = sqr;
                best = health;
            }
            return best;
        }
    }
}
