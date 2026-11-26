using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Result screen (defeat, victory): fades in, pauses the game, shows damage dealt by the chef, skills and towers.
    /// The button restarts the level.
    /// </summary>
    public abstract class ResultScreen : MonoBehaviour
    {
        [SerializeField] protected GameContext context;
        [SerializeField] protected RunStats stats;
        [SerializeField] private GamePause pause;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform window;
        [Tooltip("Window parts in the order they appear (art, title, subtitle, rows, rewards, button)")]
        [SerializeField] private RectTransform[] revealOrder = new RectTransform[0];
        [SerializeField, Min(0f)] private float revealStart = 0.2f;
        [SerializeField, Min(0.01f)] private float revealStep = 0.14f;
        [SerializeField] protected TMP_Text info;
        [SerializeField] private Button restartButton;
        [Tooltip("Scene opened by the button; empty - restart the level")]
        [SerializeField] private string buttonScene = "";

        [Header("Damage")]
        [SerializeField] private DamageRowView chefRow;
        [SerializeField] private DamageRowView skillsRow;
        [SerializeField] private DamageRowView towersRow;

        private bool shown;

        protected virtual void Awake()
        {
            restartButton.onClick.AddListener(Restart);
            group.gameObject.SetActive(false);
        }

        protected void Show()
        {
            if (shown) return;
            shown = true;
            FillInfo();
            group.gameObject.SetActive(true);
            group.alpha = 0f;
            window.localScale = Vector3.one * 0.9f;
            var seq = DOTween.Sequence().SetUpdate(true).SetLink(group.gameObject)
                .Append(group.DOFade(1f, 0.3f))
                .Join(window.DOScale(1f, 0.35f).SetEase(Ease.OutBack));

            for (int i = 0; i < revealOrder.Length; i++)
                if (revealOrder[i] != null) Reveal(seq, revealOrder[i], revealStart + i * revealStep);

            PlayDamage(chefRow);
            PlayDamage(skillsRow);
            PlayDamage(towersRow);
            seq.OnComplete(() => pause.Request(this));
        }

        /// <summary>A part pops in: fades in, grows from 0.6 with a bounce and rises slightly.</summary>
        private static void Reveal(Sequence seq, RectTransform part, float at)
        {
            var cg = part.GetComponent<CanvasGroup>();
            if (cg == null) cg = part.gameObject.AddComponent<CanvasGroup>();
            Vector2 pos = part.anchoredPosition;
            cg.alpha = 0f;
            part.localScale = Vector3.one * 0.6f;
            part.anchoredPosition = pos + new Vector2(0f, -40f);
            seq.Insert(at, cg.DOFade(1f, 0.2f));
            seq.Insert(at, part.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
            seq.Insert(at, part.DOAnchorPos(pos, 0.3f).SetEase(Ease.OutCubic));
        }

        /// <summary>The row number starts counting right after the row itself has appeared.</summary>
        private void PlayDamage(DamageRowView row)
        {
            if (row == null || stats == null) return;
            float max = Mathf.Max(stats.ChefDamage, Mathf.Max(stats.SkillDamage, stats.TowerDamage));
            float value = row == chefRow ? stats.ChefDamage : row == skillsRow ? stats.SkillDamage : stats.TowerDamage;
            row.Play(value, max, RevealTime(row.transform) + 0.25f);
        }

        private float RevealTime(Transform part)
        {
            for (int i = 0; i < revealOrder.Length; i++)
                if (revealOrder[i] != null && (part == revealOrder[i] || part.IsChildOf(revealOrder[i])))
                    return revealStart + i * revealStep;
            return revealStart;
        }

        protected abstract void FillInfo();

        private void Restart()
        {
            pause.Release(this);
            DOTween.KillAll();
            if (string.IsNullOrEmpty(buttonScene)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            else SceneManager.LoadScene(buttonScene);
        }
    }
}
