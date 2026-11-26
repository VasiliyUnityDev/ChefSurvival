using SurvivalGame.Combat;
using SurvivalGame.Data;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>Shows damage numbers over enemies via DamageNumbersPro (with its pool). Colour depends on source and hit kind: crit is red and bigger, oil is yellow.</summary>
    public class DamageNumberSpawner : MonoBehaviour
    {
        [SerializeField] private FeedbackConfig config;

        private void Start()
        {
            if (config.damageNumberPrefab != null) config.damageNumberPrefab.PrewarmPool();
        }

        private void OnEnable() => Health.AnyHit += OnAnyHit;
        private void OnDisable() => Health.AnyHit -= OnAnyHit;

        private void OnAnyHit(Health target, float amount, DamageSource source, DamageKind kind)
        {
            if (config.damageNumberPrefab == null || source == DamageSource.Enemy) return;
            if (!target.TryGetComponent(out EnemyBase _)) return;

            Vector2 spread = Random.insideUnitCircle * config.numberSpread;
            Vector3 position = TopOf(target) + new Vector3(spread.x, config.numberHeight, spread.y);
            var number = config.damageNumberPrefab.Spawn(position, Mathf.Max(1f, Mathf.Round(amount)));
            number.SetColor(config.ColorFor(source, kind));
            if (kind == DamageKind.Critical) number.SetScale(config.critScale);
        }

        private static Vector3 TopOf(Health target)
        {
            Vector3 position = target.transform.position;
            if (target.TryGetComponent(out Collider collider)) position.y = collider.bounds.max.y;
            return position;
        }
    }
}
