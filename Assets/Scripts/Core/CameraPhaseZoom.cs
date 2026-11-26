using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>During the day the camera is a bit further (the base and building are visible), in battle it smoothly zooms in on the chef.</summary>
    [RequireComponent(typeof(CameraFollow))]
    public class CameraPhaseZoom : MonoBehaviour
    {
        [SerializeField] private WaveController waves;
        [Tooltip("Distance multiplier during the day")]
        [SerializeField, Min(0.1f)] private float dayDistance = 1.15f;
        [Tooltip("Distance multiplier in battle")]
        [SerializeField, Min(0.1f)] private float battleDistance = 0.85f;
        [SerializeField, Min(0f)] private float duration = 1.2f;
        [SerializeField] private Ease ease = Ease.InOutSine;

        private CameraFollow follow;
        private Tween tween;

        private void Awake()
        {
            follow = GetComponent<CameraFollow>();
            follow.Distance = DistanceFor(waves != null ? waves.Phase : GamePhase.Day);
        }

        private void OnEnable()
        {
            if (waves != null) waves.PhaseChanged += OnPhaseChanged;
        }

        private void OnDisable()
        {
            if (waves != null) waves.PhaseChanged -= OnPhaseChanged;
            tween?.Kill();
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            tween?.Kill();
            tween = DOTween.To(() => follow.Distance, v => follow.Distance = v, DistanceFor(phase), duration)
                .SetEase(ease)
                .SetLink(gameObject);
        }

        private float DistanceFor(GamePhase phase) => phase == GamePhase.Night ? battleDistance : dayDistance;
    }
}
