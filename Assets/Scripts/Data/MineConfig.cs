using SurvivalGame.Economy;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Mine: how much gold it brings every morning at each level.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Mine Config", fileName = "MineConfig")]
    public class MineConfig : BuildingConfig
    {
        [Tooltip("Gold per morning per level, index 0 = level 1")]
        public int[] coinsPerMorning = { 15, 25, 40 };
        public CoinPickup coinPrefab;
        [Min(1)] public int coinPieces = 5;
        [Min(0.5f)] public float dropRadius = 2.2f;

        public int CoinsFor(int level) => coinsPerMorning[Mathf.Clamp(level - 1, 0, coinsPerMorning.Length - 1)];
    }
}
