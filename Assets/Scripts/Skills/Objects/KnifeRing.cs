using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>
    /// Ring of knives around the chef: they spread out from him, spin for a set time, cut everyone on the way and vanish.
    /// One knife hurts the same enemy no more often than hitInterval.
    /// </summary>
    public class KnifeRing : MonoBehaviour
    {
        [SerializeField] private Transform knifePrefab;
        [SerializeField, Min(0f)] private float height = 0.8f;
        [SerializeField, Min(0.1f)] private float hitRadius = 0.8f;
        [Tooltip("How often the same enemy can be damaged by the ring, seconds")]
        [SerializeField, Min(0.05f)] private float hitInterval = 0.35f;
        [Tooltip("Outward knife tilt, degrees")]
        [SerializeField, Range(-90f, 90f)] private float outwardTilt = 25f;
        [SerializeField, Min(0.05f)] private float appearTime = 0.3f;
        [SerializeField, Min(0.05f)] private float vanishTime = 0.25f;

        private readonly List<Transform> knives = new List<Transform>();
        private readonly List<Health> hits = new List<Health>();
        private readonly Dictionary<Health, float> nextHit = new Dictionary<Health, float>();
        private Transform owner;
        private LayerMask mask;
        private float damage;
        private float radius;
        private float speed;
        private float angle;
        private float spread;
        private bool cutting;

        public void Launch(Transform owner, int count, float damage, float radius, float duration, float speed, LayerMask mask)
        {
            this.owner = owner;
            this.damage = damage;
            this.radius = radius;
            this.speed = speed;
            this.mask = mask;
            angle = Random.Range(0f, 360f);

            for (int i = 0; i < count; i++)
            {
                var knife = Instantiate(knifePrefab, transform);
                knife.localScale = Vector3.zero;
                knives.Add(knife);
            }
            Place();

            cutting = true;
            var sequence = DOTween.Sequence().SetLink(gameObject)
                .Append(DOTween.To(() => spread, s => spread = s, 1f, appearTime).SetEase(Ease.OutBack));
            foreach (var knife in knives)
                sequence.Join(knife.DOScale(knifePrefab.localScale, appearTime).SetEase(Ease.OutBack));
            sequence.AppendInterval(duration)
                .AppendCallback(() => cutting = false)
                .Append(DOTween.To(() => spread, s => spread = s, 1.25f, vanishTime).SetEase(Ease.InQuad));
            foreach (var knife in knives)
                sequence.Join(knife.DOScale(0f, vanishTime).SetEase(Ease.InBack));
            sequence.OnComplete(() => Destroy(gameObject));
        }

        private void LateUpdate()
        {
            if (owner == null)
            {
                Destroy(gameObject);
                return;
            }
            angle += speed * Time.deltaTime;
            Place();
            if (cutting) Cut();
        }

        private void Place()
        {
            transform.position = owner.position + Vector3.up * height;
            for (int i = 0; i < knives.Count; i++)
            {
                float a = (angle + 360f * i / knives.Count) * Mathf.Deg2Rad;
                var outward = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                var tangent = new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a));
                knives[i].position = transform.position + outward * (radius * spread);
                knives[i].rotation = Quaternion.LookRotation(tangent) * Quaternion.Euler(0f, -outwardTilt, 0f);
            }
        }

        private void Cut()
        {
            float now = Time.time;
            foreach (var knife in knives)
            {
                Vector3 point = knife.position;
                point.y = owner.position.y;
                AreaQuery.Living(point, hitRadius, mask, hits);
                foreach (var health in hits)
                {
                    if (nextHit.TryGetValue(health, out float next) && now < next) continue;
                    nextHit[health] = now + hitInterval;
                    health.TakeDamage(damage, DamageSource.Skill);
                }
            }
        }
    }
}
