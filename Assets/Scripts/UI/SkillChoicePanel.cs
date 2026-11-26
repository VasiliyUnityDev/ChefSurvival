using System;
using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Skills;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Skill choice window: shows the cards and reports the choice.</summary>
    public class SkillChoicePanel : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Transform cardsParent;
        [SerializeField] private SkillCardView cardPrefab;

        private readonly List<SkillCardView> cards = new List<SkillCardView>();

        public event Action<SkillDefinition> Chosen;

        private void Awake() => root.SetActive(false);

        public void Show(IReadOnlyList<SkillDefinition> options, Func<SkillDefinition, int> levelOf)
        {
            while (cards.Count < options.Count) cards.Add(Instantiate(cardPrefab, cardsParent));
            for (int i = 0; i < cards.Count; i++)
            {
                bool used = i < options.Count;
                cards[i].gameObject.SetActive(used);
                if (used) cards[i].Bind(options[i], levelOf(options[i]), OnCardClicked);
            }
            root.SetActive(true);
            PlayAppear();
        }

        /// <summary>Cards pop in one by one. The game is paused - the animation runs on real time.</summary>
        private void PlayAppear()
        {
            for (int i = 0; i < cards.Count; i++)
            {
                if (!cards[i].gameObject.activeSelf) continue;
                Transform card = cards[i].transform;
                card.DOKill();
                card.localScale = Vector3.one * 0.6f;
                card.DOScale(1f, 0.35f).SetDelay(0.08f * i).SetEase(Ease.OutBack).SetUpdate(true).SetLink(card.gameObject);
            }
        }

        public void Hide() => root.SetActive(false);

        private void OnCardClicked(SkillDefinition skill) => Chosen?.Invoke(skill);
    }
}
