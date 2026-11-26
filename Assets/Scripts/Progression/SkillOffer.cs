using System.Collections;
using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Data;
using SurvivalGame.Feedback;
using SurvivalGame.Skills;
using SurvivalGame.UI;
using UnityEngine;

namespace SurvivalGame.Progression
{
    /// <summary>
    /// Skill drops: for every new level offers N skills to choose from (by weight).
    /// While there are free slots - new skills and upgrades; slots are full - only upgrades of learned ones.
    /// </summary>
    public class SkillOffer : MonoBehaviour
    {
        [SerializeField] private ProgressionConfig config;
        [SerializeField] private Experience experience;
        [SerializeField] private GameContext context;
        [SerializeField] private GamePause pause;
        [SerializeField] private SkillChoicePanel panel;
        [Tooltip("Level up effect on the chef, played before the skill choice opens")]
        [SerializeField] private LevelUpEffect levelUpEffect;
        [Tooltip("Delay between the level up effect and the skill choice window, seconds")]
        [SerializeField, Min(0f)] private float showDelay = 1.5f;

        private SkillHost host;
        private int pending;
        private bool showing;
        private bool waiting;

        private void OnEnable()
        {
            experience.LeveledUp += OnLeveledUp;
            context.PlayerChanged += OnPlayerChanged;
            panel.Chosen += OnChosen;
        }

        private void OnDisable()
        {
            experience.LeveledUp -= OnLeveledUp;
            context.PlayerChanged -= OnPlayerChanged;
            panel.Chosen -= OnChosen;
        }

        private void OnPlayerChanged(Targetable player) => host = player != null ? player.GetComponent<SkillHost>() : null;

        private void OnLeveledUp(int level)
        {
            pending++;
            if (showing || waiting) return;
            StartCoroutine(CelebrateThenShow());
        }

        /// <summary>Level up effect on the chef first, the skill window after a short delay.</summary>
        private IEnumerator CelebrateThenShow()
        {
            waiting = true;
            if (levelUpEffect != null && context.Player != null) levelUpEffect.Play(context.Player.transform);
            yield return new WaitForSeconds(showDelay);
            waiting = false;
            TryShow();
        }

        private void TryShow()
        {
            if (showing || waiting || pending <= 0 || host == null) return;
            List<SkillDefinition> options = BuildOptions();
            if (options.Count == 0)
            {
                pending = 0;
                return;
            }

            showing = true;
            pause.Request(this);
            panel.Show(options, host.LevelOf);
        }

        private List<SkillDefinition> BuildOptions()
        {
            bool slotsFull = host.Count >= config.maxSkills;
            var pool = new List<SkillDefinition>();
            foreach (var skill in config.skillPool)
            {
                if (skill == null) continue;
                int level = host.LevelOf(skill);
                if (level >= skill.MaxLevel || (slotsFull && level == 0) || HasLearnedRival(skill)) continue;
                pool.Add(skill);
            }

            var result = new List<SkillDefinition>();
            while (result.Count < config.choicesPerLevel && pool.Count > 0)
            {
                int index = PickWeighted(pool);
                var picked = pool[index];
                pool.RemoveAt(index);
                AddWithRivals(picked, pool, result);
            }
            return result;
        }

        private bool HasLearnedRival(SkillDefinition skill)
        {
            foreach (var learned in host.Skills)
                if (skill.IsRival(learned.Definition)) return true;
            return false;
        }

        /// <summary>Rival skills come as a pair - the player picks one of them.</summary>
        private void AddWithRivals(SkillDefinition picked, List<SkillDefinition> pool, List<SkillDefinition> result)
        {
            var group = new List<SkillDefinition> { picked };
            foreach (var other in pool)
                if (picked.IsRival(other)) group.Add(other);

            if (group.Count > 1 && result.Count + group.Count > config.choicesPerLevel)
            {
                // The pair does not fit: free a place by dropping the last regular skill.
                int free = config.choicesPerLevel - group.Count;
                if (free < 0) group.RemoveRange(config.choicesPerLevel, group.Count - config.choicesPerLevel);
                while (result.Count > Mathf.Max(0, free)) result.RemoveAt(result.Count - 1);
            }
            foreach (var skill in group)
            {
                if (result.Count >= config.choicesPerLevel) break;
                result.Add(skill);
                pool.Remove(skill);
            }
        }

        private static int PickWeighted(List<SkillDefinition> pool)
        {
            float total = 0f;
            foreach (var skill in pool) total += skill.Weight;
            float roll = Random.value * total;
            for (int i = 0; i < pool.Count; i++)
            {
                roll -= pool[i].Weight;
                if (roll <= 0f) return i;
            }
            return pool.Count - 1;
        }

        private void OnChosen(SkillDefinition skill)
        {
            host.Learn(skill);
            pending--;
            showing = false;
            panel.Hide();
            pause.Release(this);
            TryShow();
        }
    }
}
