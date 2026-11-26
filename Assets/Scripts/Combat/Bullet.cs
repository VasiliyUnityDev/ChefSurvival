using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Bullet: flies straight, hits one target and disappears.</summary>
    public class Bullet : Projectile
    {
        private static readonly Collider[] OverlapBuffer = new Collider[1];

        [SerializeField, Min(0.01f)] private float hitRadius = 0.2f;

        private float travelled;

        protected override void OnLaunched() => travelled = 0f;

        private void Update()
        {
            Vector3 position = transform.position;
            if (Physics.OverlapSphereNonAlloc(position, hitRadius, OverlapBuffer, Shot.Mask, QueryTriggerInteraction.Collide) > 0)
            {
                Hit(OverlapBuffer[0]);
                return;
            }

            float step = Shot.Speed * Time.deltaTime;
            if (Physics.SphereCast(position, hitRadius, Shot.Direction, out RaycastHit hit, step, Shot.Mask, QueryTriggerInteraction.Collide))
            {
                transform.position = position + Shot.Direction * hit.distance;
                Hit(hit.collider);
                return;
            }

            transform.position = position + Shot.Direction * step;
            travelled += step;
            if (travelled >= Shot.MaxDistance) Despawn();
        }

        private void Hit(Collider other)
        {
            DealDamage(other, Shot.Damage);
            Despawn();
        }
    }
}
