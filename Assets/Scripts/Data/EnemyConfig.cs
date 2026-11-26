using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Enemy parameters.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Enemy Config", fileName = "EnemyConfig")]
    public class EnemyConfig : ScriptableObject
    {
        [Min(1f)] public float maxHealth = 30f;
        [Min(0f)] public float moveSpeed = 2.2f;
        [Min(0f)] public float turnSpeed = 540f;
        [Tooltip("If the chef is closer than this radius the enemy switches to him, otherwise goes to the base")]
        [Min(0f)] public float aggroRadius = 5f;
        [Tooltip("Hunter: always chases the chef, ignores buildings (while the chef is alive)")]
        public bool huntsPlayer;
        [Tooltip("Targets with a radius from this value (buildings) are surrounded in a ring")]
        [Min(0f)] public float wideTargetRadius = 0.8f;
        [Tooltip("Slot spread at a building, degrees from the approach side")]
        [Range(0f, 180f)] public float slotSpread = 70f;
        [Tooltip("How far from the target's edge the enemy stops")]
        [Min(0f)] public float stopDistance = 0.4f;

        [Tooltip("Freeze resistance: 0 - frozen for the full time, 1 - never frozen (boss)")]
        [Range(0f, 1f)] public float freezeResistance;
        [Tooltip("Ice block size when frozen relative to the enemy scale")]
        [Min(0.1f)] public float freezeFxSize = 1.1f;

        [Header("Attack")]
        [Tooltip("Pause between attacks once the enemy has reached the target")]
        [Min(0.1f)] public float attackInterval = 1.2f;
        [Tooltip("Damage per bite")]
        [Min(0f)] public float attackDamage = 15f;
        [Tooltip("How many seconds after the attack starts the bite lands (to match the animation)")]
        [Min(0f)] public float hitDelay = 0.3f;
        [Tooltip("How far past the stop point the bite still reaches - if the target moved further, it misses")]
        [Min(0f)] public float attackReach = 0.6f;

        [Header("Rewards")]
        [Min(0)] public int coinReward = 2;
        [Min(0)] public int xpReward = 1;
    }
}
