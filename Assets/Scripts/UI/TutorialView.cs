using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Economy;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// First-run tutorial at the bottom of the screen (chef portrait + speech panel), as in the original.
    /// Steps: build the pantry -> press Fight! -> (hidden during the night) -> collect the morning coins ->
    /// "good luck" for a few seconds, then the tutorial ends for this run.
    /// </summary>
    public class TutorialView : MonoBehaviour
    {
        private enum Step { BuildBase, StartFight, WaitNight, CollectCoins, GoodLuck, Done }

        [SerializeField] private WaveController waves;
        [SerializeField] private GameContext context;
        [Tooltip("Panel root (chef + speech panel), slides in from the bottom")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text label;
        [Tooltip("Arrow pointing down at the Fight! button - shown only on that step")]
        [SerializeField] private Graphic hintArrow;
        [SerializeField, TextArea] private string buildText = "Build the <b>pantry</b> on the glowing spot";
        [SerializeField, TextArea] private string fightText = "Tap <b>Fight!</b> to start the night";
        [SerializeField, TextArea] private string collectText = "<b>Collect</b> the morning coins";
        [SerializeField, TextArea] private string goodLuckText = "Good luck, chef!";
        [SerializeField, Min(0.5f)] private float goodLuckTime = 3f;
        [SerializeField, Min(0f)] private float hiddenOffset = 520f;

        private Step step = Step.BuildBase;
        private Vector2 shownPosition;
        private bool visible;
        private float timer;
        private Tween move;

        private void Awake()
        {
            shownPosition = panel.anchoredPosition;
            panel.anchoredPosition = shownPosition - new Vector2(0f, hiddenOffset);
            group.alpha = 0f;
            if (hintArrow != null)
            {
                hintArrow.rectTransform.DOAnchorPosY(hintArrow.rectTransform.anchoredPosition.y - 14f, 0.4f)
                    .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(hintArrow.gameObject);
                hintArrow.gameObject.SetActive(false);
            }
        }

        private void Start() => Show(buildText);

        private void Update()
        {
            switch (step)
            {
                case Step.BuildBase:
                    if (context.Base != null) { step = Step.StartFight; Show(fightText); }
                    break;
                case Step.StartFight:
                    if (!waves.IsDay) { step = Step.WaitNight; Hide(); }
                    break;
                case Step.WaitNight:
                    // Morning: coins are dropped by the buildings - give them a moment to land.
                    if (waves.IsDay) { step = Step.CollectCoins; timer = 1f; Show(collectText); }
                    break;
                case Step.CollectCoins:
                    timer -= Time.deltaTime;
                    if (timer <= 0f && !CoinsLeft()) { step = Step.GoodLuck; timer = goodLuckTime; Show(goodLuckText); }
                    break;
                case Step.GoodLuck:
                    timer -= Time.deltaTime;
                    if (timer <= 0f || !waves.IsDay) { step = Step.Done; Hide(); }
                    break;
            }
        }

        private bool CoinsLeft()
        {
            Transform root = context.PickupsRoot;
            if (root == null) return false;
            for (int i = 0; i < root.childCount; i++)
                if (root.GetChild(i).gameObject.activeInHierarchy && root.GetChild(i).GetComponent<CoinPickup>() != null) return true;
            return false;
        }

        private void Show(string text)
        {
            label.text = text;
            if (hintArrow != null) hintArrow.gameObject.SetActive(step == Step.StartFight);
            move?.Kill();
            if (!visible)
            {
                visible = true;
                move = DOTween.Sequence().SetLink(gameObject)
                    .Join(panel.DOAnchorPos(shownPosition, 0.45f).SetEase(Ease.OutBack, 1.1f))
                    .Join(group.DOFade(1f, 0.25f));
            }
            else
            {
                panel.anchoredPosition = shownPosition;
                group.alpha = 1f;
                move = panel.DOPunchScale(Vector3.one * 0.05f, 0.3f, 6, 0.5f).SetLink(gameObject);
            }
        }

        private void Hide()
        {
            if (!visible) return;
            visible = false;
            move?.Kill();
            panel.localScale = Vector3.one;
            move = DOTween.Sequence().SetLink(gameObject)
                .Join(panel.DOAnchorPos(shownPosition - new Vector2(0f, hiddenOffset), 0.35f).SetEase(Ease.InBack))
                .Join(group.DOFade(0f, 0.3f));
        }
    }
}
