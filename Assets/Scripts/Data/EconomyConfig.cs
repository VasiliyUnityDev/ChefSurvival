using SurvivalGame.Economy;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Starting gold and coins dropped by enemies.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Economy Config", fileName = "EconomyConfig")]
    public class EconomyConfig : ScriptableObject
    {
        [Min(0)] public int startCoins = 40;
        public CoinPickup coinPrefab;
        [Tooltip("Maximum coin objects from one enemy (the reward is split between them)")]
        [Min(1)] public int maxCoinsPerKill = 4;
        [Min(0f)] public float dropScatter = 0.8f;
    }
}
