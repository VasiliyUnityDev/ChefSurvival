using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Base skill on the chef: level, owner reference, hooks for learning and levelling up.</summary>
    public abstract class SkillBase : MonoBehaviour
    {
        public SkillDefinition Definition { get; private set; }
        public int Level { get; private set; }
        public bool IsMaxed => Level >= Definition.MaxLevel;
        protected SkillHost Host { get; private set; }

        public void Init(SkillDefinition definition, SkillHost host)
        {
            Definition = definition;
            Host = host;
            Level = 1;
            OnLearned();
        }

        public void LevelUp()
        {
            if (IsMaxed) return;
            Level++;
            OnLevelChanged();
        }

        /// <summary>Skills work only in battle: during the day the host disables them (no Update).</summary>
        public void SetActive(bool active)
        {
            if (enabled == active) return;
            enabled = active;
            OnActiveChanged(active);
        }

        protected virtual void OnLearned() { }
        protected virtual void OnActiveChanged(bool active) { }
        protected virtual void OnLevelChanged() { }

        protected static float At(float[] values, int level) =>
            values == null || values.Length == 0 ? 0f : values[Mathf.Clamp(level - 1, 0, values.Length - 1)];
    }

    /// <summary>Skill with a typed config and convenient access to the current level values.</summary>
    public abstract class Skill<TDefinition> : SkillBase where TDefinition : SkillDefinition
    {
        protected TDefinition Config => (TDefinition)Definition;
        protected float Value(float[] values) => At(values, Level);
    }
}
