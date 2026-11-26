using System;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>Day and night cycle: a wave starts only on the player's command, after it is cleared it is day again.</summary>
    public class WaveController : MonoBehaviour
    {
        [SerializeField] private WaveSpawner spawner;
        [SerializeField] private GameContext context;

        public GamePhase Phase { get; private set; } = GamePhase.Day;
        public bool IsDay => Phase == GamePhase.Day;
        /// <summary>Index of the next (or, at night, the current) wave, zero-based.</summary>
        public int WaveIndex { get; private set; }
        public int WaveCount => spawner.Config.waves.Count;
        public bool HasNextWave => WaveIndex < WaveCount;
        public WaveSpawner Spawner => spawner;
        /// <summary>A wave can start: it is day, waves remain and the pantry is built.</summary>
        public bool CanStartWave => IsDay && HasNextWave && (context == null || context.Base != null);

        public event Action<GamePhase> PhaseChanged;
        public event Action AllWavesCompleted;

        private void OnEnable() => spawner.WaveCleared += OnWaveCleared;
        private void OnDisable() => spawner.WaveCleared -= OnWaveCleared;

        public bool TryStartWave()
        {
            if (!CanStartWave) return false;
            SetPhase(GamePhase.Night);
            spawner.StartWave(spawner.Config.waves[WaveIndex]);
            return true;
        }

        private void OnWaveCleared()
        {
            if (Phase != GamePhase.Night) return;
            WaveIndex++;
            SetPhase(GamePhase.Day);
            if (!HasNextWave) AllWavesCompleted?.Invoke();
        }

        private void SetPhase(GamePhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
