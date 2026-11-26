using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Salt on an enemy (mark): boosts incoming damage from towers and skills until it expires.</summary>
    [RequireComponent(typeof(Health))]
    public class SaltMarkStatus : MonoBehaviour, IDamageModifier
    {
        private Health health;
        private GameObject marker;
        private float bonus;
        private float until;

        private bool IsActive => Time.time < until;

        private void Awake()
        {
            health = GetComponent<Health>();
            health.AddModifier(this);
        }

        private void OnDestroy()
        {
            if (health != null) health.RemoveModifier(this);
        }

        public void Apply(float bonusDamage, float duration, GameObject markerPrefab)
        {
            bonus = bonusDamage;
            until = Time.time + duration;
            if (marker == null && markerPrefab != null) marker = Instantiate(markerPrefab, transform);
            if (marker != null) marker.SetActive(true);
        }

        public float Modify(float amount, DamageSource source)
        {
            if (!IsActive || (source != DamageSource.Tower && source != DamageSource.Skill)) return amount;
            return amount * (1f + bonus);
        }

        private void Update()
        {
            if (marker != null && marker.activeSelf && !IsActive) marker.SetActive(false);
        }
    }
}
