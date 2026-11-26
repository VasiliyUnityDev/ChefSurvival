using System;
using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace SurvivalGame.Visuals
{
    /// <summary>
    /// Day and night change: light, environment, background, fog and the night post effect blend smoothly on phase change.
    /// The recalculation runs only during a transition - the rest of the time the script does nothing.
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        [SerializeField] private DayNightConfig config;
        [SerializeField] private WaveController waves;
        [SerializeField] private Light sun;
        [SerializeField] private Camera worldCamera;
        [Tooltip("Global Volume with the night post effect (darkening, blue tint, vignette). Its weight = night")]
        [SerializeField] private Volume nightVolume;

        private float night;

        /// <summary>0 - day, 1 - night; values in between during the transition.</summary>
        public float Night => night;
        public event Action<float> NightChanged;
        private Tween tween;

        private void Awake()
        {
            if (worldCamera == null) worldCamera = Camera.main;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.fog = config.fog;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = config.fogStart;
            RenderSettings.fogEndDistance = config.fogEnd;
            if (worldCamera != null) worldCamera.clearFlags = CameraClearFlags.SolidColor;
            Apply(waves != null && !waves.IsDay ? 1f : 0f);
        }

        private void OnEnable()
        {
            if (waves != null) waves.PhaseChanged += OnPhaseChanged;
        }

        private void OnDisable()
        {
            if (waves != null) waves.PhaseChanged -= OnPhaseChanged;
            tween?.Kill();
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            bool toNight = phase == GamePhase.Night;
            tween?.Kill();
            tween = DOTween.To(() => night, Apply, toNight ? 1f : 0f, toNight ? config.toNightDuration : config.toDayDuration)
                .SetEase(Ease.InOutSine)
                .SetLink(gameObject);
        }

        private void Apply(float t)
        {
            night = t;
            DayNightConfig.Look a = config.day, b = config.night;

            if (sun != null)
            {
                sun.color = Color.Lerp(a.lightColor, b.lightColor, t);
                sun.intensity = Mathf.Lerp(a.lightIntensity, b.lightIntensity, t);
                sun.shadowStrength = Mathf.Lerp(a.shadowStrength, b.shadowStrength, t);
                sun.transform.rotation = Quaternion.Slerp(Quaternion.Euler(a.lightRotation), Quaternion.Euler(b.lightRotation), t);
            }

            RenderSettings.ambientSkyColor = Color.Lerp(a.ambientSky, b.ambientSky, t);
            RenderSettings.ambientEquatorColor = Color.Lerp(a.ambientEquator, b.ambientEquator, t);
            RenderSettings.ambientGroundColor = Color.Lerp(a.ambientGround, b.ambientGround, t);

            Color horizon = Color.Lerp(a.horizon, b.horizon, t);
            RenderSettings.fogColor = horizon;
            if (worldCamera != null) worldCamera.backgroundColor = horizon;
            if (nightVolume != null) nightVolume.weight = t;
            NightChanged?.Invoke(t);
        }
    }
}
