using SurvivalGame.Core;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>At night: remaining enemy counter (bottom right) and, if set, the enemy spawn timer.</summary>
    public class NightCounterView : MonoBehaviour
    {
        [SerializeField] private WaveController waves;
        [Tooltip("Optional: without a timer only the enemy counter is shown")]
        [SerializeField] private GameObject timerRoot;
        [SerializeField] private TMP_Text timerLabel;
        [SerializeField] private GameObject counterRoot;
        [SerializeField] private TMP_Text counterLabel;

        private int shownTime = -1;
        private int shownCount = -1;

        private void Update()
        {
            bool night = !waves.IsDay;
            if (timerRoot != null && timerRoot.activeSelf != night) timerRoot.SetActive(night);
            if (counterRoot.activeSelf != night) counterRoot.SetActive(night);
            if (!night) return;

            int time = Mathf.CeilToInt(waves.Spawner.SpawnTimeLeft);
            if (timerLabel != null && time != shownTime)
            {
                shownTime = time;
                timerLabel.SetText("{0:00}:{1:00}", time / 60, time % 60);
            }
            int count = waves.Spawner.Remaining;
            if (count != shownCount)
            {
                shownCount = count;
                counterLabel.SetText("{0}", count);
            }
        }
    }
}
