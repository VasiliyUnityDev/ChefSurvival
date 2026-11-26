using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Bait: while the component is enabled, enemies within the radius run to it, dropping other targets.
    /// The list is shared and static - enemies ask for the nearest bait without searching the scene.
    /// </summary>
    [RequireComponent(typeof(Targetable))]
    public class Lure : MonoBehaviour
    {
        private static readonly List<Lure> All = new List<Lure>();

        [SerializeField, Min(0.5f)] private float radius = 6f;

        public Targetable Target { get; private set; }

        public float Radius
        {
            get => radius;
            set => radius = Mathf.Max(0.5f, value);
        }

        private void Awake() => Target = GetComponent<Targetable>();
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        /// <summary>The nearest bait whose radius contains the point. Null - no bait nearby.</summary>
        public static Targetable Nearest(Vector3 position)
        {
            Targetable best = null;
            float bestSqr = float.MaxValue;
            foreach (var lure in All)
            {
                Vector3 delta = lure.transform.position - position;
                delta.y = 0f;
                float sqr = delta.sqrMagnitude;
                if (sqr > lure.radius * lure.radius || sqr >= bestSqr) continue;
                bestSqr = sqr;
                best = lure.Target;
            }
            return best;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
