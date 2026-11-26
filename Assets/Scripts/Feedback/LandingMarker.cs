using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>Projectile landing marker: a ring on the ground with a growing fill - when it is full, the projectile lands.</summary>
    public class LandingMarker : MonoBehaviour
    {
        [SerializeField] private Transform fill;
        [SerializeField, Min(0f)] private float pulseSpeed = 10f;
        [SerializeField, Range(0f, 0.3f)] private float pulseAmount = 0.06f;

        public void SetProgress(float t)
        {
            if (fill != null) fill.localScale = Vector3.one * Mathf.Lerp(0.15f, 1f, t);
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount * t;
            transform.localScale = Vector3.one * baseScale * pulse;
        }

        private float baseScale = 1f;

        /// <summary>Size for the blast radius (diameter in metres).</summary>
        public void SetSize(float diameter)
        {
            baseScale = diameter;
            SetProgress(0f);
        }
    }
}
