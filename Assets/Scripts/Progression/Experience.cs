using System;
using SurvivalGame.Core;
using SurvivalGame.Data;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Progression
{
    /// <summary>Run experience: accumulates from kills, a new level at the threshold.</summary>
    public class Experience : MonoBehaviour
    {
        [SerializeField] private ProgressionConfig config;
        [SerializeField] private GameContext context;

        public int Level { get; private set; } = 1;
        public int Xp { get; private set; }
        public int Required => config.XpFor(Level);
        public bool IsMax => config.maxLevel > 0 && Level >= config.maxLevel;

        public event Action Changed;
        public event Action<int> LeveledUp;

        private void OnEnable() => context.EnemyKilled += OnEnemyKilled;
        private void OnDisable() => context.EnemyKilled -= OnEnemyKilled;

        private void OnEnemyKilled(EnemyBase enemy) => Add(enemy.Config.xpReward);

        public void Add(int amount)
        {
            if (amount <= 0 || IsMax) return;
            Xp += amount;
            while (!IsMax && Xp >= Required)
            {
                Xp -= Required;
                Level++;
                LeveledUp?.Invoke(Level);
            }
            if (IsMax) Xp = 0;
            Changed?.Invoke();
        }
    }
}
