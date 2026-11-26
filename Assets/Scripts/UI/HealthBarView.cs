using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Health bar (UI Slider) above a character.
    /// Downed (chef) - the fill turns white, rolls down to zero and refills as he recovers.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class HealthBarView : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [Tooltip("Optional: health number (on the player's bar)")]
        [SerializeField] private TMP_Text valueLabel;
        [SerializeField] private Color downColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        [Tooltip("Speed the bar rolls down to zero on a fall, fraction per second")]
        [SerializeField, Min(0.1f)] private float rollSpeed = 1.6f;

        private Image fill;
        private Color normalColor;
        private float shown = -1f;
        private int shownValue = -1;
        private bool wasDown;

        public RectTransform Rect => (RectTransform)transform;

        private void Awake()
        {
            slider.interactable = false;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            if (slider.fillRect != null) fill = slider.fillRect.GetComponent<Image>();
            if (fill != null) normalColor = fill.color;
        }

        private void OnDisable() => shown = -1f;

        public void SetValue(float current, float max) => SetValue(current, max, false);

        public void SetValue(float current, float max, bool down)
        {
            float target = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            if (down != wasDown)
            {
                wasDown = down;
                if (fill != null) fill.color = down ? downColor : normalColor;
            }

            // Rolling down after a fall is smooth, everything else is instant.
            if (shown < 0f || !down || target > shown) shown = target;
            else shown = Mathf.MoveTowards(shown, target, rollSpeed * Time.deltaTime);
            slider.value = shown;

            if (valueLabel == null) return;
            int value = Mathf.CeilToInt(current);
            if (value == shownValue) return;
            shownValue = value;
            valueLabel.SetText("{0}", value);
        }
    }
}
