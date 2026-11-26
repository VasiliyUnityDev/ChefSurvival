using System;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// A single list of living enemies and a single Update for all of them: runs their ManagedUpdate.
    /// Removes the overhead of hundreds of separate Unity Update calls.
    /// </summary>
    public class EnemyManager : MonoBehaviour
    {
        private readonly List<EnemyBase> enemies = new List<EnemyBase>();

        public int Count => enemies.Count;
        public IReadOnlyList<EnemyBase> Enemies => enemies;

        public event Action<EnemyBase> Removed;

        public void Register(EnemyBase enemy)
        {
            enemies.Add(enemy);
            enemy.Died += OnEnemyDied;
        }

        private void OnEnemyDied(EnemyBase enemy)
        {
            enemy.Died -= OnEnemyDied;
            int index = enemies.IndexOf(enemy);
            if (index >= 0)
            {
                int last = enemies.Count - 1;
                enemies[index] = enemies[last];
                enemies.RemoveAt(last);
            }
            Removed?.Invoke(enemy);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                if (i < enemies.Count) enemies[i].ManagedUpdate(dt);
            }
        }
    }
}
