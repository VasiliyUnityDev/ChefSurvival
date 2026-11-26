using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>Skill slots on the right (as in the original): a dark plate with the skill icon and a level badge in the corner.</summary>
    public class SkillSlotsView : MonoBehaviour
    {
        [System.Serializable]
        private class Slot
        {
            public Image background;
            public Image icon;
            public TMP_Text letter;
            public TMP_Text level;
            [Tooltip("Level badge (hidden on an empty slot)")]
            public GameObject levelBadge;
        }

        [SerializeField] private GameContext context;
        [SerializeField] private List<Slot> slots = new List<Slot>();
        [SerializeField] private Color emptyColor = Color.white;

        private SkillHost host;

        private void OnEnable()
        {
            context.PlayerChanged += OnPlayerChanged;
            if (context.Player != null) OnPlayerChanged(context.Player);
            else Refresh();
        }

        private void OnDisable()
        {
            context.PlayerChanged -= OnPlayerChanged;
            if (host != null) host.Changed -= Refresh;
        }

        private void OnPlayerChanged(Targetable player)
        {
            if (host != null) host.Changed -= Refresh;
            host = player != null ? player.GetComponent<SkillHost>() : null;
            if (host != null) host.Changed += Refresh;
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                Slot slot = slots[i];
                SkillBase skill = host != null && i < host.Skills.Count ? host.Skills[i] : null;
                if (skill == null)
                {
                    slot.background.color = emptyColor;
                    slot.icon.enabled = false;
                    slot.letter.text = "";
                    slot.level.text = "";
                    if (slot.levelBadge != null) slot.levelBadge.SetActive(false);
                    continue;
                }
                var def = skill.Definition;
                slot.background.color = Color.white;
                slot.icon.enabled = def.Icon != null;
                slot.icon.sprite = def.Icon;
                slot.letter.text = def.Icon == null && def.DisplayName.Length > 0 ? def.DisplayName.Substring(0, 1) : "";
                slot.letter.color = def.Color;
                slot.level.text = skill.Level.ToString();
                if (slot.levelBadge != null) slot.levelBadge.SetActive(true);
            }
        }
    }
}
