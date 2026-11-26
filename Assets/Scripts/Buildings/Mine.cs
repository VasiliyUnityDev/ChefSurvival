using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Data;
using SurvivalGame.Economy;
using SurvivalGame.UI;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>Income building (food table, pantry): every morning drops coins around itself for the chef to collect.</summary>
    public class Mine : Building
    {
        [SerializeField] private Transform crystals;
        [SerializeField, Min(0f)] private float scalePerLevel = 0.25f;
        [Tooltip("Extra visuals per level: element i is shown from level i + 1 (e.g. more food on the table)")]
        [SerializeField] private GameObject[] levelVisuals;
        [Tooltip("\"+N coins\" badge above the building, shown during the day")]
        [SerializeField] private IncomeBadge incomeBadge;

        private bool subscribed;

        protected override void OnLevelChanged(int level)
        {
            if (crystals != null) crystals.localScale = Vector3.one * (1f + scalePerLevel * (level - 1));
            if (levelVisuals != null)
                for (int i = 0; i < levelVisuals.Length; i++)
                    if (levelVisuals[i] != null) levelVisuals[i].SetActive(i < level);
            if (incomeBadge != null && Config is MineConfig config)
            {
                incomeBadge.SetAmount(config.CoinsFor(level));
                incomeBadge.SetVisible(Context == null || Context.Waves == null || Context.Waves.IsDay);
            }
            if (subscribed || Context == null || Context.Waves == null) return;
            Context.Waves.PhaseChanged += OnPhaseChanged;
            subscribed = true;
        }

        private void OnDestroy()
        {
            if (subscribed && Context != null && Context.Waves != null) Context.Waves.PhaseChanged -= OnPhaseChanged;
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            if (incomeBadge != null) incomeBadge.SetVisible(phase == GamePhase.Day);
            if (phase == GamePhase.Day && Config is MineConfig mine) DropCoins(mine);
        }

        private void DropCoins(MineConfig mine)
        {
            if (mine.coinPrefab == null) return;
            int total = mine.CoinsFor(Level);
            int pieces = Mathf.Min(mine.coinPieces, total);
            for (int i = 0; i < pieces; i++)
            {
                int value = total / pieces + (i < total % pieces ? 1 : 0);
                float angle = (i + Random.value * 0.5f) / pieces * Mathf.PI * 2f;
                Vector3 landing = transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * mine.dropRadius;
                landing.y = 0.4f;

                CoinPickup coin = Instantiate(mine.coinPrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity, Context.PickupsRoot);
                coin.SetValue(value);
                coin.transform.DOJump(landing, 1.5f, 1, 0.5f).SetEase(Ease.OutQuad).SetLink(coin.gameObject);
            }
        }
    }
}
