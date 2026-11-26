using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>
    /// Turns the tower "head" towards the shooter's current target.
    /// Without a target (during the day or while the rats are far) it slowly looks around.
    /// </summary>
    public class TurretAim : MonoBehaviour
    {
        [SerializeField] private AutoShooter shooter;
        [SerializeField] private Transform pivot;
        [SerializeField, Min(0f)] private float turnSpeed = 540f;

        [Header("Idle scan")]
        [Tooltip("How many degrees it turns to each side")]
        [SerializeField, Range(0f, 180f)] private float idleAngle = 70f;
        [Tooltip("Seconds per full back-and-forth cycle")]
        [SerializeField, Min(0.5f)] private float idlePeriod = 7f;
        [Tooltip("Speed of returning to scanning after a fight, deg/s")]
        [SerializeField, Min(0f)] private float idleTurnSpeed = 60f;

        private float baseYaw;
        private float phase;

        private void Reset() => shooter = GetComponentInParent<AutoShooter>();

        private void Awake()
        {
            if (pivot != null) baseYaw = pivot.eulerAngles.y;
            phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            if (shooter == null || pivot == null) return;

            if (shooter.HasTarget)
            {
                Vector3 dir = shooter.CurrentTarget.transform.position - pivot.position;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.0001f) return;
                pivot.rotation = Quaternion.RotateTowards(pivot.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
                return;
            }

            // Smooth sine sway: slows down at the edges as if the turret is scanning.
            float yaw = baseYaw + Mathf.Sin(Time.time * Mathf.PI * 2f / idlePeriod + phase) * idleAngle;
            pivot.rotation = Quaternion.RotateTowards(pivot.rotation, Quaternion.Euler(0f, yaw, 0f), idleTurnSpeed * Time.deltaTime);
        }
    }
}
