using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Target for enemies (chef, pantry, buildings). The radius makes the enemy stop at the edge, not in the centre.</summary>
    public class Targetable : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float radius = 0.5f;

        private Health health;

        public float Radius => radius;
        public Vector3 Position => transform.position;
        public bool IsAlive => health == null || health.IsAlive;

        private void Awake() => health = GetComponent<Health>();

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
