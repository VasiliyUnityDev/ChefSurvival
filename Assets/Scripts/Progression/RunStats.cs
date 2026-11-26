using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Economy;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Progression
{
    /// <summary>Run statistics for the result screen: damage by source, coins and experience earned.</summary>
    public class RunStats : MonoBehaviour
    {
        [SerializeField] private GameContext context;
        [SerializeField] private Wallet wallet;

        public float ChefDamage { get; private set; }
        public float SkillDamage { get; private set; }
        public float TowerDamage { get; private set; }
        public int CoinsEarned { get; private set; }
        public int XpEarned { get; private set; }

        private int lastCoins;

        private void OnEnable()
        {
            Health.AnyDamaged += OnAnyDamaged;
            context.EnemyKilled += OnEnemyKilled;
            if (wallet != null)
            {
                lastCoins = wallet.Coins;
                wallet.Changed += OnCoins;
            }
        }

        private void OnDisable()
        {
            Health.AnyDamaged -= OnAnyDamaged;
            context.EnemyKilled -= OnEnemyKilled;
            if (wallet != null) wallet.Changed -= OnCoins;
        }

        private void OnAnyDamaged(Health target, float amount, DamageSource source)
        {
            switch (source)
            {
                case DamageSource.Player: ChefDamage += amount; break;
                case DamageSource.Skill: SkillDamage += amount; break;
                case DamageSource.Tower: TowerDamage += amount; break;
            }
        }

        private void OnEnemyKilled(EnemyBase enemy) => XpEarned += enemy.Config.xpReward;

        private void OnCoins(int coins)
        {
            if (coins > lastCoins) CoinsEarned += coins - lastCoins;
            lastCoins = coins;
        }
    }
}
