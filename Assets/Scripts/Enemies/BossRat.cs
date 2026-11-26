using System.Collections.Generic;
using SurvivalGame.Buildings;
using SurvivalGame.Combat;
using SurvivalGame.Data;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Boss rat: slowly crawls straight to the pantry, ignoring everyone else. From time to time it rears up
    /// and spits an arcing acid volley at the chef and nearby buildings. At the pantry it gnaws it like a regular rat.
    /// </summary>
    public class BossRat : MeleeEnemy
    {
        [SerializeField] private Shell acidPrefab;
        [Tooltip("Where the acid comes out (the mouth, a child of the head bone)")]
        [SerializeField] private Transform mouth;

        private readonly List<Vector3> aims = new List<Vector3>();
        private BossConfig boss;
        private float volleyTimer;
        private float volleyTime = -1f;
        private int shotsFired;

        private bool InVolley => volleyTime >= 0f;

        public override void Init(Core.GameContext context)
        {
            base.Init(context);
            boss = config as BossConfig;
            if (boss != null) volleyTimer = boss.firstVolleyDelay;
            if (acidPrefab != null) PrefabPool.Prewarm(acidPrefab, boss != null ? boss.shotsPerVolley : 3, transform.parent);
        }

        // The pantry and only the pantry: neither the chef, turrets nor bait distract it.
        protected override Targetable SelectTarget() => Context.Base != null && Context.Base.IsAlive ? Context.Base : null;

        protected override void Tick(float dt)
        {
            if (boss == null || acidPrefab == null)
            {
                base.Tick(dt);
                return;
            }

            if (InVolley)
            {
                TickVolley(dt);
                return;
            }

            volleyTimer -= dt;
            if (volleyTimer <= 0f) BeginVolley();
            else base.Tick(dt);
        }

        private void BeginVolley()
        {
            volleyTime = 0f;
            shotsFired = 0;
            Movement.Halt();
            PickAims();
            if (View != null) View.PlaySpit();
        }

        private void TickVolley(float dt)
        {
            Movement.Halt();
            volleyTime += dt;

            if (aims.Count > 0)
            {
                Vector3 look = aims[Mathf.Min(shotsFired, aims.Count - 1)] - transform.position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f) Face(look, dt);
            }

            while (shotsFired < boss.shotsPerVolley && volleyTime >= boss.windup + shotsFired * boss.shotGap)
            {
                Fire(aims[shotsFired % aims.Count]);
                shotsFired++;
            }

            if (volleyTime < boss.volleyDuration) return;
            volleyTime = -1f;
            volleyTimer = Random.Range(boss.volleyInterval.x, boss.volleyInterval.y);
        }

        /// <summary>Volley targets: the chef if he is near and buildings in range (except the pantry). Nobody - around itself.</summary>
        private void PickAims()
        {
            aims.Clear();
            float rangeSqr = boss.volleyRange * boss.volleyRange;
            Targetable player = Context.Player;
            if (player != null && player.IsAlive && FlatSqr(player.Position) <= rangeSqr) aims.Add(player.Position);

            var buildings = BuildingTarget.All;
            int start = buildings.Count > 0 ? Random.Range(0, buildings.Count) : 0;
            for (int i = 0; i < buildings.Count && aims.Count < boss.shotsPerVolley; i++)
            {
                BuildingTarget b = buildings[(start + i) % buildings.Count];
                if (!b.IsAlive || b.Target == Context.Base || FlatSqr(b.Position) > rangeSqr) continue;
                aims.Add(b.Position);
            }

            // The chef is near - the remaining shots go his way too, with spread.
            int known = aims.Count;
            while (aims.Count < boss.shotsPerVolley)
            {
                if (known > 0) aims.Add(aims[aims.Count % known]);
                else
                {
                    float angle = Random.value * Mathf.PI * 2f;
                    aims.Add(transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * Random.Range(boss.randomRange.x, boss.randomRange.y));
                }
            }

            for (int i = 0; i < aims.Count; i++)
            {
                // Repeated shots at the same target land wider - they cover an area, not a single point.
                float spread = i < known ? boss.aimSpread : boss.aimSpread * 2.2f;
                Vector2 offset = Random.insideUnitCircle * spread;
                Vector3 p = aims[i] + new Vector3(offset.x, 0f, offset.y);
                p.y = 0f;
                aims[i] = p;
            }
        }

        private void Fire(Vector3 point)
        {
            Vector3 origin = mouth != null ? mouth.position : transform.position + Vector3.up;
            Vector3 direction = point - origin;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;

            Shell acid = PrefabPool.Spawn(acidPrefab, origin, Quaternion.LookRotation(direction), transform.parent);
            acid.Launch(new ProjectileShot
            {
                Direction = direction,
                TargetPoint = point,
                Speed = boss.acidSpeed,
                Damage = boss.acidDamage,
                Mask = boss.acidMask,
                MaxDistance = boss.volleyRange * 2f,
                Source = DamageSource.Enemy,
                Kind = DamageKind.Normal,
            });
        }

        private float FlatSqr(Vector3 point)
        {
            Vector3 d = point - transform.position;
            d.y = 0f;
            return d.sqrMagnitude;
        }
    }
}
