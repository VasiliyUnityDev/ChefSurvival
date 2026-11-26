using System;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Object health: stores the value, applies damage modifiers, reports damage and death.</summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [Tooltip("At zero health the object does not die but falls and recovers (chef)")]
        [SerializeField] private bool recoverable;

        private readonly List<IDamageModifier> modifiers = new List<IDamageModifier>();

        public float Max => maxHealth;
        public float Current { get; private set; }
        public bool IsAlive => Current > 0f && !IsDown;
        /// <summary>Down and recovering: takes no damage, Current grows to the maximum.</summary>
        public bool IsDown { get; private set; }

        public event Action<float> Damaged;
        public event Action<Health> Died;
        /// <summary>Recovered after a fall (recoverable only).</summary>
        public event Action<Health> Revived;

        /// <summary>Any damage to any Health - for skills that react to hits.</summary>
        public static event Action<Health, float, DamageSource> AnyDamaged;
        /// <summary>The same plus the hit kind (crit, oil) - for damage numbers.</summary>
        public static event Action<Health, float, DamageSource, DamageKind> AnyHit;

        private void Awake() => Current = maxHealth;

        public void Init(float max)
        {
            maxHealth = max;
            Current = max;
        }

        public void AddModifier(IDamageModifier modifier)
        {
            if (!modifiers.Contains(modifier)) modifiers.Add(modifier);
        }

        public void RemoveModifier(IDamageModifier modifier) => modifiers.Remove(modifier);

        public void TakeDamage(float amount, DamageSource source, DamageKind kind = DamageKind.Normal)
        {
            if (!IsAlive || amount <= 0f) return;
            for (int i = 0; i < modifiers.Count; i++) amount = modifiers[i].Modify(amount, source);

            Current = Mathf.Max(0f, Current - amount);
            Damaged?.Invoke(amount);
            AnyDamaged?.Invoke(this, amount, source);
            AnyHit?.Invoke(this, amount, source, kind);
            if (Current > 0f) return;
            if (recoverable) IsDown = true;
            Died?.Invoke(this);
        }

        /// <summary>Recovery of a downed object: health grows, at maximum the object is back in action.</summary>
        public void Recover(float amount)
        {
            if (!IsDown || amount <= 0f) return;
            Current = Mathf.Min(maxHealth, Current + amount);
            if (Current < maxHealth) return;
            IsDown = false;
            Revived?.Invoke(this);
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            Current = Mathf.Min(maxHealth, Current + amount);
        }
    }
}
