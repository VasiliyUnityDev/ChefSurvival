using DG.Tweening;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// "Alert!" popup with the panicking chef: pops up from the bottom when the rats start hitting the pantry,
    /// stays for a few seconds and hides. Does not repeat more often than the cooldown.
    /// </summary>
    public class BaseAlertView : MonoBehaviour
    {
        [SerializeField] private GameContext context;
        [SerializeField] private RectTransform panel;
        [SerializeField] private CanvasGroup group;
        [SerializeField, Min(0.5f)] private float showTime = 2.5f;
        [Tooltip("Pause before the popup can appear again, s")]
        [SerializeField, Min(0f)] private float cooldown = 15f;
        [Tooltip("How far below its spot the panel starts, canvas px")]
        [SerializeField] private float hiddenOffset = 520f;

        private Health baseHealth;
        private Vector2 shownPos;
        private float lastShown = -999f;
        private Sequence seq;

        private void Awake()
        {
            shownPos = panel.anchoredPosition;
            panel.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            context.BaseChanged += Watch;
            Watch(context.Base);
        }

        private void OnDisable()
        {
            context.BaseChanged -= Watch;
            Watch(null);
        }

        private void Watch(Targetable target)
        {
            if (baseHealth != null) baseHealth.Damaged -= OnBaseDamaged;
            baseHealth = target != null ? target.GetComponent<Health>() : null;
            if (baseHealth != null) baseHealth.Damaged += OnBaseDamaged;
        }

        private void OnBaseDamaged(float _)
        {
            if (!baseHealth.IsAlive || Time.time - lastShown < cooldown) return;
            lastShown = Time.time;
            Show();
        }

        private void Show()
        {
            seq?.Kill();
            panel.gameObject.SetActive(true);
            panel.anchoredPosition = shownPos + Vector2.down * hiddenOffset;
            panel.localRotation = Quaternion.identity;
            panel.localScale = Vector3.one;
            group.alpha = 0f;
            seq = DOTween.Sequence().SetLink(panel.gameObject)
                .Append(panel.DOAnchorPos(shownPos, 0.4f).SetEase(Ease.OutBack))
                .Join(group.DOFade(1f, 0.2f))
                .Append(panel.DOShakeRotation(0.5f, new Vector3(0f, 0f, 6f), 14, 90f, true))
                .Join(panel.DOPunchScale(Vector3.one * 0.08f, 0.5f, 6, 0.5f))
                .AppendInterval(showTime)
                .Append(panel.DOAnchorPos(shownPos + Vector2.down * hiddenOffset, 0.3f).SetEase(Ease.InBack))
                .Join(group.DOFade(0f, 0.3f))
                .OnComplete(() => panel.gameObject.SetActive(false));
        }
    }
}
