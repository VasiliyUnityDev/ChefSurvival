using SurvivalGame.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>Experience bar and level.</summary>
    public class ExperienceView : MonoBehaviour
    {
        [SerializeField] private Experience experience;
        [SerializeField] private Image fill;
        [SerializeField] private TMP_Text levelLabel;
        [Tooltip("For a stretchable fill: the width fraction at minimal experience, so the rounded ends do not squash")]
        [SerializeField, Range(0f, 0.2f)] private float minWidth = 0.04f;

        private void OnEnable()
        {
            experience.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => experience.Changed -= Refresh;

        private void Refresh()
        {
            float amount = experience.IsMax ? 1f : experience.Required > 0 ? (float)experience.Xp / experience.Required : 0f;
            if (fill.type == Image.Type.Filled) fill.fillAmount = amount;
            else
            {
                // Stretchable fill with rounded ends: change the width instead of cropping the sprite.
                var rect = fill.rectTransform;
                rect.anchorMax = new Vector2(Mathf.Lerp(minWidth, 1f, amount), rect.anchorMax.y);
                fill.enabled = amount > 0f;
            }
            levelLabel.text = experience.IsMax ? "Max" : $"Lv.{experience.Level}";
        }
    }
}
