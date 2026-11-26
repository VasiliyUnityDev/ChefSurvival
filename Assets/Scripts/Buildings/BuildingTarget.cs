using System;
using System.Collections.Generic;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>
    /// Building as a target for rats: health, the shared target list and the destroyed event.
    /// Enemies go to the nearest living building (turrets stand in the way - they do not reach the pantry right away).
    /// </summary>
    [RequireComponent(typeof(Targetable), typeof(Health))]
    public class BuildingTarget : MonoBehaviour
    {
        private static readonly List<BuildingTarget> all = new List<BuildingTarget>();

        [Tooltip("Whether the building is destroyed at zero health (not the pantry - losing it means defeat)")]
        [SerializeField] private bool demolishOnDeath = true;

        public static IReadOnlyList<BuildingTarget> All => all;
        public static event Action ListChanged;

        public Targetable Target { get; private set; }
        public Health Health { get; private set; }
        public bool IsAlive => Health.IsAlive;
        public Vector3 Position => transform.position;

        public event Action<BuildingTarget> Destroyed;

        private void Awake()
        {
            Target = GetComponent<Targetable>();
            Health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            all.Add(this);
            Health.Died += OnDied;
            ListChanged?.Invoke();
        }

        private void OnDisable()
        {
            all.Remove(this);
            Health.Died -= OnDied;
            ListChanged?.Invoke();
        }

        /// <summary>Full health for the current level (building and upgrading repair it).</summary>
        public void SetMaxHealth(float max) => Health.Init(max);

        private void OnDied(Health _)
        {
            ListChanged?.Invoke();
            if (demolishOnDeath) Destroyed?.Invoke(this);
        }

        /// <summary>The living building nearest to the point, or null.</summary>
        public static BuildingTarget Nearest(Vector3 point, BuildingTarget except = null)
        {
            BuildingTarget best = null;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                BuildingTarget target = all[i];
                if (target == except || !target.IsAlive) continue;
                Vector3 delta = target.Position - point;
                delta.y = 0f;
                float sqr = delta.sqrMagnitude;
                if (sqr < bestSqr) { bestSqr = sqr; best = target; }
            }
            return best;
        }
    }
}
