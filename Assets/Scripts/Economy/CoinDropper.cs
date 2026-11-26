using SurvivalGame.Core;
using SurvivalGame.Data;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Economy
{
    /// <summary>Drops coins from killed enemies.</summary>
    public class CoinDropper : MonoBehaviour
    {
        [SerializeField] private EconomyConfig config;
        [SerializeField] private GameContext context;

        private void OnEnable() => context.EnemyKilled += OnEnemyKilled;
        private void OnDisable() => context.EnemyKilled -= OnEnemyKilled;

        private void OnEnemyKilled(EnemyBase enemy)
        {
            int reward = enemy.Config.coinReward;
            if (reward <= 0 || config.coinPrefab == null) return;

            int pieces = Mathf.Min(reward, config.maxCoinsPerKill);
            int baseValue = reward / pieces;
            int extra = reward % pieces;
            Vector3 origin = enemy.transform.position;

            for (int i = 0; i < pieces; i++)
            {
                Vector2 offset = Random.insideUnitCircle * config.dropScatter;
                Vector3 position = new Vector3(origin.x + offset.x, 0.4f, origin.z + offset.y);
                CoinPickup coin = Instantiate(config.coinPrefab, position, Quaternion.identity, context.PickupsRoot);
                coin.SetValue(baseValue + (i < extra ? 1 : 0));
            }
        }
    }
}
