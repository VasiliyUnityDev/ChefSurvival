using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Badge above an income building: a coin and "+N" - how much it will bring next morning.
    /// Shown during the day, hidden at night. Gently bobs; faces the camera via Billboard.
    /// </summary>
    public class IncomeBadge : MonoBehaviour
    {
        [SerializeField] private Transform body;
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(0f)] private float bobHeight = 0.12f;
        [SerializeField, Min(0.1f)] private float bobPeriod = 1.6f;

        private Tween bob;
        private Tween pop;
        private bool shown = true;

        public void SetAmount(int coins)
        {
            label.SetText("+{0}", coins);
            if (!shown) return;
            pop?.Kill();
            body.localScale = Vector3.one;
            pop = body.DOPunchScale(Vector3.one * 0.3f, 0.35f, 6, 0.6f).SetLink(gameObject);
        }

        public void SetVisible(bool visible)
        {
            if (visible == shown && gameObject.activeSelf == visible) return;
            shown = visible;
            pop?.Kill();
            if (visible)
            {
                gameObject.SetActive(true);
                body.localScale = Vector3.zero;
                pop = body.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(gameObject);
            }
            else
            {
                pop = body.DOScale(0f, 0.2f).SetEase(Ease.InBack).SetLink(gameObject).OnComplete(() => gameObject.SetActive(false));
            }
        }

        private void OnEnable()
        {
            bob?.Kill();
            body.localPosition = Vector3.zero;
            bob = body.DOLocalMoveY(bobHeight, bobPeriod * 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private void OnDisable() => bob?.Kill();
    }
}
