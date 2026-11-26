using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>
    /// The chef does not die: at zero health the hat turns grey, the chef cannot shoot (but can run),
    /// after a pause health is restored and the hat is white again. Defeat is only when the pantry is destroyed.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class PlayerDeath : MonoBehaviour
    {
        [Tooltip("What is disabled while the chef is down (shooting)")]
        [SerializeField] private Behaviour[] disableOnDeath;
        [Tooltip("Chef model renderer")]
        [SerializeField] private Renderer body;
        [Tooltip("Chef material with a grey hat - used while the chef is down")]
        [SerializeField] private Material downMaterial;
        [Tooltip("Pause before recovery (the bar rolls down to zero)")]
        [SerializeField, Min(0f)] private float recoverDelay = 0.8f;
        [Tooltip("How many seconds it takes to refill health completely")]
        [SerializeField, Min(0.1f)] private float recoverTime = 5f;

        private Health health;
        private Material normalMaterial;
        private float delay;

        private void Awake()
        {
            health = GetComponent<Health>();
            if (body != null) normalMaterial = body.sharedMaterial;
        }

        private void OnEnable()
        {
            health.Died += OnDied;
            health.Revived += OnRevived;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
            health.Revived -= OnRevived;
        }

        private void OnDied(Health _)
        {
            SetActive(false);
            SetDownLook(true);
            delay = recoverDelay;
        }

        private void OnRevived(Health _)
        {
            SetActive(true);
            SetDownLook(false);
        }

        private void Update()
        {
            if (!health.IsDown) return;
            if (delay > 0f)
            {
                delay -= Time.deltaTime;
                return;
            }
            health.Recover(health.Max / recoverTime * Time.deltaTime);
        }

        private void SetActive(bool active)
        {
            foreach (var behaviour in disableOnDeath)
                if (behaviour != null) behaviour.enabled = active;
        }

        private void SetDownLook(bool down)
        {
            if (body == null || downMaterial == null) return;
            body.sharedMaterial = down ? downMaterial : normalMaterial;
        }
    }
}
