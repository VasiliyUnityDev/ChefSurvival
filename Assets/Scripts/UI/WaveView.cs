using SurvivalGame.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>Wave status and its start button (visible during the day only).</summary>
    public class WaveView : MonoBehaviour
    {
        [SerializeField] private WaveController waves;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Button startButton;

        private void OnEnable()
        {
            waves.PhaseChanged += OnPhaseChanged;
            startButton.onClick.AddListener(OnStartClicked);
            OnPhaseChanged(waves.Phase);
        }

        private void OnDisable()
        {
            waves.PhaseChanged -= OnPhaseChanged;
            startButton.onClick.RemoveListener(OnStartClicked);
        }

        private void OnStartClicked() => waves.TryStartWave();

        private void OnPhaseChanged(GamePhase phase) => RefreshButton();

        private void RefreshButton()
        {
            bool show = waves.CanStartWave;
            if (startButton.gameObject.activeSelf != show) startButton.gameObject.SetActive(show);
        }

        private void Update()
        {
            RefreshButton();
            int total = waves.WaveCount;
            if (waves.IsDay)
                label.text = !waves.CanStartWave && waves.HasNextWave ? "Build the pantry"
                    : waves.HasNextWave ? $"Day · wave {waves.WaveIndex + 1}/{total}" : "All waves cleared!";
            else
                label.text = $"Night · wave {waves.WaveIndex + 1}/{total} · enemies {waves.Spawner.Remaining}";
        }
    }
}
