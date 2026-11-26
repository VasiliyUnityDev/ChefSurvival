using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Player;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>
    /// Shot sound. Sounds come from the shooting settings (the shotgun and turrets have their own).
    /// Audibility by the distance to the chef: own shots always, turrets only when the chef is near.
    /// </summary>
    [RequireComponent(typeof(AutoShooter))]
    public class ShotSound : MonoBehaviour
    {
        [Tooltip("Beyond this distance from the chef the shot is not heard. 0 - always audible (chef's weapon)")]
        [SerializeField, Min(0f)] private float hearRadius;
        [Tooltip("Full volume up to this distance, then it fades out smoothly")]
        [SerializeField, Min(0f)] private float fullVolumeRadius = 3f;
        [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);
        [Tooltip("No more than one sound per this time (at a high fire rate)")]
        [SerializeField, Min(0f)] private float minInterval = 0.04f;

        private AutoShooter shooter;
        private OffhandWeapon offhand;
        private AudioSource source;
        private GameContext context;
        private float lastPlay = -1f;

        private void Awake()
        {
            shooter = GetComponent<AutoShooter>();
            offhand = GetComponent<OffhandWeapon>();
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            if (hearRadius > 0f) context = FindObjectOfType<GameContext>();
        }

        private void OnEnable()
        {
            shooter.Fired += OnFired;
            if (offhand != null) offhand.Fired += Play;
        }

        private void OnDisable()
        {
            shooter.Fired -= OnFired;
            if (offhand != null) offhand.Fired -= Play;
        }

        private void OnFired(Health target, Vector3 direction) => Play();

        private void Play()
        {
            var config = shooter.Config;
            if (!SurvivalGame.Audio.SoundSettings.SoundOn) return;
            if (config == null || config.shotSounds == null || config.shotSounds.Length == 0) return;
            if (Time.time - lastPlay < minInterval) return;

            float volume = config.shotVolume * Audibility();
            if (volume <= 0.01f) return;

            lastPlay = Time.time;
            source.pitch = Random.Range(pitchRange.x, pitchRange.y);
            source.PlayOneShot(config.shotSounds[Random.Range(0, config.shotSounds.Length)], volume);
        }

        private float Audibility()
        {
            if (hearRadius <= 0f) return 1f;
            if (context == null || context.Player == null) return 0f;
            Vector3 delta = context.Player.Position - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance >= hearRadius) return 0f;
            if (distance <= fullVolumeRadius) return 1f;
            float t = (distance - fullVolumeRadius) / Mathf.Max(0.01f, hearRadius - fullVolumeRadius);
            return 1f - t * t;
        }
    }
}
