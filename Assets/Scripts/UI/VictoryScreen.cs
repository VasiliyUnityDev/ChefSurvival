using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Victory screen: all nights of the level are survived.</summary>
    public class VictoryScreen : ResultScreen
    {
        [Tooltip("Dollars (meta currency) reward label")]
        [UnityEngine.Serialization.FormerlySerializedAs("coinsLabel")]
        [SerializeField] private TMP_Text dollarsLabel;
        [Tooltip("Dollars for a won chapter: base + per survived night")]
        [SerializeField, Min(0)] private int dollarsBase = 100;
        [SerializeField, Min(0)] private int dollarsPerNight = 20;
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
            int nights = context.Waves != null ? context.Waves.WaveCount : 0;
            int dollars = dollarsBase + dollarsPerNight * nights;
            SurvivalGame.Meta.MetaProgress.AddDollars(dollars);
            SurvivalGame.Meta.MetaProgress.LevelUp();
            SurvivalGame.Meta.MetaProgress.CompleteChapter(SurvivalGame.Meta.MetaProgress.SelectedChapter);
            if (dollarsLabel != null) dollarsLabel.SetText("+{0}", dollars);
            if (xpLabel != null) xpLabel.SetText("+{0}", stats.XpEarned);
        }
    }
}
