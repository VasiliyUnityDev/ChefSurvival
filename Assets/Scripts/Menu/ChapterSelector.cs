using System;
using DG.Tweening;
using SurvivalGame.Data;
using SurvivalGame.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.Menu
{
    /// <summary>
    /// Chapter card in the menu: arrows switch chapters, locked chapters are darkened with a lock
    /// and the Start button turns grey until the previous chapter is completed.
    /// </summary>
    public class ChapterSelector : MonoBehaviour
    {
        [SerializeField] private ChapterListConfig config;
        [Tooltip("TEST: all chapters are open from the start (turn off for release)")]
        [SerializeField] private bool unlockAllForTesting;
        [SerializeField] private TMP_Text chapterLabel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private Image diorama;
        [SerializeField] private RectTransform card;
        [SerializeField] private GameObject lockBadge;
        [SerializeField] private TMP_Text lockHint;
        [SerializeField] private Button prevButton;
        [SerializeField] private Button nextButton;

        [Header("Start button")]
        [SerializeField] private Image startImage;
        [SerializeField] private TMP_Text startLabel;
        [SerializeField] private Color lockedTint = new Color(0.55f, 0.5f, 0.5f);
        [SerializeField] private Color lockedDiorama = new Color(0.35f, 0.3f, 0.32f);

        public int Index { get; private set; }
        public bool IsLocked => !unlockAllForTesting && !MetaProgress.IsUnlocked(Index);
        public int Count => config.chapters.Count;

        public event Action<string> Hint;

        private void Awake()
        {
            prevButton.onClick.AddListener(() => Step(-1));
            nextButton.onClick.AddListener(() => Step(1));
        }

        private void Start()
        {
            // Open on the furthest unlocked chapter.
            Index = Mathf.Clamp(MetaProgress.ChaptersCompleted, 0, Count - 1);
            int unlock = MetaProgress.PendingUnlock;
            MetaProgress.PendingUnlock = -1;
            if (unlock == Index && unlock > 0) PlayUnlock();
            else Apply();
        }

        /// <summary>A chapter just opened by a victory: shown locked first, then the lock pops off.</summary>
        private void PlayUnlock()
        {
            Apply();
            diorama.color = lockedDiorama;
            lockBadge.SetActive(true);
            lockHint.SetText("Chapter {0} complete!", Index);
            startImage.color = lockedTint;
            startLabel.text = "Locked";
            var lockT = lockBadge.transform;
            var lockGroup = lockBadge.GetComponent<CanvasGroup>();
            if (lockGroup == null) lockGroup = lockBadge.AddComponent<CanvasGroup>();
            lockGroup.alpha = 1f;
            DOTween.Sequence().SetLink(gameObject)
                .AppendInterval(0.8f)
                .Append(lockT.DOShakeRotation(0.45f, new Vector3(0f, 0f, 22f), 16))
                .Append(lockT.DOScale(1.6f, 0.3f).SetEase(Ease.OutQuad))
                .Join(lockGroup.DOFade(0f, 0.3f))
                .Join(diorama.DOColor(Color.white, 0.5f))
                .Join(startImage.DOColor(Color.white, 0.3f))
                .AppendCallback(() =>
                {
                    lockBadge.SetActive(false);
                    lockT.localScale = Vector3.one;
                    lockT.localRotation = Quaternion.identity;
                    lockGroup.alpha = 1f;
                    startLabel.text = "Start";
                    Hint?.Invoke($"Chapter {Index + 1} unlocked!");
                })
                .Append(startLabel.transform.DOPunchScale(Vector3.one * 0.15f, 0.35f, 6, 0.5f))
                .Join(titleLabel.transform.DOPunchScale(Vector3.one * 0.2f, 0.35f, 6, 0.5f));
        }

        private void Step(int dir)
        {
            int next = Index + dir;
            Button arrow = dir < 0 ? prevButton : nextButton;
            if (next < 0 || next >= Count)
            {
                arrow.transform.DOKill(true);
                arrow.transform.DOPunchPosition(new Vector3(14f * dir, 0f, 0f), 0.3f, 8, 0.5f).SetLink(arrow.gameObject);
                return;
            }
            Index = next;
            card.DOKill(true);
            float x = card.anchoredPosition.x;
            DOTween.Sequence().SetLink(card.gameObject)
                .Append(card.DOAnchorPosX(x - 120f * dir, 0.12f).SetEase(Ease.InQuad))
                .AppendCallback(() => { Apply(); card.anchoredPosition = new Vector2(x + 120f * dir, card.anchoredPosition.y); })
                .Append(card.DOAnchorPosX(x, 0.25f).SetEase(Ease.OutBack));
        }

        private void Apply()
        {
            var chapter = config.chapters[Index];
            chapterLabel.SetText("Chapter {0}", Index + 1);
            titleLabel.text = chapter.title;
            if (chapter.diorama != null) diorama.sprite = chapter.diorama;

            bool locked = IsLocked;
            diorama.color = locked ? lockedDiorama : Color.white;
            lockBadge.SetActive(locked);
            if (locked)
            {
                lockHint.SetText("Complete Chapter {0}", Index);
                lockBadge.transform.DOKill(true);
                lockBadge.transform.DOPunchScale(Vector3.one * 0.15f, 0.3f, 6, 0.5f).SetLink(lockBadge);
            }
            startImage.color = locked ? lockedTint : Color.white;
            startLabel.text = locked ? "Locked" : "Start";

            SetArrow(prevButton, Index > 0);
            SetArrow(nextButton, Index < Count - 1);
            MetaProgress.SelectedChapter = Index;
        }

        /// <summary>Called by the menu when Start is pressed on a locked chapter.</summary>
        public void ShakeLock()
        {
            lockBadge.transform.DOKill(true);
            lockBadge.transform.DOShakeRotation(0.4f, new Vector3(0f, 0f, 18f), 14).SetLink(lockBadge);
            Hint?.Invoke($"Complete Chapter {Index} first");
        }

        /// <summary>No chapter in that direction - the arrow is hidden.</summary>
        private static void SetArrow(Button arrow, bool active)
        {
            if (arrow.gameObject.activeSelf != active) arrow.gameObject.SetActive(active);
        }
    }
}
