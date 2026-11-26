using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SurvivalGame.Loading
{
    /// <summary>
    /// Loading screen: the game scene loads in the background, the bar fills over a set time
    /// (with an uneven pace, like a real load), then the scene is activated.
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        [Tooltip("First launch: the intro story, then the game")]
        [SerializeField] private string firstLaunchScene = "Intro";
        [Tooltip("Every next launch: the menu")]
        [SerializeField] private string sceneName = "Menu";
        [SerializeField, Min(0.5f)] private float duration = 5f;
        [SerializeField] private Slider bar;
        [SerializeField] private TMP_Text label;
        [Tooltip("Fill unevenness: 0 - smooth, 1 - in jerks")]
        [SerializeField, Range(0f, 1f)] private float unevenness = 0.6f;

        private IEnumerator Start()
        {
            bar.interactable = false;
            bar.minValue = 0f;
            bar.maxValue = 1f;
            bar.value = 0f;

            string target = SurvivalGame.Meta.MetaProgress.IntroSeen ? sceneName : firstLaunchScene;
            AsyncOperation load = SceneManager.LoadSceneAsync(target);
            load.allowSceneActivation = false;

            float seed = Random.Range(0f, 100f);
            float time = 0f;
            int shown = -1;
            while (time < duration)
            {
                time += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(time / duration);
                // Uneven but monotonic progress: a mix of linear and noise-driven "steps".
                float steps = Mathf.Clamp01(t + (Mathf.PerlinNoise(seed, t * 4f) - 0.5f) * 0.25f * unevenness);
                float progress = Mathf.Max(bar.value, Mathf.Min(steps, load.progress / 0.9f, 1f) * 0.98f);
                if (t >= 1f) progress = 1f;
                bar.value = progress;

                int percent = Mathf.RoundToInt(progress * 100f);
                if (label != null && percent != shown)
                {
                    shown = percent;
                    label.SetText("Loading... {0}%", percent);
                }
                yield return null;
            }

            bar.value = 1f;
            while (load.progress < 0.9f) yield return null;
            load.allowSceneActivation = true;
        }
    }
}
