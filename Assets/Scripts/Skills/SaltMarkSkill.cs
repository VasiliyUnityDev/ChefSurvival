using SurvivalGame.Combat;
using SurvivalGame.Enemies;

namespace SurvivalGame.Skills
{
    /// <summary>Salt on the tail: whoever the chef hits takes more damage from turrets and skills. The chef "guides" the defence.</summary>
    public class SaltMarkSkill : Skill<SaltMarkDefinition>
    {
        protected override void OnLearned() => Health.AnyDamaged += OnAnyDamaged;

        private void OnDestroy() => Health.AnyDamaged -= OnAnyDamaged;

        private void OnAnyDamaged(Health target, float amount, DamageSource source)
        {
            if (source != DamageSource.Player || !target.IsAlive || !target.TryGetComponent(out EnemyBase _)) return;
            if (!target.TryGetComponent(out SaltMarkStatus mark)) mark = target.gameObject.AddComponent<SaltMarkStatus>();
            mark.Apply(Value(Config.bonusDamage), Value(Config.duration), Config.markPrefab);
        }
    }
}
