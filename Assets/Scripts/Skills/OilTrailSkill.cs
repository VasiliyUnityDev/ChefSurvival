using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Oil trail: the chef spills oil while running, it slows and hurts enemies. A reward for moving.</summary>
    public class OilTrailSkill : Skill<OilTrailDefinition>
    {
        private Vector3 lastDrop;
        private float travelled;

        protected override void OnLearned() => lastDrop = transform.position;

        protected override void OnActiveChanged(bool active)
        {
            lastDrop = transform.position;
            travelled = 0f;
        }

        private void Update()
        {
            Vector3 position = transform.position;
            Vector3 delta = position - lastDrop;
            delta.y = 0f;
            travelled += delta.magnitude;
            lastDrop = position;

            if (travelled < Value(Config.dropDistance)) return;
            travelled = 0f;
            Drop(position);
        }

        private void Drop(Vector3 position)
        {
            position.y = 0.02f;
            var oilPuddle = Instantiate(Config.prefab, position, Quaternion.identity, Host.Context.EffectsRoot);
            oilPuddle.Init(Value(Config.radius), Value(Config.damagePerSecond), Value(Config.slow), Value(Config.lifetime), Host.EnemyMask);
        }
    }
}
