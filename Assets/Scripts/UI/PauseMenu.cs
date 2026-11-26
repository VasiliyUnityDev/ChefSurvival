using DG.Tweening;
using SurvivalGame.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>Pause button at the top left and the "Pause" window: return, settings, menu.</summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GamePause pause;
        [SerializeField] private Button pauseButton;
        [Tooltip("Dim overlay holding both windows")]
        [SerializeField] private CanvasGroup overlay;
        [SerializeField] private RectTransform pauseWindow;
        [SerializeField] private Button returnButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private SettingsView settings;
        [Tooltip("Scene opened by the Menu button")]
        [SerializeField] private int menuSceneIndex;

        private void Awake()
        {
            pauseButton.onClick.AddListener(Open);
            returnButton.onClick.AddListener(Close);
            settingsButton.onClick.AddListener(OpenSettings);
            menuButton.onClick.AddListener(GoToMenu);
            settings.Closed += CloseSettings;
            overlay.gameObject.SetActive(false);
        }

        private void Open()
        {
            pause.Request(this);
            overlay.gameObject.SetActive(true);
            settings.gameObject.SetActive(false);
            overlay.DOKill();
            overlay.alpha = 0f;
            overlay.DOFade(1f, 0.2f).SetUpdate(true).SetLink(overlay.gameObject);
            Pop(pauseWindow);
        }

        private void Close()
        {
            overlay.DOKill();
            overlay.DOFade(0f, 0.15f).SetUpdate(true).SetLink(overlay.gameObject).OnComplete(() =>
            {
                overlay.gameObject.SetActive(false);
                pause.Release(this);
            });
        }

        private void OpenSettings()
        {
            pauseWindow.gameObject.SetActive(false);
            settings.gameObject.SetActive(true);
            Pop((RectTransform)settings.transform);
        }

        private void CloseSettings()
        {
            settings.gameObject.SetActive(false);
            pauseWindow.gameObject.SetActive(true);
            Pop(pauseWindow);
        }

        private void GoToMenu()
        {
            pause.Release(this);
            DOTween.KillAll();
            SceneManager.LoadScene(menuSceneIndex);
        }

        private static void Pop(RectTransform window)
        {
            window.DOKill();
            window.localScale = Vector3.one * 0.8f;
            window.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(window.gameObject);
        }
    }
}
