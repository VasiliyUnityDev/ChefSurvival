using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>
    /// Skill definition: name, level texts, drop weight.
    /// Each subclass stores its own per-level numbers and knows which skill component to add to the chef.
    /// </summary>
    public abstract class SkillDefinition : ScriptableObject
    {
        [SerializeField] private string displayName = "Skill";
        [SerializeField, TextArea] private string summary;
        [Tooltip("Description of each level. Array length = maximum level")]
        [SerializeField, TextArea] private string[] levelDescriptions = { "" };
        [SerializeField] private Color color = Color.white;
        [Tooltip("Icon for the card. If empty - the first letter of the name in a circle")]
        [SerializeField] private Sprite icon;
        [Tooltip("The higher, the more often the skill is offered")]
        [SerializeField, Min(0.01f)] private float weight = 1f;
        [Tooltip("Rival skills: offered together as a choice, after one is picked the others are no longer offered")]
        [SerializeField] private SkillDefinition[] rivals;

        public string DisplayName => displayName;
        public string Summary => summary;
        public Color Color => color;
        public Sprite Icon => icon;
        public float Weight => weight;
        public IReadOnlyList<SkillDefinition> Rivals => rivals ?? System.Array.Empty<SkillDefinition>();

        /// <summary>Skills are rivals - the link works both ways.</summary>
        public bool IsRival(SkillDefinition other)
        {
            if (other == null || other == this) return false;
            if (rivals != null && System.Array.IndexOf(rivals, other) >= 0) return true;
            return other.rivals != null && System.Array.IndexOf(other.rivals, this) >= 0;
        }

        public int MaxLevel => Mathf.Max(1, levelDescriptions != null ? levelDescriptions.Length : 1);

        public string DescriptionFor(int level)
        {
            if (levelDescriptions == null || levelDescriptions.Length == 0) return summary;
            return levelDescriptions[Mathf.Clamp(level - 1, 0, levelDescriptions.Length - 1)];
        }

        public abstract SkillBase CreateSkill(GameObject owner);
    }

    /// <summary>Typed definition: creates the required skill component itself.</summary>
    public abstract class SkillDefinition<TSkill> : SkillDefinition where TSkill : SkillBase
    {
        public override SkillBase CreateSkill(GameObject owner) => owner.AddComponent<TSkill>();
    }
}
