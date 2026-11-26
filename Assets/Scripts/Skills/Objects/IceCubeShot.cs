using SurvivalGame.Combat;
using SurvivalGame.Enemies;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Ice cube: flies straight like a bullet, hits the first enemy on its way and may freeze it. Taken from the pool.</summary>
    public class IceCubeShot : MonoBehaviour
    {
        private static readonly Collider[] Buffer = new Collider[8];

        [SerializeField, Min(0.1f)] private float hitRadius = 0.45f;
        [SerializeField] private Transform spinModel;
        [SerializeField] private Vector3 spinSpeed = new Vector3(420f, 260f, 0f);
        [Tooltip("Ice block on a frozen enemy")]
        [SerializeField] private Transform freezeFx;
        [Tooltip("Ice shards on hit")]
        [SerializeField] private ParticleSystem hitFx;

        private Vector3 direction;
        private float speed;
        private float range;
        private float damage;
        private float freezeChance;
        private float freezeTime;
        private LayerMask mask;
        private float travelled;
        private TrailRenderer trail;

        public void Launch(Vector3 dir, float flySpeed, float distance, float hitDamage, float chance, float freezeDuration, LayerMask enemyMask)
        {
            direction = dir.normalized;
            speed = flySpeed;
            range = distance;
            damage = hitDamage;
            freezeChance = chance;
            freezeTime = freezeDuration;
            mask = enemyMask;
            travelled = 0f;
            // Pooled instance: clear the trail from the previous flight.
            if (trail == null) trail = GetComponent<TrailRenderer>();
            if (trail != null) trail.Clear();
            if (spinModel != null) spinModel.localRotation = Random.rotation;
        }

        private void Update()
        {
            float step = speed * Time.deltaTime;
            transform.position += direction * step;
            travelled += step;
            if (spinModel != null) spinModel.Rotate(spinSpeed * Time.deltaTime, Space.Self);
            if (TryHit() || travelled >= range) PrefabPool.Despawn(this);
        }

        private bool TryHit()
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, hitRadius, Buffer, mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var health = Buffer[i].GetComponentInParent<Health>();
                if (health == null || !health.IsAlive) continue;
                health.TakeDamage(damage, DamageSource.Skill);
                if (health.IsAlive && Random.value < freezeChance && health.TryGetComponent(out EnemyBase enemy))
                    enemy.Freeze(freezeTime, freezeFx);
                if (hitFx != null)
                {
                    var fx = PrefabPool.Spawn(hitFx, transform.position, Quaternion.identity, transform.parent);
                    fx.Play(true);
                }
                return true;
            }
            return false;
        }
    }
}
