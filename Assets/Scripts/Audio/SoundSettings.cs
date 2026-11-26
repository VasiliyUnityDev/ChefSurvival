using System;
using UnityEngine;

namespace SurvivalGame.Audio
{
    /// <summary>Player audio settings (music / sounds on-off), saved in PlayerPrefs.</summary>
    public static class SoundSettings
    {
        private const string MusicKey = "settings.music";
        private const string SoundKey = "settings.sound";

        public static bool MusicOn
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
            set => Set(MusicKey, value);
        }

        public static bool SoundOn
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
            set => Set(SoundKey, value);
        }

        public static event Action Changed;

        private static void Set(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
