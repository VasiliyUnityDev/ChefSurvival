using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Night strip node as in the original: a completed night is a dark plate with a green check mark,
    /// the current one is orange with a glow and a moon, a future one is dark with a dim moon, the boss is red with a rat.
    /// </summary>
    public class WaveNodeView : MonoBehaviour
    {
        public enum State { Future, Next, Current, Done }

        [SerializeField] private Image background;
        [SerializeField] private Image icon;
        [SerializeField] private Image glow;
        [Header("Plates")]
        [SerializeField] private Sprite darkPlate;
        [SerializeField] private Sprite activePlate;
        [SerializeField] private Sprite bossPlate;
        [Header("Icons")]
        [SerializeField] private Sprite moonSprite;
        [SerializeField] private Sprite moonDimSprite;
        [SerializeField] private Sprite bossSprite;
        [SerializeField] private Sprite checkSprite;

        private bool boss;
        private Tween pulse;
        private Tween glowPulse;

        public void Setup(int index, bool isBoss) => boss = isBoss;

        public void SetState(State state)
        {
            pulse?.Kill();
            glowPulse?.Kill();
            transform.localScale = Vector3.one;
            bool active = state == State.Current || state == State.Next;

            background.sprite = state == State.Done ? darkPlate : boss ? bossPlate : active ? activePlate : darkPlate;
            icon.sprite = state == State.Done ? checkSprite : boss ? bossSprite : active ? moonSprite : moonDimSprite;
            icon.color = Color.white;

            if (glow != null)
            {
                glow.enabled = active;
                glow.color = new Color(1f, 1f, 1f, active ? 0.9f : 0f);
                if (state == State.Current)
                    glowPulse = glow.DOFade(0.45f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
            }
            if (state == State.Current)
                pulse = transform.DOScale(1.12f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
            else if (active)
                transform.localScale = Vector3.one * 1.1f;
        }
    }
}
