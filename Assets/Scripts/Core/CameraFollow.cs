using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>Top-down camera at an angle, smoothly follows the target. The angle is set by the offset.</summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 20f, -13f);
        [SerializeField, Min(0f)] private float smoothTime = 0.15f;

        private Vector3 velocity;

        /// <summary>Distance-to-target multiplier: above 1 - further, below 1 - closer. The angle does not change.</summary>
        public float Distance { get; set; } = 1f;

        private Vector3 Offset => offset * Distance;

        public void SetTarget(Transform newTarget, bool snap)
        {
            target = newTarget;
            ApplyRotation();
            if (snap && target != null) transform.position = target.position + Offset;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, target.position + Offset, ref velocity, smoothTime);
        }

        private void ApplyRotation()
        {
            if (offset.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(-offset);
        }

        private void OnValidate() => ApplyRotation();
    }
}
