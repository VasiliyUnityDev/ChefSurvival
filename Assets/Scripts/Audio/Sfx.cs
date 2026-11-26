using UnityEngine;

namespace SurvivalGame.Audio
{
    /// <summary>
    /// 2D sound effects without their own AudioSource: one shared source that lives between scenes.
    /// Respects the "Sound" setting and keeps playing during pause (UI clicks in the pause menu).
    /// </summary>
    public static class Sfx
    {
        private static AudioSource source;

        public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null || !SoundSettings.SoundOn) return;
            if (source == null)
            {
                var go = new GameObject("Sfx");
                Object.DontDestroyOnLoad(go);
                source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true;
            }
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }
    }
}
