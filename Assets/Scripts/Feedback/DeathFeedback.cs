using System;
using DG.Tweening;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>Death: the object turns black, flies off in an arc tipping backwards and disappears.</summary>
    [RequireComponent(typeof(TintController))]
    public class DeathFeedback : MonoBehaviour
    {
        [SerializeField] private FeedbackConfig config;
        [Tooltip("Tip the object over. Turn off if the model has its own death animation - otherwise it sinks into the floor")]
        [SerializeField] private bool tiltBody = true;
        [Tooltip("What to hide at the moment of death (e.g. the shadow sprite)")]
        [SerializeField] private GameObject[] hideOnDeath;

        private float darkness;

        public void Play(Vector3 awayDirection, Action onComplete)
        {
            if (TryGetComponent(out HitFlash flash)) flash.Stop();
            foreach (var collider in GetComponentsInChildren<Collider>()) collider.enabled = false;
            if (hideOnDeath != null)
                foreach (var go in hideOnDeath) if (go != null) go.SetActive(false);

            awayDirection.y = 0f;
            if (awayDirection.sqrMagnitude < 0.001f) awayDirection = -transform.forward;
            awayDirection.Normalize();

            var tint = GetComponent<TintController>();
            Vector3 landing = transform.position + awayDirection * config.deathDistance;
            transform.rotation = Quaternion.LookRotation(-awayDirection);

            DOTween.Sequence()
                .Join(DOTween.To(() => darkness, v => { darkness = v; tint.Apply(config.deathColor, v); }, 1f, config.deathDuration * 0.3f))
                .Join(transform.DOJump(landing, config.deathJumpPower, 1, config.deathDuration).SetEase(Ease.OutQuad))
                .Join(transform.DOLocalRotate(new Vector3(tiltBody ? config.deathTilt : 0f, 0f, 0f), config.deathDuration, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad))
                .Append(transform.DOScale(0f, config.deathShrinkDuration).SetEase(Ease.InBack))
                .SetLink(gameObject)
                .OnComplete(() => onComplete?.Invoke());
        }
    }
}
