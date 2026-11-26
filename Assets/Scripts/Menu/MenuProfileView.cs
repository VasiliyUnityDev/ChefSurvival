using SurvivalGame.Meta;
using TMPro;
using UnityEngine;

namespace SurvivalGame.Menu
{
    /// <summary>Menu top bar: chef level and dollars (meta currency).</summary>
    public class MenuProfileView : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text dollarsLabel;

        private void OnEnable()
        {
            levelLabel.SetText("Lv. {0}", MetaProgress.ChefLevel);
            dollarsLabel.SetText("{0}", MetaProgress.Dollars);
        }
    }
}
