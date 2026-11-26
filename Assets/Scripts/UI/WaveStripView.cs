using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// The level's night strip as in the original: nodes with a sword (regular night) and a skull (boss), links in between.
    /// Completed ones fade with a check mark, the current one is highlighted and pulses.
    /// </summary>
    public class WaveStripView : MonoBehaviour
    {
        [SerializeField] private WaveController waves;
        [SerializeField] private RectTransform container;
        [SerializeField] private WaveNodeView nodePrefab;
        [SerializeField] private RectTransform linkPrefab;

        private readonly List<WaveNodeView> nodes = new List<WaveNodeView>();
        private int shownIndex = -1;
        private bool shownNight;

        private void Start()
        {
            var set = waves.Spawner.Config;
            for (int i = 0; i < set.waves.Count; i++)
            {
                if (i > 0) Instantiate(linkPrefab, container);
                var node = Instantiate(nodePrefab, container);
                node.Setup(i + 1, set.waves[i].isBoss);
                nodes.Add(node);
            }
            Refresh();
        }

        private void OnEnable() => waves.PhaseChanged += OnPhaseChanged;
        private void OnDisable() => waves.PhaseChanged -= OnPhaseChanged;

        private void OnPhaseChanged(GamePhase _) => Refresh();

        private void Refresh()
        {
            if (nodes.Count == 0 || (shownIndex == waves.WaveIndex && shownNight == !waves.IsDay)) return;
            shownIndex = waves.WaveIndex;
            shownNight = !waves.IsDay;
            for (int i = 0; i < nodes.Count; i++)
            {
                var state = i < waves.WaveIndex ? WaveNodeView.State.Done
                    : i == waves.WaveIndex ? (waves.IsDay ? WaveNodeView.State.Next : WaveNodeView.State.Current)
                    : WaveNodeView.State.Future;
                nodes[i].SetState(state);
            }
        }
    }
}
