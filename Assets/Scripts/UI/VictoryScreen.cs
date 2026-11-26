using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Victory screen: all nights of the level are survived.</summary>
    public class VictoryScreen : ResultScreen
    {
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private TMP_Text xpLabel;

        private void OnEnable()
        {
            if (context.Waves != null) context.Waves.AllWavesCompleted += OnCompleted;
        }

        private void OnDisable()
        {
            if (context.Waves != null) context.Waves.AllWavesCompleted -= OnCompleted;
        }

        // A short pause so the player sees the dawn.
        private void OnCompleted() => DOVirtual.DelayedCall(1.2f, Show).SetLink(gameObject);

        protected override void FillInfo()
        {
            if (stats == null) return;
            SurvivalGame.Meta.MetaProgress.AddCoins(stats.CoinsEarned);
            SurvivalGame.Meta.MetaProgress.LevelUp();
            SurvivalGame.Meta.MetaProgress.CompleteChapter(SurvivalGame.Meta.MetaProgress.SelectedChapter);
            if (coinsLabel != null) coinsLabel.SetText("+{0}", stats.CoinsEarned);
            if (xpLabel != null) xpLabel.SetText("+{0}", stats.XpEarned);
        }
    }
}
