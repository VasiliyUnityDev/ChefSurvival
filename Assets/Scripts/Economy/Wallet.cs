using System;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Economy
{
    /// <summary>Player gold.</summary>
    public class Wallet : MonoBehaviour
    {
        [SerializeField] private EconomyConfig config;

        public int Coins { get; private set; }

        public event Action<int> Changed;

        private void Awake() => Coins = config != null ? config.startCoins : 0;

        public bool CanAfford(int amount) => Coins >= amount;

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            Changed?.Invoke(Coins);
        }

        /// <summary>Takes exactly amount if there is enough. Otherwise changes nothing.</summary>
        public bool TrySpend(int amount)
        {
            if (amount < 0 || Coins < amount) return false;
            if (amount == 0) return true;
            Coins -= amount;
            Changed?.Invoke(Coins);
            return true;
        }

        /// <summary>Takes up to amount coins, as many as there are. Returns how many it took.</summary>
        public int Take(int amount)
        {
            int taken = Mathf.Clamp(amount, 0, Coins);
            if (taken == 0) return 0;
            Coins -= taken;
            Changed?.Invoke(Coins);
            return taken;
        }
    }
}
