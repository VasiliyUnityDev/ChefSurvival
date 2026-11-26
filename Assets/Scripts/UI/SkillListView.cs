using System.Text;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Skills;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>List of learned skills with levels.</summary>
    public class SkillListView : MonoBehaviour
    {
        [SerializeField] private GameContext context;
        [SerializeField] private TMP_Text label;

        private readonly StringBuilder builder = new StringBuilder();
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
            builder.Clear();
            if (host != null)
                foreach (var skill in host.Skills)
                    builder.Append(skill.Definition.DisplayName).Append(' ').Append(skill.Level).Append('/').Append(skill.Definition.MaxLevel).Append('\n');
            label.text = builder.ToString();
        }
    }
}
