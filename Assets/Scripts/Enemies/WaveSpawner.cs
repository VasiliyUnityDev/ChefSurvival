using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using SurvivalGame.Core;
using SurvivalGame.Data;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SurvivalGame.Enemies
{
    /// <summary>Spawns one wave from its description: in batches, from the chosen sides. Reports when the wave is cleared.</summary>
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private WaveSetConfig config;
        [SerializeField] private GameContext context;
        [SerializeField] private Transform center;
        [SerializeField] private Transform enemyParent;
        [SerializeField] private EnemyManager enemies;
        [Tooltip("Enemy exit zones. A wave with N directions uses the first N zones")]
        [SerializeField] private List<SpawnZone> zones = new List<SpawnZone>();

        private readonly List<float> directions = new List<float>();
        private readonly List<SpawnZone> activeZones = new List<SpawnZone>();
        private Coroutine routine;
        private int queued;
        private WaveDefinition current;

        public WaveSetConfig Config => config;
        public bool IsSpawning { get; private set; }
        public int Remaining => queued + enemies.Count;
        /// <summary>Angles (radians) the current wave comes from - for future indicators.</summary>
        public IReadOnlyList<float> Directions => directions;
        /// <summary>All exit zones - shown by the path indicators.</summary>
        public IReadOnlyList<SpawnZone> Zones => zones;
        /// <summary>How many enemies of the current wave have not come out yet.</summary>
        public int Queued => queued;
        /// <summary>How many more seconds enemies of the current wave will keep coming out (night timer).</summary>
        public float SpawnTimeLeft => IsSpawning && current != null ? Mathf.Ceil(queued / (float)Mathf.Max(1, current.batchSize)) * current.spawnInterval : 0f;

        /// <summary>
        /// How many enemies will come out of the zone: during the day - in the next wave, at night - not yet spawned in the current one.
        /// Enemies are split evenly between the active zones of the wave.
        /// </summary>
        public int CountFor(SpawnZone zone, WaveDefinition wave, bool spawning)
        {
            if (wave == null || zone == null) return 0;
            int active = Mathf.Max(1, Mathf.Min(wave.directions, ActiveZoneCount()));
            int index = ActiveIndexOf(zone);
            if (index < 0 || index >= active) return 0;
            int total = spawning ? queued : TotalOf(wave);
            return total / active + (index < total % active ? 1 : 0);
        }

        private int ActiveZoneCount()
        {
            int n = 0;
            foreach (var z in zones) if (z != null && z.isActiveAndEnabled) n++;
            return n;
        }

        private int ActiveIndexOf(SpawnZone zone)
        {
            int n = 0;
            foreach (var z in zones)
            {
                if (z == null || !z.isActiveAndEnabled) continue;
                if (z == zone) return n;
                n++;
            }
            return -1;
        }

        private static int TotalOf(WaveDefinition wave)
        {
            int total = 0;
            foreach (var group in wave.groups) total += group.count;
            return total;
        }

        public event Action WaveCleared;

        /// <summary>The location spawned by the loader: base centre, enemy exits and (optionally) its own wave set.</summary>
        public void SetLocation(Transform baseCenter, IReadOnlyList<SpawnZone> spawnZones, WaveSetConfig waveSet)
        {
            center = baseCenter;
            zones.Clear();
            zones.AddRange(spawnZones);
            if (waveSet != null) config = waveSet;
        }

        private void OnEnable() => enemies.Removed += OnEnemyRemoved;
        private void OnDisable() => enemies.Removed -= OnEnemyRemoved;

        public void StartWave(WaveDefinition wave)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(Run(wave));
        }

        private IEnumerator Run(WaveDefinition wave)
        {
            IsSpawning = true;
            current = wave;
            PickDirections(wave.directions);
            PickZones(wave.directions);
            List<EnemyBase> queue = BuildQueue(wave);
            queued = queue.Count;

            for (int i = 0; i < queue.Count;)
            {
                for (int b = 0; b < wave.batchSize && i < queue.Count; b++, i++)
                {
                    queued--;
                    Spawn(queue[i]);
                }
                yield return new WaitForSeconds(wave.spawnInterval);
            }

            IsSpawning = false;
            routine = null;
            CheckCleared();
        }

        private void PickDirections(int count)
        {
            directions.Clear();
            float start = Random.value * Mathf.PI * 2f;
            for (int i = 0; i < count; i++) directions.Add(start + i * Mathf.PI * 2f / count + Random.Range(-0.3f, 0.3f));
        }

        private void PickZones(int count)
        {
            activeZones.Clear();
            foreach (var zone in zones)
            {
                if (activeZones.Count >= count) break;
                if (zone != null && zone.isActiveAndEnabled) activeZones.Add(zone);
            }
        }

        private static List<EnemyBase> BuildQueue(WaveDefinition wave)
        {
            var queue = new List<EnemyBase>();
            foreach (var group in wave.groups)
                if (!group.spawnLast)
                    for (int i = 0; i < group.count; i++) queue.Add(group.enemyPrefab);

            for (int i = queue.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (queue[i], queue[j]) = (queue[j], queue[i]);
            }

            // The boss and other "final" groups come after everyone else.
            foreach (var group in wave.groups)
                if (group.spawnLast)
                    for (int i = 0; i < group.count; i++) queue.Add(group.enemyPrefab);
            return queue;
        }

        private void Spawn(EnemyBase prefab)
        {
            if (prefab == null) return;
            Vector3 origin = context.Base != null ? context.Base.Position : center != null ? center.position : Vector3.zero;
            Vector3 position;
            Transform exit = null;
            if (activeZones.Count > 0)
                position = activeZones[Random.Range(0, activeZones.Count)].RandomPoint(out exit);
            else
            {
                float angle = directions[Random.Range(0, directions.Count)] + Random.Range(-1f, 1f) * config.directionSpread * Mathf.Deg2Rad;
                position = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * config.spawnRadius;
            }

            EnemyBase enemy = Instantiate(prefab, position, Quaternion.LookRotation(origin - position), enemyParent);
            enemy.Init(context);
            enemies.Register(enemy);
            if (exit != null) PlayEmerge(enemy.transform, exit);
        }

        /// <summary>The enemy grows out of the hatch; the hatch puffs smoke.</summary>
        private void PlayEmerge(Transform enemy, Transform exit)
        {
            Vector3 target = enemy.localScale;
            enemy.localScale = target * 0.05f;
            enemy.DOScale(target, config.emergeDuration).SetEase(Ease.OutBack).SetLink(enemy.gameObject);
            var smoke = exit.GetComponentInChildren<ParticleSystem>();
            if (smoke != null) smoke.Emit(config.emergeSmoke);
        }

        private void OnEnemyRemoved(EnemyBase _) => CheckCleared();

        private void CheckCleared()
        {
            if (!IsSpawning && enemies.Count == 0) WaveCleared?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center != null ? center.position : transform.position, config.spawnRadius);
        }
    }
}
