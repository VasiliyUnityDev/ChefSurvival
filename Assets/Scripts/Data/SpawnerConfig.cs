using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Parameters of continuous enemy spawning.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Spawner Config", fileName = "SpawnerConfig")]
    public class SpawnerConfig : ScriptableObject
    {
        public EnemyBase enemyPrefab;
        [Min(0f)] public float firstDelay = 1f;
        [Min(0.05f)] public float spawnInterval = 1.2f;
        [Min(1f)] public float spawnRadius = 22f;
        [Min(1)] public int maxAlive = 40;
    }
}
