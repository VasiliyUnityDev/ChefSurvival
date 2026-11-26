using System;
using SurvivalGame.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>Building option in the menu: icon, name, price, selection frame.</summary>
    public class BuildOptionView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text priceLabel;
        [SerializeField] private GameObject selectedFrame;

        private BuildingConfig config;
        private Action<BuildingConfig> onClick;

        private void Awake() => button.onClick.AddListener(() => onClick?.Invoke(config));

        public void Bind(BuildingConfig building, int price, bool affordable, bool selected, Color affordableColor, Color expensiveColor, Action<BuildingConfig> clicked)
        {
            config = building;
            onClick = clicked;
            nameLabel.text = building.displayName;
            priceLabel.text = PriceText.Format(price);
            priceLabel.color = affordable ? affordableColor : expensiveColor;
            icon.sprite = building.icon;
            icon.color = building.icon != null ? Color.white : building.color;
            selectedFrame.SetActive(selected);
        }
    }
}
