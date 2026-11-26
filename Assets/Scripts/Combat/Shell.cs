using System.Collections.Generic;
using SurvivalGame.Feedback;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Mortar shell: flies in an arc to a point and deals area damage.</summary>
    public class Shell : Projectile
    {
        [SerializeField, Min(0.1f)] private float splashRadius = 2.2f;
        [SerializeField, Min(0f)] private float arcHeight = 3f;
        [SerializeField] private GameObject impactEffect;
        [Tooltip("Ground mark after the explosion (a juice puddle), disappears by itself")]
        [SerializeField] private GameObject groundMark;
        [Tooltip("The model tumbles in flight")]
        [SerializeField] private Transform spinModel;
        [SerializeField, Min(0f)] private float spinSpeed = 540f;
        [Tooltip("Ground marker at the landing point while the projectile flies (so there is time to step away). Taken from the pool")]
        [SerializeField] private LandingMarker landingMarker;

        private readonly List<Health> hits = new List<Health>();
        private Vector3 start;
        private float duration;
        private float progress;
        private Vector3 spinAxis;
        private LandingMarker marker;

        protected override void OnLaunched()
        {
            start = transform.position;
            progress = 0f;
            Vector3 target = Shot.TargetPoint;
            target.y = 0f;
            duration = Mathf.Max(0.2f, Vector3.Distance(start, target) / Mathf.Max(0.1f, Shot.Speed));
            spinAxis = Vector3.Cross(Vector3.up, Shot.Direction).normalized;
            if (spinAxis.sqrMagnitude < 0.01f) spinAxis = Vector3.right;
            if (spinModel != null) spinModel.rotation = Random.rotation;
            if (landingMarker != null)
            {
                marker = PrefabPool.Spawn(landingMarker, target + Vector3.up * 0.02f, Quaternion.identity, transform.parent);
                marker.SetSize(splashRadius * 2f);
            }
        }

        private void Update()
        {
            progress += Time.deltaTime / duration;
            float t = Mathf.Clamp01(progress);
            Vector3 target = Shot.TargetPoint;
            target.y = 0f;
            Vector3 position = Vector3.Lerp(start, target, t);
            position.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = position;
            if (spinModel != null) spinModel.Rotate(spinAxis, spinSpeed * Time.deltaTime, Space.World);
            if (marker != null) marker.SetProgress(t);
            if (t >= 1f) Explode(target);
        }

        private void Explode(Vector3 point)
        {
            AreaQuery.Living(point, splashRadius, Shot.Mask, hits);
            foreach (var health in hits) health.TakeDamage(Shot.Damage, Shot.Source, Shot.Kind);
            if (impactEffect != null) Instantiate(impactEffect, point, Quaternion.identity, transform.parent);
            if (marker != null)
            {
                PrefabPool.Despawn(marker);
                marker = null;
            }
            if (groundMark != null) Instantiate(groundMark, point + Vector3.up * 0.015f, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform.parent);
            Despawn();
        }
    }
}
