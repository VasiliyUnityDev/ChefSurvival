using SurvivalGame.Economy;
using UnityEngine;

namespace SurvivalGame.Audio
{
    /// <summary>
    /// Coin pickup sound. Coins often come in a stream - each next one in a quick row sounds a bit higher
    /// (a rising "ding-ding-ding"), and too frequent pickups are merged so the sound does not turn into noise.
    /// </summary>
    public class CoinCollectSound : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.6f;
        [Tooltip("Minimum gap between two sounds, s")]
        [SerializeField, Min(0f)] private float minInterval = 0.05f;
        [Tooltip("Pickups closer than this keep raising the pitch, s")]
        [SerializeField, Min(0f)] private float comboWindow = 0.35f;
        [SerializeField] private float basePitch = 1f;
        [SerializeField] private float pitchStep = 0.04f;
        [SerializeField] private float maxPitch = 1.5f;

        private AudioSource source;
        private float lastPlay = -10f;
        private float pitch;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            pitch = basePitch;
        }

        private void OnEnable() => CoinPickup.AnyCollected += OnCollected;
        private void OnDisable() => CoinPickup.AnyCollected -= OnCollected;

        private void OnCollected(CoinPickup _)
        {
            if (clip == null || !SoundSettings.SoundOn) return;
            float now = Time.unscaledTime;
            if (now - lastPlay < minInterval) return;
            pitch = now - lastPlay < comboWindow ? Mathf.Min(maxPitch, pitch + pitchStep) : basePitch;
            lastPlay = now;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }
    }
}
