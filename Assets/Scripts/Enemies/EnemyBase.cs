using System;
using SurvivalGame.Buildings;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Data;
using SurvivalGame.Feedback;
using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Common enemy logic: target choice (chef nearby - run to him, otherwise to the pantry), movement, slow, death.
    /// The specific behaviour at the target is in subclasses.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(EnemyMovement))]
    public abstract class EnemyBase : MonoBehaviour
    {
        [SerializeField] protected EnemyConfig config;

        private float slowAmount;
        private float slowUntil;
        private float frozenUntil;
        private Transform freezeFx;

        // A slot at the target: wide targets (buildings) get surrounded in a ring instead of a crowd in one point.
        private Targetable slotTarget;
        private Vector3 slotDirection;
        private float stuckTimer;

        public EnemyConfig Config => config;
        protected Health Health { get; private set; }
        protected EnemyMovement Movement { get; private set; }
        protected GameContext Context { get; private set; }
        protected Targetable Target { get; private set; }
        protected EnemyAnimator View { get; private set; }
        public bool IsFrozen => Time.time < frozenUntil;
        protected float CurrentSpeed => config.moveSpeed * (Time.time < slowUntil ? 1f - slowAmount : 1f);

        public event Action<EnemyBase> Died;

        protected virtual void Awake()
        {
            Health = GetComponent<Health>();
            Movement = GetComponent<EnemyMovement>();
            View = GetComponent<EnemyAnimator>();
        }

        public virtual void Init(GameContext context)
        {
            Context = context;
            Health.Init(config.maxHealth);
            Movement.Init(config.moveSpeed, config.turnSpeed);
            Health.Died += OnHealthDied;
            if (View != null) View.Init(config.moveSpeed);
        }

        /// <summary>Frame logic. Called by EnemyManager - enemies have no Update of their own.</summary>
        public void ManagedUpdate(float dt)
        {
            if (Context == null || !Health.IsAlive) return;
            if (TickFrozen()) return;
            Target = SelectTarget();
            if (Target != null) Tick(dt);
            if (View != null) View.Tick(Movement.CurrentSpeed);
        }

        protected abstract void Tick(float dt);

        /// <summary>Slow: the strongest active one, the duration is extended.</summary>
        public void ApplySlow(float amount, float duration)
        {
            amount = Mathf.Clamp01(amount);
            if (Time.time >= slowUntil || amount > slowAmount) slowAmount = amount;
            slowUntil = Mathf.Max(slowUntil, Time.time + duration);
        }

        /// <summary>Freeze: the enemy stands still and does not attack, the animation stops, an ice block surrounds it (pooled).</summary>
        public void Freeze(float duration, Transform fxPrefab)
        {
            duration *= 1f - config.freezeResistance;
            if (duration <= 0f || !Health.IsAlive) return;
            frozenUntil = Mathf.Max(frozenUntil, Time.time + duration);
            Movement.Halt();
            if (View != null) View.SetFrozen(true);
            if (freezeFx == null && fxPrefab != null)
            {
                freezeFx = Utils.PrefabPool.Spawn(fxPrefab, transform.position, transform.rotation, transform.parent);
                freezeFx.localScale = FreezeFxScale();
            }
        }

        /// <summary>While frozen - only keep the ice block in place. Returns true if the frame was skipped.</summary>
        private bool TickFrozen()
        {
            if (frozenUntil <= 0f) return false;
            if (Time.time < frozenUntil)
            {
                Movement.Halt();
                if (freezeFx != null) freezeFx.SetPositionAndRotation(transform.position, transform.rotation);
                return true;
            }
            Unfreeze();
            return false;
        }

        private void Unfreeze()
        {
            frozenUntil = 0f;
            if (View != null) View.SetFrozen(false);
            if (freezeFx != null) Utils.PrefabPool.Despawn(freezeFx);
            freezeFx = null;
        }

        /// <summary>The ice block is modelled for a regular rat (scale 1): grows with the enemy size.</summary>
        private Vector3 FreezeFxScale() => Vector3.one * transform.lossyScale.x * config.freezeFxSize;

        /// <summary>Knockback along the ground (e.g. from an explosion).</summary>
        public void Push(Vector3 offset) => Movement.Push(offset);

        protected virtual Targetable SelectTarget()
        {
            // Hunters (brown rats) chase only the chef and ignore the bait.
            Targetable player = Context.Player;
            if (config.huntsPlayer && player != null && player.IsAlive) return player;
            Targetable lure = Lure.Nearest(transform.position);
            if (lure != null) return lure;
            bool playerNear = player != null && player.IsAlive && FlatSqrDistance(player.Position) <= config.aggroRadius * config.aggroRadius;
            if (playerNear) return player;
            BuildingTarget building = BuildingTarget.Nearest(transform.position);
            if (building != null) return building.Target;
            return player != null && player.IsAlive ? player : Context.Base;
        }

        /// <summary>Moves to the target over the navmesh. Returns true when it reached the target's edge.</summary>
        protected bool MoveTowards(Targetable target, float dt)
        {
            Movement.SetSpeed(CurrentSpeed);
            float ring = config.stopDistance + target.Radius;
            bool reached;

            if (target.Radius >= config.wideTargetRadius)
            {
                // Own slot on the ring around the building: first on our side, if stuck - look for another.
                Vector3 toMe = transform.position - target.Position;
                toMe.y = 0f;
                float distance = toMe.magnitude;
                if (slotTarget != target) PickSlot(target, toMe, config.slotSpread);

                Vector3 slot = target.Position + slotDirection * ring;
                reached = distance <= ring + 0.15f || Movement.MoveTo(slot, 0.3f, dt);
                if (reached) Movement.Halt();

                if (!reached && distance < ring + 2.5f && Movement.CurrentSpeed < 0.25f)
                {
                    stuckTimer += dt;
                    if (stuckTimer > 0.7f) PickSlot(target, toMe, 160f);
                }
                else stuckTimer = 0f;
            }
            else
            {
                reached = Movement.MoveTo(target.Position, ring, dt);
            }

            if (reached)
            {
                Vector3 toTarget = target.Position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.0001f) Face(toTarget, dt);
            }
            return reached;
        }

        private void PickSlot(Targetable target, Vector3 toMe, float spread)
        {
            slotTarget = target;
            stuckTimer = 0f;
            Vector3 side = toMe.sqrMagnitude > 0.0001f ? toMe.normalized : UnityEngine.Random.insideUnitSphere;
            side.y = 0f;
            slotDirection = (Quaternion.Euler(0f, UnityEngine.Random.Range(-spread, spread), 0f) * side.normalized).normalized;
        }

        protected void Face(Vector3 direction, float dt)
        {
            Quaternion goal = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, config.turnSpeed * dt);
        }

        private float FlatSqrDistance(Vector3 point)
        {
            Vector3 delta = point - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude;
        }

        private void OnHealthDied(Health _)
        {
            Health.Died -= OnHealthDied;
            Unfreeze();
            Context?.NotifyEnemyKilled(this);
            Died?.Invoke(this);
            Movement.Disable();
            if (View != null) View.PlayDeath();

            if (TryGetComponent(out DeathFeedback death)) death.Play(AwayFromKiller(), () => Destroy(gameObject));
            else Destroy(gameObject);
        }

        /// <summary>Where to fly off: away from the chef if he is near, otherwise away from the pantry (the turrets are there).</summary>
        private Vector3 AwayFromKiller()
        {
            Targetable player = Context != null ? Context.Player : null;
            Vector3 from = player != null && FlatSqrDistance(player.Position) < 15f * 15f
                ? player.Position
                : Context != null && Context.Base != null ? Context.Base.Position : transform.position - transform.forward;
            return transform.position - from;
        }
    }
}
