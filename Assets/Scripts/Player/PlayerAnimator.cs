using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Passes the chef state to the Animator: run speed, shots, damage, death.</summary>
    public class PlayerAnimator : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int ShootId = Animator.StringToHash("Shoot");
        private static readonly int HitId = Animator.StringToHash("Hit");
        private static readonly int DeadId = Animator.StringToHash("Dead");
        private static readonly int RunSpeedId = Animator.StringToHash("RunSpeed");
        private static readonly int ShootLeftId = Animator.StringToHash("ShootLeft");

        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private AutoShooter shooter;
        [SerializeField] private Health health;
        [Tooltip("Animator layer with right-hand aiming.")]
        [SerializeField] private int aimLayer = 1;
        [SerializeField] private float aimBlendSpeed = 8f;
        [Header("Off-hand weapon")]
        [SerializeField] private OffhandWeapon offhand;
        [Tooltip("Animator layer with left-hand aiming.")]
        [SerializeField] private int offhandAimLayer = 3;
        [Header("Run")]
        [Tooltip("How much to speed up the run cycle at full joystick tilt - so the feet do not slide")]
        [SerializeField, Min(1f)] private float maxRunPlayback = 2.3f;
        [Tooltip("Forward body lean at full speed, degrees")]
        [SerializeField] private float maxLean = 9f;
        [SerializeField, Min(0f)] private float leanSharpness = 10f;

        private float lean;

        private float aimWeight;
        private float offhandWeight;

        private void Reset()
        {
            animator = GetComponentInChildren<Animator>();
            movement = GetComponent<PlayerMovement>();
            shooter = GetComponent<AutoShooter>();
            health = GetComponent<Health>();
            offhand = GetComponent<OffhandWeapon>();
        }

        private void OnEnable()
        {
            if (shooter != null) shooter.Fired += OnFired;
            if (offhand != null) offhand.Fired += OnOffhandFired;
            if (health != null) { health.Damaged += OnDamaged; health.Died += OnDied; }
        }

        private void OnDisable()
        {
            if (shooter != null) shooter.Fired -= OnFired;
            if (offhand != null) offhand.Fired -= OnOffhandFired;
            if (health != null) { health.Damaged -= OnDamaged; health.Died -= OnDied; }
        }

        private void Update()
        {
            if (animator == null) return;
            float input = movement != null ? movement.Input01 : 0f;
            animator.SetFloat(SpeedId, input, 0.08f, Time.deltaTime);
            animator.SetFloat(RunSpeedId, Mathf.Lerp(1f, maxRunPlayback, input));

            lean = Mathf.Lerp(lean, input * maxLean, 1f - Mathf.Exp(-leanSharpness * Time.deltaTime));
            animator.transform.localRotation = Quaternion.Euler(lean, 0f, 0f);

            bool aiming = shooter != null && shooter.HasTarget && (health == null || health.IsAlive);
            aimWeight = Mathf.MoveTowards(aimWeight, aiming ? 1f : 0f, aimBlendSpeed * Time.deltaTime);
            animator.SetLayerWeight(aimLayer, aimWeight);

            bool offhandAiming = aiming && offhand != null && offhand.Equipped;
            offhandWeight = Mathf.MoveTowards(offhandWeight, offhandAiming ? 1f : 0f, aimBlendSpeed * Time.deltaTime);
            if (offhandAimLayer < animator.layerCount) animator.SetLayerWeight(offhandAimLayer, offhandWeight);
        }

        private void OnFired(Health target, Vector3 direction) => animator.SetTrigger(ShootId);

        private void OnOffhandFired() => animator.SetTrigger(ShootLeftId);

        private void OnDamaged(float amount)
        {
            if (health.IsAlive) animator.SetTrigger(HitId);
        }

        // The chef does not die, he falls into a "ghost" and keeps running - no death animation.
        private void OnDied(Health _) { }
    }
}
