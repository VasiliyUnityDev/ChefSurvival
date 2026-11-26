using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>All main chef parameters: movement, health, coin pickup, shooting.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Player Config", fileName = "PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        [Min(0f)] public float maxMoveSpeed = 6f;
        [Tooltip("Speed by joystick tilt: X - tilt 0..1, Y - fraction of max speed 0..1")]
        public AnimationCurve speedByInput = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [Min(0f)] public float turnSpeed = 900f;

        [Header("Health")]
        [Min(1f)] public float maxHealth = 100f;

        [Header("Pickups")]
        [Min(0f)] public float pickupRadius = 3f;
        [Min(0.1f)] public float magnetSpeed = 14f;

        [Header("Combat")]
        public ShooterConfig shooter;
    }
}
