using System;
using SurvivalGame.Data;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Automatic shooting at the nearest target in range. Shared by the chef and towers.
    /// The target is re-evaluated periodically: the nearest enemy always has priority.
    /// </summary>
    [RequireComponent(typeof(TargetFinder))]
    public class AutoShooter : MonoBehaviour
    {
        [SerializeField] private ShooterConfig config;
        [SerializeField] private Transform muzzle;
        [SerializeField] private DamageSource source = DamageSource.Player;
        [SerializeField, Min(0.02f)] private float retargetInterval = 0.1f;

        private TargetFinder finder;
        private Transform projectileParent;
        private float cooldown;
        private float retargetTimer;

        public ShooterConfig Config => config;
        public Health CurrentTarget { get; private set; }
        public bool HasTarget => CurrentTarget != null && CurrentTarget.IsAlive;
        public float Range => config ? config.range : 0f;
        public Transform Muzzle => muzzle;
        public Transform ProjectileParent => projectileParent;
        public LayerMask TargetMask => finder.TargetMask;

        /// <summary>Multipliers from skills and buffs.</summary>
        public float DamageMultiplier { get; set; } = 1f;
        public float FireRateMultiplier { get; set; } = 1f;

        /// <summary>Shot: target and direction.</summary>
        public event Action<Health, Vector3> Fired;

        private void Awake()
        {
            finder = GetComponent<TargetFinder>();
            if (muzzle == null) muzzle = transform;
        }

        [Tooltip("How many projectiles to create in the pool in advance")]
        [SerializeField, Min(0)] private int prewarm = 8;

        public void SetConfig(ShooterConfig newConfig)
        {
            config = newConfig;
            Prewarm();
        }

        private void Start() => Prewarm();

        private void Prewarm()
        {
            if (config != null && config.projectilePrefab != null && prewarm > 0)
                PrefabPool.Prewarm(config.projectilePrefab, prewarm * Mathf.Max(1, config.pellets), projectileParent);
        }
        public void SetMuzzle(Transform newMuzzle) => muzzle = newMuzzle != null ? newMuzzle : transform;
        public void SetProjectileParent(Transform parent) => projectileParent = parent;

        private void Update()
        {
            if (config == null) return;
            float dt = Time.deltaTime;
            cooldown -= dt;
            retargetTimer -= dt;

            if (retargetTimer <= 0f || !IsInRange(CurrentTarget))
            {
                retargetTimer = retargetInterval;
                CurrentTarget = finder.FindNearest(transform.position, config.range);
            }

            if (!HasTarget || cooldown > 0f) return;
            Fire(CurrentTarget);
            cooldown = config.fireInterval / Mathf.Max(0.05f, FireRateMultiplier);
        }

        private bool IsInRange(Health target)
        {
            if (target == null || !target.IsAlive) return false;
            Vector3 delta = target.transform.position - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= config.range * config.range;
        }

        private void Fire(Health target)
        {
            if (Launch(muzzle, target, DamageMultiplier, out Vector3 dir)) Fired?.Invoke(target, dir);
        }

        /// <summary>A shot from another point with the same weapon (second pistol). Does not raise Fired.</summary>
        public bool FireFrom(Transform origin, Health target, float damageMultiplier) =>
            target != null && target.IsAlive && Launch(origin, target, damageMultiplier, out _);

        private bool Launch(Transform from, Health target, float damageMultiplier, out Vector3 dir)
        {
            Vector3 origin = from.position;
            Vector3 aim = target.transform.position;
            aim.y = origin.y;
            dir = aim - origin;
            if (dir.sqrMagnitude < 0.0001f || config.projectilePrefab == null) return false;
            dir.Normalize();

            Vector3 targetPoint = PredictPoint(target, origin);
            int pellets = Mathf.Max(1, config.pellets);
            for (int i = 0; i < pellets; i++)
            {
                // Buckshot: a fan around the aim direction plus a small random spread.
                float angle = pellets == 1 ? 0f : Mathf.Lerp(-config.spreadAngle, config.spreadAngle, i / (float)(pellets - 1)) * 0.5f;
                angle += UnityEngine.Random.Range(-config.spreadJitter, config.spreadJitter);
                Vector3 pelletDir = Quaternion.Euler(0f, angle, 0f) * dir;

                float damage = config.RollDamage(damageMultiplier, out bool critical);
                var projectile = PrefabPool.Spawn(config.projectilePrefab, origin, Quaternion.LookRotation(pelletDir), projectileParent);
                projectile.Launch(new ProjectileShot
                {
                    Direction = pelletDir,
                    TargetPoint = targetPoint,
                    Speed = config.projectileSpeed,
                    Damage = damage,
                    Mask = finder.TargetMask,
                    MaxDistance = config.range * 1.5f,
                    Source = source,
                    Kind = critical ? DamageKind.Critical : DamageKind.Normal
                });
            }
            return true;
        }

        /// <summary>Lead for arcing projectiles: where the target will be by the time the projectile lands.</summary>
        private Vector3 PredictPoint(Health target, Vector3 origin)
        {
            Vector3 point = target.transform.position;
            if (!target.TryGetComponent(out UnityEngine.AI.NavMeshAgent agent) || !agent.enabled) return point;
            Vector3 flat = point - origin;
            flat.y = 0f;
            float time = flat.magnitude / Mathf.Max(0.1f, config.projectileSpeed);
            return point + agent.velocity * time;
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, config.range);
        }
    }
}
