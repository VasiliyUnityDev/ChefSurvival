using System;
using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Skill card (ticket style): name on top, icon in the frame with a glow of the skill colour,
    /// a row of level stars and the next level description on the parchment.
    /// Stars: earned ones are gold, the next one (given by this choice) blinks, the rest are dark.
    /// </summary>
    public class SkillCardView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image header;
        [SerializeField] private Image iconFrame;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text iconLetter;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private GameObject newBadge;
        [SerializeField] private Transform starsParent;
        [SerializeField] private Image starPrefab;
        [SerializeField] private Sprite starActive;
        [SerializeField] private Sprite starInactive;

        private readonly List<Image> stars = new List<Image>();
        private SkillDefinition skill;
        private Action<SkillDefinition> onClick;

        public RectTransform Rect => (RectTransform)transform;

        private void Awake() => button.onClick.AddListener(() => onClick?.Invoke(skill));

        public void Bind(SkillDefinition definition, int currentLevel, Action<SkillDefinition> clicked)
        {
            skill = definition;
            onClick = clicked;
            int next = currentLevel + 1;

            title.text = definition.DisplayName;
            description.text = definition.DescriptionFor(next);
            if (header != null) header.color = definition.Color;
            // Soft glow of the skill colour behind the icon.
            if (iconFrame != null) iconFrame.color = new Color(definition.Color.r, definition.Color.g, definition.Color.b, iconFrame.color.a);
            icon.sprite = definition.Icon;
            icon.enabled = definition.Icon != null;
            iconLetter.gameObject.SetActive(definition.Icon == null);
            iconLetter.text = string.IsNullOrEmpty(definition.DisplayName) ? "?" : definition.DisplayName.Substring(0, 1);
            if (newBadge != null) newBadge.SetActive(currentLevel == 0);

            BindStars(definition.MaxLevel, currentLevel);
        }

        private void BindStars(int max, int current)
        {
            while (stars.Count < max) stars.Add(Instantiate(starPrefab, starsParent));
            for (int i = 0; i < stars.Count; i++)
            {
                Image star = stars[i];
                star.gameObject.SetActive(i < max);
                star.transform.DOKill();
                star.transform.localScale = Vector3.one;
                star.color = Color.white;
                star.sprite = i <= current ? starActive : starInactive;
                if (i != current) continue;

                // The star this choice adds: blinks and pulses (unscaled time, the game is paused).
                star.DOFade(0.35f, 0.45f).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(star.gameObject);
                star.transform.DOScale(1.25f, 0.45f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true).SetLink(star.gameObject);
            }
        }
    }
}
