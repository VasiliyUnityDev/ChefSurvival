using SurvivalGame.Meta;
using TMPro;
using UnityEngine;

namespace SurvivalGame.Menu
{
    /// <summary>Menu top bar: chef level and saved coins.</summary>
    public class MenuProfileView : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text coinsLabel;

        private void OnEnable()
        {
            levelLabel.SetText("Lv. {0}", MetaProgress.ChefLevel);
            coinsLabel.SetText("{0}", MetaProgress.Coins);
        }
    }
}
