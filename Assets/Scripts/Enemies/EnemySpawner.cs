using System.Collections.Generic;
using SurvivalGame.Core;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>Continuous enemy spawning in a circle around the centre with a delay and a cap on living enemies.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private SpawnerConfig config;
        [SerializeField] private GameContext context;
        [SerializeField] private Transform center;
        [SerializeField] private Transform enemyParent;

        private readonly List<EnemyBase> alive = new List<EnemyBase>();
        private float timer;

        public int AliveCount => alive.Count;

        private void Start() => timer = config.firstDelay;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = config.spawnInterval;
            if (alive.Count < config.maxAlive) Spawn();
        }

        private void Spawn()
        {
            Vector3 origin = center != null ? center.position : Vector3.zero;
            float angle = Random.value * Mathf.PI * 2f;
            Vector3 position = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * config.spawnRadius;

            EnemyBase enemy = Instantiate(config.enemyPrefab, position, Quaternion.LookRotation(origin - position), enemyParent);
            enemy.Init(context);
            enemy.Died += OnEnemyDied;
            alive.Add(enemy);
        }

        private void OnEnemyDied(EnemyBase enemy)
        {
            enemy.Died -= OnEnemyDied;
            alive.Remove(enemy);
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center != null ? center.position : transform.position, config.spawnRadius);
        }
    }
}
