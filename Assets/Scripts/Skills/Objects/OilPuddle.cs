using SurvivalGame.Combat;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Ground zone: each tick slows and hurts enemies inside, shrinks at the end of its life.</summary>
    public class OilPuddle : MonoBehaviour
    {
        private const float TickInterval = 0.25f;
        private const float AppearTime = 0.18f;
        private static readonly Collider[] Buffer = new Collider[64];
        private static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");

        [Tooltip("Splat on the ground (a quad with an atlas of variants)")]
        [SerializeField] private Renderer splat;
        [Tooltip("Splat atlas: columns x rows")]
        [SerializeField] private Vector2Int atlasGrid = new Vector2Int(2, 2);
        [Tooltip("Oil bubbles")]
        [SerializeField] private ParticleSystem bubbles;
        [Tooltip("The splat is a bit bigger than the damage zone - drops along the edge")]
        [SerializeField, Min(0.5f)] private float visualScale = 1.25f;

        private float radius;
        private float damagePerSecond;
        private float slow;
        private float lifeLeft;
        private float tickTimer;
        private LayerMask mask;
        private Vector3 fullScale;
        private float age;

        public void Init(float zoneRadius, float dps, float slowAmount, float lifetime, LayerMask enemyMask)
        {
            radius = zoneRadius;
            damagePerSecond = dps;
            slow = slowAmount;
            lifeLeft = lifetime;
            mask = enemyMask;
            fullScale = new Vector3(radius * 2f * visualScale, radius * 2f * visualScale, 1f);
            SetupLook();
        }

        /// <summary>Random splat from the atlas, rotation and bubbles sized to the zone.</summary>
        private void SetupLook()
        {
            if (splat != null)
            {
                Transform t = splat.transform;
                t.localRotation = Quaternion.Euler(90f, Random.Range(0f, 360f), 0f);
                t.localScale = fullScale * 0.6f;
                int cell = Random.Range(0, atlasGrid.x * atlasGrid.y);
                var block = new MaterialPropertyBlock();
                float w = 1f / atlasGrid.x, h = 1f / atlasGrid.y;
                block.SetVector(BaseMapST, new Vector4(w, h, (cell % atlasGrid.x) * w, (cell / atlasGrid.x) * h));
                splat.SetPropertyBlock(block);
            }
            if (bubbles != null)
            {
                var shape = bubbles.shape;
                shape.radius = radius * 0.8f;
                var main = bubbles.main;
                main.duration = Mathf.Max(0.1f, lifeLeft - 0.6f);
                bubbles.Play();
            }
        }

        private void Update()
        {
            age += Time.deltaTime;
            lifeLeft -= Time.deltaTime;
            if (lifeLeft <= 0f) { Destroy(gameObject); return; }

            // Spreads out on appearing and shrinks at the end.
            float grow = Mathf.Clamp01(age / AppearTime);
            float shrink = Mathf.Clamp01(lifeLeft * 2f);
            float k = Mathf.Lerp(0.6f, 1f, 1f - (1f - grow) * (1f - grow)) * shrink;
            if (splat != null) splat.transform.localScale = fullScale * k;
            if (lifeLeft < 0.6f && bubbles != null && bubbles.isEmitting) bubbles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            tickTimer -= Time.deltaTime;
            if (tickTimer > 0f) return;
            tickTimer = TickInterval;
            Tick();
        }

        private void Tick()
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, Buffer, mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var enemy = Buffer[i].GetComponentInParent<EnemyBase>();
                if (enemy == null) continue;
                enemy.ApplySlow(slow, TickInterval + 0.1f);
                if (enemy.TryGetComponent(out Health health)) health.TakeDamage(damagePerSecond * TickInterval, DamageSource.Skill, DamageKind.Oil);
            }
        }
    }
}
