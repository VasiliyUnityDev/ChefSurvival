using System;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Day and night lighting. A smooth transition between them when the phase changes.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Day Night Config", fileName = "DayNightConfig")]
    public class DayNightConfig : ScriptableObject
    {
        [Serializable]
        public class Look
        {
            [Header("Sun / moon")]
            public Color lightColor = Color.white;
            [Min(0f)] public float lightIntensity = 1.5f;
            public Vector3 lightRotation = new Vector3(50f, 330f, 0f);
            [Range(0f, 1f)] public float shadowStrength = 0.7f;

            [Header("Environment")]
            public Color ambientSky = Color.gray;
            public Color ambientEquator = Color.gray;
            public Color ambientGround = Color.black;
            [Tooltip("Camera background and horizon fog colour")]
            public Color horizon = Color.gray;
        }

        public Look day = new Look();
        public Look night = new Look();

        [Header("Transition")]
        [Min(0f)] public float toNightDuration = 1.5f;
        [Min(0f)] public float toDayDuration = 2f;

        [Header("Horizon fog")]
        public bool fog = true;
        [Min(0f)] public float fogStart = 35f;
        [Min(0f)] public float fogEnd = 75f;
    }
}
