using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Background music: calm during the day, battle at night, and how they replace each other.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Music Config", fileName = "MusicConfig")]
    public class MusicConfig : ScriptableObject
    {
        public AudioClip dayClip;
        public AudioClip nightClip;
        [Range(0f, 1f)] public float dayVolume = 0.35f;
        [Range(0f, 1f)] public float nightVolume = 0.45f;
        [Tooltip("Transition to battle: the night music rises, the day music fades")]
        [Min(0f)] public float toNightFade = 1.5f;
        [Tooltip("Return to day after a wave - softer and longer")]
        [Min(0f)] public float toDayFade = 3f;
        [Tooltip("Smooth music fade-in at the level start")]
        [Min(0f)] public float startFade = 2f;
    }
}
