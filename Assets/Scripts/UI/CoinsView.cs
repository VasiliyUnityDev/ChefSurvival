using SurvivalGame.Economy;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Gold counter.</summary>
    public class CoinsView : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private TMP_Text label;

        private void OnEnable()
        {
            wallet.Changed += Refresh;
            Refresh(wallet.Coins);
        }

        private void Start() => Refresh(wallet.Coins);

        private void OnDisable() => wallet.Changed -= Refresh;

        private void Refresh(int coins) => label.text = coins.ToString();
    }
}
