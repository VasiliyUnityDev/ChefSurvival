using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Automatic shooting parameters. Shared by the hero and towers.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Shooter Config", fileName = "ShooterConfig")]
    public class ShooterConfig : ScriptableObject
    {
        [Min(0.1f)] public float range = 8f;
        [Min(0.02f)] public float fireInterval = 0.4f;
        [Min(0f)] public float damage = 10f;
        [Min(0.1f)] public float projectileSpeed = 25f;
        public Projectile projectilePrefab;

        [Header("Buckshot")]
        [Tooltip("Projectiles per shot (the shotgun fires several in a fan)")]
        [Min(1)] public int pellets = 1;
        [Tooltip("Buckshot fan angle from edge to edge, degrees")]
        [Range(0f, 90f)] public float spreadAngle = 0f;
        [Tooltip("Random deviation of each pellet, degrees")]
        [Range(0f, 15f)] public float spreadJitter = 0f;

        [Header("Sound")]
        [Tooltip("Shot sounds: a random one each time")]
        public AudioClip[] shotSounds;
        [Range(0f, 1f)] public float shotVolume = 0.6f;

        [Header("Critical hits")]
        [Range(0f, 1f)] public float critChance = 0f;
        [Min(1f)] public float critMultiplier = 2.5f;

        /// <summary>Damage of one shot including the crit chance.</summary>
        public float RollDamage(float multiplier) => RollDamage(multiplier, out _);

        public float RollDamage(float multiplier, out bool critical)
        {
            critical = critChance > 0f && Random.value < critChance;
            return damage * multiplier * (critical ? critMultiplier : 1f);
        }
    }
}
