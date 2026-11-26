using DG.Tweening;
using SurvivalGame.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>The "Fight!" button during the day (bottom right, as in the original) and a hint if the pantry is not built yet.</summary>
    public class BattleButtonView : MonoBehaviour
    {
        [SerializeField] private WaveController waves;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text hint;

        private bool shown;

        private void OnEnable() => button.onClick.AddListener(OnClick);
        private void OnDisable() => button.onClick.RemoveListener(OnClick);

        private void OnClick() => waves.TryStartWave();

        private void Start()
        {
            button.transform.DOScale(1.06f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(button.gameObject);
        }

        private void Update()
        {
            bool show = waves.CanStartWave;
            if (show != shown || button.gameObject.activeSelf != show)
            {
                shown = show;
                button.gameObject.SetActive(show);
            }
            bool needPantry = waves.IsDay && waves.HasNextWave && !waves.CanStartWave;
            // Hide the hint together with its backing (the text's parent).
            GameObject hintRoot = hint != null ? (hint.transform.parent != null && hint.transform.parent != transform ? hint.transform.parent.gameObject : hint.gameObject) : null;
            if (hintRoot != null && hintRoot.activeSelf != needPantry) hintRoot.SetActive(needPantry);
        }
    }
}
