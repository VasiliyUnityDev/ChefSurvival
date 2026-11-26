using DG.Tweening;
using SurvivalGame.Combat;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>The object flashes red for a moment when damaged.</summary>
    [RequireComponent(typeof(Health), typeof(TintController))]
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] private FeedbackConfig config;

        private Health health;
        private TintController tint;
        private Tween tween;
        private float amount;

        private void Awake()
        {
            health = GetComponent<Health>();
            tint = GetComponent<TintController>();
        }

        private void OnEnable() => health.Damaged += OnDamaged;
        private void OnDisable() => health.Damaged -= OnDamaged;

        private void OnDamaged(float _)
        {
            if (!health.IsAlive) return;
            Stop();
            amount = 1f;
            tint.Apply(config.hitColor, amount);
            tween = DOTween.To(() => amount, SetAmount, 0f, config.hitFlashDuration)
                .SetEase(Ease.InQuad)
                .SetLink(gameObject);
        }

        private void SetAmount(float value)
        {
            amount = value;
            tint.Apply(config.hitColor, value);
        }

        public void Stop() => tween?.Kill();
    }
}
