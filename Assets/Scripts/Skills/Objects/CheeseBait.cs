using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Combat;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>
    /// Cheese with dynamite: lands at a point, lures rats, blinks faster and faster and explodes in an area.
    /// </summary>
    [RequireComponent(typeof(Lure))]
    public class CheeseBait : MonoBehaviour
    {
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [Header("Look")]
        [SerializeField] private Transform model;
        [SerializeField] private Renderer[] flashRenderers;
        [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.15f);
        [SerializeField, Min(0f)] private float flashIntensity = 2.2f;
        [Tooltip("Circle on the ground showing the blast radius")]
        [SerializeField] private Renderer radiusRing;
        [Tooltip("Spark on the fuse, jitters")]
        [SerializeField] private Transform spark;

        [Header("Blinking")]
        [Tooltip("Blink interval at the start and before the explosion, seconds")]
        [SerializeField] private Vector2 blinkInterval = new Vector2(0.55f, 0.07f);

        [Header("Explosion")]
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private AudioClip explosionSound;
        [SerializeField, Range(0f, 1f)] private float explosionVolume = 0.8f;
        [SerializeField] private GameObject scorchMark;
        [SerializeField, Min(0f)] private float knockback = 2.4f;

        private readonly List<Health> hits = new List<Health>();
        private MaterialPropertyBlock block;
        private Lure lure;
        private Color ringColor;
        private Vector3 sparkScale;
        private Transform effectsRoot;
        private LayerMask mask;
        private float damage;
        private float radius;
        private float fuse;
        private float timer;
        private float phase;
        private bool armed;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            lure = GetComponent<Lure>();
            lure.enabled = false;
            if (radiusRing != null)
            {
                ringColor = radiusRing.sharedMaterial.GetColor(BaseColor);
                radiusRing.enabled = false;
            }
            if (spark != null) sparkScale = spark.localScale;
        }

        public void Setup(float damage, float radius, float fuse, float lureRadius, LayerMask mask, Transform effectsRoot)
        {
            this.damage = damage;
            this.radius = radius;
            this.fuse = fuse;
            this.mask = mask;
            this.effectsRoot = effectsRoot;
            lure.Radius = lureRadius;
            if (radiusRing != null) radiusRing.transform.localScale = new Vector3(radius * 2f, radius * 2f, 1f);
        }

        /// <summary>Arc throw to a point; the fuse lights up after landing.</summary>
        public void Launch(Vector3 landing, float jumpPower, float flightTime)
        {
            transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            var sequence = DOTween.Sequence().SetLink(gameObject)
                .Append(transform.DOJump(landing, jumpPower, 1, flightTime).SetEase(Ease.Linear))
                .Join(transform.DORotate(new Vector3(0f, 360f, 0f), flightTime, RotateMode.WorldAxisAdd))
                .AppendCallback(Arm);
            if (model == null) return;
            // Slap on landing.
            Vector3 scale = model.localScale;
            sequence.Append(model.DOScale(new Vector3(scale.x * 1.25f, scale.y * 0.7f, scale.z * 1.25f), 0.08f))
                .Append(model.DOScale(scale, 0.25f).SetEase(Ease.OutBack));
        }

        private void Arm()
        {
            armed = true;
            lure.enabled = true;
            if (radiusRing != null) radiusRing.enabled = true;
        }

        private void Update()
        {
            if (!armed) return;
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / fuse);

            // Blinking speeds up towards the end of the fuse.
            phase += Time.deltaTime / Mathf.Lerp(blinkInterval.x, blinkInterval.y, progress * progress);
            float flash = Mathf.Repeat(phase, 1f) < 0.5f ? 1f : 0f;
            SetFlash(flash * Mathf.Lerp(0.6f, 1f, progress));

            if (model != null && flash > 0f)
                model.localPosition = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * (0.03f * progress);
            if (spark != null)
                spark.localScale = sparkScale * Random.Range(0.7f, 1.3f);
            if (radiusRing != null)
            {
                Color c = ringColor;
                c.a *= Mathf.Lerp(0.35f, 1f, flash) * Mathf.Lerp(0.6f, 1f, progress);
                block.Clear();
                block.SetColor(BaseColor, c);
                radiusRing.SetPropertyBlock(block);
            }

            if (timer >= fuse) Explode();
        }

        private void SetFlash(float amount)
        {
            if (flashRenderers == null) return;
            block.Clear();
            block.SetColor(EmissionColor, flashColor * (flashIntensity * amount));
            foreach (var r in flashRenderers) r.SetPropertyBlock(block);
        }

        private void Explode()
        {
            Vector3 center = transform.position;
            AreaQuery.Living(center, radius, mask, hits);
            foreach (var health in hits)
            {
                health.TakeDamage(damage, DamageSource.Skill);
                if (!health.IsAlive || !health.TryGetComponent(out EnemyBase enemy)) continue;
                Vector3 away = enemy.transform.position - center;
                away.y = 0f;
                enemy.Push(away.normalized * knockback);
            }

            SurvivalGame.Audio.Sfx.Play(explosionSound, explosionVolume, Random.Range(0.92f, 1.08f));
            if (explosionEffect != null)
            {
                var fx = Instantiate(explosionEffect, center, Quaternion.identity, effectsRoot);
                fx.transform.localScale = Vector3.one * (radius / 3f);
            }
            if (scorchMark != null)
                Instantiate(scorchMark, center + Vector3.up * 0.015f, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), effectsRoot);
            Destroy(gameObject);
        }
    }
}
