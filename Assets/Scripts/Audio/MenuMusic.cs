using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Audio
{
    /// <summary>Quiet looping background music for a scene (menu): fades in on start, follows the Music setting.</summary>
    public class MenuMusic : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.25f;
        [SerializeField, Min(0f)] private float fadeIn = 1.5f;

        private AudioSource source;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.priority = 0;
            source.volume = 0f;
            source.ignoreListenerPause = true;
        }

        private void OnEnable()
        {
            SoundSettings.Changed += ApplyMute;
            ApplyMute();
        }

        private void OnDisable() => SoundSettings.Changed -= ApplyMute;

        private void Start()
        {
            if (clip == null) return;
            source.Play();
            DOTween.To(() => source.volume, v => source.volume = v, volume, fadeIn).SetUpdate(true).SetLink(gameObject);
        }

        private void ApplyMute() => source.mute = !SoundSettings.MusicOn;
    }
}
