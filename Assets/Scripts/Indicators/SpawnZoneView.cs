using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Indicators
{
    /// <summary>Ground mark of an enemy exit zone: softly pulses so it is visible from afar.</summary>
    public class SpawnZoneView : MonoBehaviour
    {
        [SerializeField] private Transform marker;
        [SerializeField, Min(0f)] private float pulse = 0.08f;
        [SerializeField, Min(0.1f)] private float period = 0.9f;

        private Vector3 baseScale;

        private void Awake()
        {
            if (marker == null) marker = transform;
            baseScale = marker.localScale;
        }

        private void OnEnable()
        {
            marker.localScale = baseScale;
            marker.DOScale(baseScale * (1f + pulse), period).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(marker.gameObject);
        }

        private void OnDisable() => marker.DOKill();
    }
}
