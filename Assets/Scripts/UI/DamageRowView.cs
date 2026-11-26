using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Result screen row: icon, name, damage number and a bar. The number counts up, the bar fills.</summary>
    public class DamageRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text valueLabel;
        [Tooltip("Bar fill: stretched by anchorMax.x")]
        [SerializeField] private RectTransform fill;
        [SerializeField, Min(0.05f)] private float duration = 0.8f;

        public void Clear()
        {
            valueLabel.SetText("0");
            SetFill(0f);
        }

        /// <summary>value - damage of this row, max - the biggest damage among rows (gets the longest bar).</summary>
        public void Play(float value, float max, float delay)
        {
            Clear();
            float share = max > 0f ? Mathf.Clamp01(value / max) * 0.92f : 0f;
            float shown = 0f;
            DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .AppendInterval(delay)
                .Append(DOTween.To(() => shown, v => { shown = v; valueLabel.SetText("{0}", Mathf.RoundToInt(v)); }, value, duration).SetEase(Ease.OutCubic))
                .Join(DOTween.To(() => 0f, SetFill, share, duration).SetEase(Ease.OutCubic))
                .Append(valueLabel.transform.DOPunchScale(Vector3.one * 0.2f, 0.25f, 5, 0.5f));
        }

        private void SetFill(float t) => fill.anchorMax = new Vector2(Mathf.Max(0.04f, t), fill.anchorMax.y);
    }
}
