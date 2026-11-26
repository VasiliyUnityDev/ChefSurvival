using SurvivalGame.Core;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>
    /// Green blood when an enemy dies, as in the original: droplet spray and a splat on the floor that fades later.
    /// Two shared particle systems for all enemies (Emit only) - no objects created per death.
    /// </summary>
    public class BloodSplatSystem : MonoBehaviour
    {
        [SerializeField] private GameContext context;
        [Tooltip("Droplets: fly up and outwards and fall")]
        [SerializeField] private ParticleSystem droplets;
        [Tooltip("Floor splats: stay and fade out smoothly")]
        [SerializeField] private ParticleSystem stains;
        [SerializeField] private Color color = new Color(0.45f, 0.85f, 0.18f, 1f);
        [SerializeField] private Vector2Int dropletCount = new Vector2Int(8, 13);
        [SerializeField] private Vector2 dropletSpeed = new Vector2(2.5f, 5f);
        [SerializeField] private Vector2 dropletSize = new Vector2(0.12f, 0.26f);
        [SerializeField] private Vector2 stainSize = new Vector2(1.1f, 1.6f);
        [SerializeField, Min(0.1f)] private float stainLifetime = 4f;

        private void OnEnable() => context.EnemyKilled += OnEnemyKilled;
        private void OnDisable() => context.EnemyKilled -= OnEnemyKilled;

        private void OnEnemyKilled(EnemyBase enemy)
        {
            Vector3 position = enemy.transform.position;
            float scale = Mathf.Max(0.5f, enemy.transform.lossyScale.x);
            EmitDroplets(position + Vector3.up * 0.4f * scale, scale);
            EmitStain(position, scale);
        }

        private void EmitDroplets(Vector3 position, float scale)
        {
            var p = new ParticleSystem.EmitParams { applyShapeToPosition = false, startColor = color };
            int count = Random.Range(dropletCount.x, dropletCount.y + 1);
            for (int i = 0; i < count; i++)
            {
                Vector2 flat = Random.insideUnitCircle.normalized;
                Vector3 dir = new Vector3(flat.x, Random.Range(0.6f, 1.4f), flat.y).normalized;
                p.position = position;
                p.velocity = dir * Random.Range(dropletSpeed.x, dropletSpeed.y) * Mathf.Sqrt(scale);
                p.startSize = Random.Range(dropletSize.x, dropletSize.y) * scale;
                p.startLifetime = Random.Range(0.35f, 0.6f);
                droplets.Emit(p, 1);
            }
        }

        private void EmitStain(Vector3 position, float scale)
        {
            var p = new ParticleSystem.EmitParams
            {
                applyShapeToPosition = false,
                position = new Vector3(position.x, 0.02f + Random.Range(0f, 0.006f), position.z),
                velocity = Vector3.zero,
                startColor = color,
                startLifetime = stainLifetime,
                startSize = Random.Range(stainSize.x, stainSize.y) * scale,
                rotation3D = new Vector3(90f, Random.Range(0f, 360f), 0f)
            };
            stains.Emit(p, 1);
        }
    }
}
