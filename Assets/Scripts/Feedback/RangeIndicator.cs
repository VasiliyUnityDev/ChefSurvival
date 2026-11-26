using SurvivalGame.Combat;
using SurvivalGame.Core;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>Semi-transparent attack radius circle around the shooter. Adjusts itself if the range changed.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class RangeIndicator : MonoBehaviour
    {
        [SerializeField] private AutoShooter shooter;
        [SerializeField, Range(16, 128)] private int segments = 72;
        [SerializeField] private float height = 0.05f;
        [Tooltip("Stay under the shooter (for a shared hint circle that is not a child)")]
        [SerializeField] private bool followShooter;
        [Tooltip("Hide during the day (the chef's radius matters only in battle)")]
        [SerializeField] private bool hideDuringDay;

        private LineRenderer line;
        private float drawnRadius = -1f;
        private WaveController waves;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = segments;
        }

        /// <summary>Show the radius of another shooter (e.g. the selected turret).</summary>
        public void SetShooter(AutoShooter newShooter)
        {
            shooter = newShooter;
            drawnRadius = -1f;
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (hideDuringDay)
            {
                if (waves == null) waves = FindObjectOfType<WaveController>();
                bool visible = waves == null || !waves.IsDay;
                if (line.enabled != visible) line.enabled = visible;
                if (!visible) return;
            }
            if (followShooter && shooter != null) transform.position = shooter.transform.position;
            float radius = shooter != null ? shooter.Range : 0f;
            if (Mathf.Approximately(radius, drawnRadius)) return;
            drawnRadius = radius;
            Draw(radius);
        }

        private void Draw(float radius)
        {
            Vector3 scale = transform.lossyScale;
            float rx = radius / Mathf.Max(0.0001f, scale.x);
            float rz = radius / Mathf.Max(0.0001f, scale.z);
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * rx, height, Mathf.Sin(angle) * rz));
            }
        }
    }
}
