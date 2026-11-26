using UnityEngine;

namespace SurvivalGame.Loading
{
    /// <summary>Smooth periodic zoom in/out of the picture (loading screen) with a slight drift.</summary>
    public class BreathingZoom : MonoBehaviour
    {
        [Tooltip("How much it zooms in: 0.06 = up to 106%")]
        [SerializeField, Range(0f, 0.3f)] private float amount = 0.06f;
        [Tooltip("Duration of a full zoom in/out cycle, seconds")]
        [SerializeField, Min(0.5f)] private float period = 4f;
        [Tooltip("Slight picture drift in sync, in pixels")]
        [SerializeField] private Vector2 drift = new Vector2(10f, 14f);

        private RectTransform rect;
        private Vector2 basePosition;
        private float time;

        private void Awake()
        {
            rect = (RectTransform)transform;
            basePosition = rect.anchoredPosition;
        }

        private void Update()
        {
            time += Time.unscaledDeltaTime;
            float phase = time / period * Mathf.PI * 2f;
            // 0..1, starts at the original size and smoothly speeds up / slows down.
            float wave = 0.5f - 0.5f * Mathf.Cos(phase);
            rect.localScale = Vector3.one * (1f + amount * wave);
            rect.anchoredPosition = basePosition + new Vector2(Mathf.Sin(phase * 0.5f) * drift.x, wave * drift.y);
        }
    }
}
