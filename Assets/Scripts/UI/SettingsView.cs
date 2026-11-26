using System;
using SurvivalGame.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>Settings window: music and sound switches, back button.</summary>
    public class SettingsView : MonoBehaviour
    {
        [SerializeField] private ToggleSwitch music;
        [SerializeField] private ToggleSwitch sound;
        [SerializeField] private Button backButton;

        public event Action Closed;

        private void Awake()
        {
            music.Toggled += on => SoundSettings.MusicOn = on;
            sound.Toggled += on => SoundSettings.SoundOn = on;
            backButton.onClick.AddListener(() => Closed?.Invoke());
        }

        private void OnEnable()
        {
            music.SetValue(SoundSettings.MusicOn, false);
            sound.SetValue(SoundSettings.SoundOn, false);
        }
    }
}
