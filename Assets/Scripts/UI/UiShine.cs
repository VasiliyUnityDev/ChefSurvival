using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// A light streak sweeps across a button now and then (the stripe sits under a mask in the button's shape).
    /// Unscaled time - works on pause and in menus.
    /// </summary>
    public class UiShine : MonoBehaviour
    {
        [SerializeField] private RectTransform stripe;
        [SerializeField] private RectTransform area;
        [SerializeField, Min(0.05f)] private float sweepTime = 0.6f;
        [SerializeField, Min(0f)] private float interval = 2.2f;
        [SerializeField, Min(0f)] private float firstDelay = 0.8f;

        private Sequence loop;

        private void OnEnable()
        {
            float half = area.rect.width * 0.5f + stripe.rect.width;
            stripe.anchoredPosition = new Vector2(-half, 0f);
            loop = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .AppendInterval(firstDelay)
                .Append(stripe.DOAnchorPosX(half, sweepTime).From(new Vector2(-half, 0f)).SetEase(Ease.InOutSine))
                .AppendInterval(interval)
                .SetLoops(-1);
        }

        private void OnDisable() => loop?.Kill();
    }
}
