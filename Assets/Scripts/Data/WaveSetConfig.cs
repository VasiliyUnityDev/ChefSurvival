using System;
using System.Collections.Generic;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Data
{
    [Serializable]
    public class SpawnGroup
    {
        public EnemyBase enemyPrefab;
        [Min(1)] public int count = 5;
        [Tooltip("Come out at the very end of the wave, after everyone else (boss)")]
        public bool spawnLast;
    }

    [Serializable]
    public class WaveDefinition
    {
        public List<SpawnGroup> groups = new List<SpawnGroup>();
        [Tooltip("Pause between enemy batches")]
        [Min(0.05f)] public float spawnInterval = 0.7f;
        [Tooltip("Enemies per batch")]
        [Min(1)] public int batchSize = 2;
        [Tooltip("How many sides the wave comes from")]
        [Min(1)] public int directions = 1;
        [Tooltip("Boss night: marked with a skull on the wave strip")]
        public bool isBoss;
    }

    /// <summary>The level's wave set. The player starts each wave.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Wave Set Config", fileName = "WaveSetConfig")]
    public class WaveSetConfig : ScriptableObject
    {
        [Min(1f)] public float spawnRadius = 22f;
        [Tooltip("Angle spread within one direction, degrees")]
        [Range(0f, 90f)] public float directionSpread = 18f;
        [Header("Emerging from a hatch")]
        [Min(0.05f)] public float emergeDuration = 0.45f;
        [Min(0)] public int emergeSmoke = 8;
        public List<WaveDefinition> waves = new List<WaveDefinition>();
    }
}
