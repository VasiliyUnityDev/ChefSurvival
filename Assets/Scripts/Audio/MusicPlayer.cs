using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Audio
{
    /// <summary>
    /// Background music by phase: calm during the day, battle at night. On a phase change the new track
    /// starts from the beginning and smoothly fades over the old one (crossfade of two sources).
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] private MusicConfig config;
        [SerializeField] private WaveController waves;

        private AudioSource day;
        private AudioSource night;

        private void Awake()
        {
            day = CreateSource("Day", config.dayClip);
            night = CreateSource("Night", config.nightClip);
        }

        private void OnEnable()
        {
            waves.PhaseChanged += OnPhaseChanged;
            SoundSettings.Changed += ApplyMute;
            ApplyMute();
        }

        private void OnDisable()
        {
            waves.PhaseChanged -= OnPhaseChanged;
            SoundSettings.Changed -= ApplyMute;
        }

        private void ApplyMute()
        {
            bool mute = !SoundSettings.MusicOn;
            day.mute = mute;
            night.mute = mute;
        }

        private void Start()
        {
            bool isNight = !waves.IsDay;
            Play(isNight ? night : day, isNight ? config.nightVolume : config.dayVolume, config.startFade);
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            bool toNight = phase == GamePhase.Night;
            float fade = toNight ? config.toNightFade : config.toDayFade;
            Play(toNight ? night : day, toNight ? config.nightVolume : config.dayVolume, fade);
            Stop(toNight ? day : night, fade);
        }

        private AudioSource CreateSource(string sourceName, AudioClip clip)
        {
            var source = new GameObject("Music_" + sourceName).AddComponent<AudioSource>();
            source.transform.SetParent(transform, false);
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.priority = 0;
            source.volume = 0f;
            source.ignoreListenerPause = true;
            return source;
        }

        private void Play(AudioSource source, float volume, float fade)
        {
            if (source.clip == null) return;
            source.DOKill();
            if (!source.isPlaying || source.volume < 0.01f)
            {
                source.volume = 0f;
                source.time = 0f;
                source.Play();
            }
            // Unscaled time: pause must not freeze the transition.
            DOTween.To(() => source.volume, v => source.volume = v, volume, fade).SetTarget(source).SetUpdate(true).SetLink(source.gameObject);
        }

        private static void Stop(AudioSource source, float fade)
        {
            if (!source.isPlaying) return;
            source.DOKill();
            DOTween.To(() => source.volume, v => source.volume = v, 0f, fade).SetTarget(source).SetUpdate(true).SetLink(source.gameObject).OnComplete(source.Stop);
        }
    }
}
