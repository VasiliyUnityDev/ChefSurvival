using System.Collections.Generic;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Burning: damage in ticks over time, flames burn on the target (pooled effect that follows the target).
    /// All burning targets tick in a single Update (BurnRunner), with no components on the enemies.
    /// Re-igniting refreshes the time and takes the stronger damage.
    /// </summary>
    public static class Burning
    {
        private const float TickInterval = 0.5f;

        private class Burn
        {
            public Health Target;
            public float Dps;
            public float TimeLeft;
            public float TickTimer;
            public Transform Fx;
            public float Height;
        }

        private static readonly List<Burn> Active = new List<Burn>();
        private static readonly Dictionary<Health, Burn> ByTarget = new Dictionary<Health, Burn>();
        private static BurnRunner runner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active.Clear();
            ByTarget.Clear();
            runner = null;
        }

        public static bool IsBurning(Health target) => target != null && ByTarget.ContainsKey(target);

        public static void Apply(Health target, float damagePerSecond, float duration, Transform fxPrefab)
        {
            if (target == null || !target.IsAlive || duration <= 0f || damagePerSecond <= 0f) return;
            EnsureRunner();
            if (ByTarget.TryGetValue(target, out Burn burn))
            {
                burn.Dps = Mathf.Max(burn.Dps, damagePerSecond);
                burn.TimeLeft = Mathf.Max(burn.TimeLeft, duration);
                return;
            }

            burn = new Burn { Target = target, Dps = damagePerSecond, TimeLeft = duration, TickTimer = TickInterval };
            burn.Height = target.TryGetComponent(out Collider col) ? col.bounds.size.y * 0.55f : 0.5f;
            if (fxPrefab != null) burn.Fx = PrefabPool.Spawn(fxPrefab, target.transform.position + Vector3.up * burn.Height, Quaternion.identity, null);
            Active.Add(burn);
            ByTarget.Add(target, burn);
        }

        internal static void Tick(float dt)
        {
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                Burn burn = Active[i];
                bool alive = burn.Target != null && burn.Target.IsAlive;
                if (alive)
                {
                    if (burn.Fx != null) burn.Fx.position = burn.Target.transform.position + Vector3.up * burn.Height;
                    burn.TimeLeft -= dt;
                    burn.TickTimer -= dt;
                    if (burn.TickTimer <= 0f)
                    {
                        burn.TickTimer += TickInterval;
                        burn.Target.TakeDamage(burn.Dps * TickInterval, DamageSource.Skill, DamageKind.Fire);
                        alive = burn.Target != null && burn.Target.IsAlive;
                    }
                }
                if (alive && burn.TimeLeft > 0f) continue;
                End(burn, i);
            }
        }

        private static void End(Burn burn, int index)
        {
            if (burn.Fx != null) PrefabPool.Despawn(burn.Fx);
            Active.RemoveAt(index);
            // The key is the reference itself: removal works even for a destroyed target.
            ByTarget.Remove(burn.Target);
        }

        private static void EnsureRunner()
        {
            if (runner != null) return;
            var go = new GameObject("BurnRunner") { hideFlags = HideFlags.HideInHierarchy };
            runner = go.AddComponent<BurnRunner>();
        }
    }

    /// <summary>The single Update for all burning targets.</summary>
    public sealed class BurnRunner : MonoBehaviour
    {
        private void Update() => Burning.Tick(Time.deltaTime);
    }
}
