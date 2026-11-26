using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Passes the enemy state to the Animator. No Update of its own - Tick is called by EnemyBase from EnemyManager,
    /// so hundreds of enemies do not add hundreds of Updates.
    /// </summary>
    public class EnemyAnimator : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int AttackId = Animator.StringToHash("Attack");
        private static readonly int SpitId = Animator.StringToHash("Spit");
        private static readonly int DeadId = Animator.StringToHash("Dead");
        private static readonly int LocomotionId = Animator.StringToHash("Locomotion");

        [SerializeField] private Animator animator;
        [Tooltip("Speed at which the run animation plays at normal speed")]
        [SerializeField, Min(0.1f)] private float referenceSpeed = 3f;

        private float maxSpeed = 1f;
        private bool frozen;

        private void Reset() => animator = GetComponentInChildren<Animator>();

        public void Init(float moveSpeed)
        {
            maxSpeed = Mathf.Max(0.1f, moveSpeed);
            if (animator == null) return;
            animator.SetBool(DeadId, false);
            // Offset the phases so the crowd does not move in sync.
            animator.Play(LocomotionId, 0, Random.value);
        }

        public void Tick(float speed)
        {
            if (animator == null || frozen) return;
            animator.SetFloat(SpeedId, speed / maxSpeed);
            animator.speed = speed > 0.05f ? Mathf.Clamp(speed / referenceSpeed, 0.6f, 1.8f) : 1f;
        }

        public void PlayAttack()
        {
            if (animator != null) animator.SetTrigger(AttackId);
        }

        /// <summary>Acid volley (boss only - other rats simply never fire the trigger).</summary>
        public void PlaySpit()
        {
            if (animator != null) animator.SetTrigger(SpitId);
        }

        /// <summary>Freeze: the animation stops on the current frame.</summary>
        public void SetFrozen(bool value)
        {
            frozen = value;
            if (animator != null) animator.speed = value ? 0f : 1f;
        }

        public void PlayDeath()
        {
            frozen = false;
            if (animator == null) return;
            animator.speed = 1f;
            animator.SetBool(DeadId, true);
        }
    }
}
