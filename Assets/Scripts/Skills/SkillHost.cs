using System;
using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Player;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Chef skills: learning, levelling up, access to shared systems for skills.</summary>
    public class SkillHost : MonoBehaviour
    {
        private readonly List<SkillBase> skills = new List<SkillBase>();

        public GameContext Context { get; private set; }
        public AutoShooter Shooter { get; private set; }
        public PlayerMovement Movement { get; private set; }
        public IReadOnlyList<SkillBase> Skills => skills;
        public int Count => skills.Count;
        public LayerMask EnemyMask => Context.EnemyMask;

        public event Action Changed;

        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
            Shooter = GetComponent<AutoShooter>();
            Movement = GetComponent<PlayerMovement>();
        }

        public void Init(GameContext context)
        {
            Context = context;
            if (Context.Waves != null) Context.Waves.PhaseChanged += OnPhaseChanged;
            if (health != null) { health.Died += OnHealthChanged; health.Revived += OnHealthChanged; }
        }

        private void OnDestroy()
        {
            if (Context != null && Context.Waves != null) Context.Waves.PhaseChanged -= OnPhaseChanged;
            if (health != null) { health.Died -= OnHealthChanged; health.Revived -= OnHealthChanged; }
        }

        /// <summary>Whether a battle is on: skills are active only at night.</summary>
        public bool InBattle => Context == null || Context.Waves == null || !Context.Waves.IsDay;

        /// <summary>Skills work in battle and while the chef is not down.</summary>
        private bool CanUseSkills => InBattle && (health == null || !health.IsDown);

        private void OnPhaseChanged(GamePhase _) => Refresh();
        private void OnHealthChanged(Health _) => Refresh();

        private void Refresh()
        {
            foreach (var skill in skills) skill.SetActive(CanUseSkills);
        }

        public int LevelOf(SkillDefinition definition)
        {
            var skill = Find(definition);
            return skill != null ? skill.Level : 0;
        }

        public void Learn(SkillDefinition definition)
        {
            var skill = Find(definition);
            if (skill != null)
            {
                skill.LevelUp();
            }
            else
            {
                skill = definition.CreateSkill(gameObject);
                skills.Add(skill);
                skill.Init(definition, this);
                skill.SetActive(CanUseSkills);
            }
            Changed?.Invoke();
        }

        private SkillBase Find(SkillDefinition definition)
        {
            foreach (var skill in skills)
                if (skill.Definition == definition) return skill;
            return null;
        }
    }
}
