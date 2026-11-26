using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>On/off switch: the track changes sprite, the knob slides to the side.</summary>
    [RequireComponent(typeof(Button))]
    public class ToggleSwitch : MonoBehaviour
    {
        [SerializeField] private Image track;
        [SerializeField] private RectTransform knob;
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite offSprite;
        [Tooltip("Knob x when on (off is the mirrored value)")]
        [SerializeField] private float knobX = 32f;
        [SerializeField, Min(0f)] private float duration = 0.18f;

        public bool IsOn { get; private set; }
        public event Action<bool> Toggled;

        private void Awake() => GetComponent<Button>().onClick.AddListener(Flip);

        public void SetValue(bool on, bool animate)
        {
            IsOn = on;
            track.sprite = on ? onSprite : offSprite;
            float x = on ? knobX : -knobX;
            knob.DOKill();
            if (animate) knob.DOAnchorPosX(x, duration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(knob.gameObject);
            else knob.anchoredPosition = new Vector2(x, knob.anchoredPosition.y);
        }

        private void Flip()
        {
            SetValue(!IsOn, true);
            Toggled?.Invoke(IsOn);
        }
    }
}
