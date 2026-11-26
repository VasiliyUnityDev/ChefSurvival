using DG.Tweening;
using SurvivalGame.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SurvivalGame.Menu
{
    /// <summary>
    /// Main menu: chapter card with the kitchen diorama, Start button, chapter arrows (one chapter for now)
    /// and the bottom tab bar (Kitchen / Skills / Settings).
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private string gameScene = "Intro";
        [SerializeField] private Button startButton;
        [SerializeField] private ChapterSelector chapters;
        [SerializeField] private RectTransform diorama;
        [SerializeField] private CanvasGroup fade;

        [Header("Tabs")]
        [SerializeField] private Button skillsTab;
        [SerializeField] private Button settingsTab;
        [SerializeField] private TMP_Text toast;

        [Header("Settings popup")]
        [SerializeField] private CanvasGroup settingsOverlay;
        [SerializeField] private SettingsView settings;

        [Header("Skill catalog")]
        [SerializeField] private Button kitchenTab;
        [SerializeField] private RectTransform activeTab;
        [SerializeField] private Sprite skillCard;
        [SerializeField] private Sprite skillStar;
        [SerializeField] private Sprite skillPanel;
        [SerializeField] private SurvivalGame.Skills.SkillDefinition[] skillDefinitions;

        private SkillCatalogView skillCatalog;

        private bool starting;

        private void Awake()
        {
            startButton.onClick.AddListener(StartGame);
            chapters.Hint += ShowToast;
            skillsTab.onClick.AddListener(() => SetSkillsVisible(true));
            kitchenTab.onClick.AddListener(() => SetSkillsVisible(false));
            settingsTab.onClick.AddListener(OpenSettings);
            settings.Closed += CloseSettings;
            settingsOverlay.gameObject.SetActive(false);
            toast.alpha = 0f;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            diorama.DOAnchorPosY(diorama.anchoredPosition.y + 12f, 2.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(diorama.gameObject);
            startButton.transform.DOScale(1.05f, 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(startButton.gameObject);
            if (fade != null)
            {
                fade.alpha = 1f;
                fade.blocksRaycasts = true;
                fade.DOFade(0f, 0.4f).SetLink(fade.gameObject).OnComplete(() => fade.blocksRaycasts = false);
            }
        }

        private void StartGame()
        {
            if (starting) return;
            if (chapters.IsLocked)
            {
                chapters.ShakeLock();
                startButton.transform.DOPunchPosition(new Vector3(12f, 0f, 0f), 0.3f, 10, 0.5f).SetLink(startButton.gameObject);
                return;
            }
            starting = true;
            startButton.transform.DOKill();
            startButton.transform.DOPunchScale(Vector3.one * 0.12f, 0.25f, 6, 0.5f).SetLink(startButton.gameObject);
            if (fade == null)
            {
                SceneManager.LoadScene(gameScene);
                return;
            }
            fade.blocksRaycasts = true;
            fade.DOFade(1f, 0.35f).SetDelay(0.15f).SetLink(fade.gameObject).OnComplete(() =>
            {
                DOTween.KillAll();
                SceneManager.LoadScene(gameScene);
            });
        }

        private void ShowToast(string text)
        {
            toast.text = text;
            toast.DOKill();
            toast.transform.DOKill(true);
            toast.alpha = 1f;
            toast.transform.DOPunchScale(Vector3.one * 0.15f, 0.25f, 6, 0.5f).SetLink(toast.gameObject);
            toast.DOFade(0f, 0.4f).SetDelay(1.2f).SetLink(toast.gameObject);
        }

        private void SetSkillsVisible(bool visible)
        {
            if (visible && skillCatalog == null)
                skillCatalog = new SkillCatalogView((RectTransform)settingsOverlay.transform, toast.font, skillPanel, skillCard, skillStar, skillDefinitions);

            skillCatalog?.SetVisible(visible);
            activeTab.anchoredPosition = ((RectTransform)(visible ? skillsTab.transform : kitchenTab.transform)).anchoredPosition;
        }

        private void OpenSettings()
        {
            settingsOverlay.gameObject.SetActive(true);
            settings.gameObject.SetActive(true);
            settingsOverlay.alpha = 0f;
            settingsOverlay.DOFade(1f, 0.2f).SetLink(settingsOverlay.gameObject);
            var window = (RectTransform)settings.transform;
            window.localScale = Vector3.one * 0.8f;
            window.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(window.gameObject);
        }

        private void CloseSettings()
        {
            settingsOverlay.DOFade(0f, 0.15f).SetLink(settingsOverlay.gameObject).OnComplete(() => settingsOverlay.gameObject.SetActive(false));
        }
    }
}
