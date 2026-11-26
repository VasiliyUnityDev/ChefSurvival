using DG.Tweening;
using SurvivalGame.Buildings;
using SurvivalGame.Combat;
using SurvivalGame.Feedback;
using SurvivalGame.Data;
using SurvivalGame.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Upgrade popup above the built pad the chef is standing on (pantry, food tables, turrets):
    /// name, level, icon, what the next level gives and the Upgrade button with the price,
    /// or the "Max level" plate. Follows the pad on screen.
    /// </summary>
    public class BuildMenu : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] private BuildingSystem buildings;
        [SerializeField] private Wallet wallet;
        [SerializeField] private Camera worldCamera;

        [Header("Layout")]
        [SerializeField] private RectTransform container;
        [SerializeField] private RectTransform panel;
        [SerializeField, Min(0f)] private float worldHeight = 2.6f;
        [SerializeField] private Vector2 screenPadding = new Vector2(20f, 20f);

        [Header("Content")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private Image icon;
        [Tooltip("\"Max level\" plate, shown instead of the button")]
        [SerializeField] private GameObject maxStatus;
        [Tooltip("Panel height with the description and the button / at max level")]
        [SerializeField] private float upgradeHeight = 470f;
        [SerializeField] private float maxHeight = 400f;
        [SerializeField] private Button actionButton;
        [SerializeField] private TMP_Text actionLabel;
        [SerializeField] private TMP_Text priceLabel;
        [Tooltip("Price on the action button when there is enough gold")]
        [SerializeField] private Color affordableColor = Color.white;
        [SerializeField] private Color expensiveColor = new Color(1f, 0.35f, 0.3f);

        [Header("Build radius")]
        [Tooltip("Attack radius circle, shown under the turret while its upgrade is open")]
        [SerializeField] private RangeIndicator rangePreview;

        private Camera uiCamera;
        private BuildPad pad;
        private BuildingConfig selected;

        private void Awake()
        {
            if (worldCamera == null) worldCamera = Camera.main;
            var canvas = container.GetComponentInParent<Canvas>();
            uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            actionButton.onClick.AddListener(OnAction);
            panel.gameObject.SetActive(false);
            if (rangePreview != null) rangePreview.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            buildings.ActivePadChanged += Open;
            wallet.Changed += OnCoinsChanged;
        }

        private void OnDisable()
        {
            buildings.ActivePadChanged -= Open;
            wallet.Changed -= OnCoinsChanged;
            Bind(null);
        }

        private void OnCoinsChanged(int _) => Refresh();

        private void Open(BuildPad newPad)
        {
            Bind(newPad);
            // An empty pad is paid for with coins (BuildPayment), the menu is only for upgrades.
            panel.gameObject.SetActive(pad != null && !pad.IsEmpty);
            if (pad == null || pad.IsEmpty) return;

            selected = pad.IsEmpty ? (pad.Options.Count > 0 ? pad.Options[0] : null) : pad.Built;
            Rebuild();
            Follow();
            panel.DOKill();
            panel.localScale = Vector3.one * 0.8f;
            panel.DOScale(1f, 0.18f).SetEase(Ease.OutBack).SetLink(panel.gameObject);
        }

        private void Bind(BuildPad newPad)
        {
            if (pad != null) pad.Changed -= OnPadChanged;
            pad = newPad;
            if (pad != null) pad.Changed += OnPadChanged;
        }

        private void OnPadChanged()
        {
            if (pad.IsEmpty) { panel.gameObject.SetActive(false); return; }
            if (!panel.gameObject.activeSelf) { Open(pad); return; }
            if (!pad.IsEmpty) selected = pad.Built;
            Rebuild();
        }

        private void Rebuild() => Refresh();

        private void Refresh()
        {
            if (pad == null || selected == null || pad.IsEmpty) return;

            bool maxed = pad.IsMaxed;
            int cost = pad.UpgradeCost;
            bool affordable = wallet.CanAfford(cost);

            title.text = selected.displayName;
            levelLabel.SetText("Lv. {0}", pad.Level);
            icon.sprite = selected.icon;
            icon.enabled = selected.icon != null;

            description.gameObject.SetActive(!maxed);
            if (!maxed) description.text = $"Next: {selected.DescriptionFor(pad.Level + 1)}";
            maxStatus.SetActive(maxed);
            actionButton.gameObject.SetActive(!maxed);
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, maxed ? maxHeight : upgradeHeight);
            if (maxed) return;

            actionLabel.text = "Upgrade";
            priceLabel.SetText("{0}", cost);
            priceLabel.color = affordable ? affordableColor : expensiveColor;
            actionButton.interactable = affordable;
        }

        private void OnAction()
        {
            if (pad == null) return;
            if (!pad.IsEmpty && pad.TryUpgrade())
            {
                icon.transform.DOKill(true);
                icon.transform.DOPunchScale(Vector3.one * 0.25f, 0.35f, 6, 0.5f).SetLink(icon.gameObject);
                levelLabel.transform.DOKill(true);
                levelLabel.transform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 6, 0.5f).SetLink(levelLabel.gameObject);
            }
        }

        private void LateUpdate()
        {
            if (pad != null) Follow();
            UpdateRangePreview();
        }

        private void UpdateRangePreview()
        {
            if (rangePreview == null) return;
            AutoShooter shooter = panel.gameObject.activeSelf && pad != null && pad.Building != null
                ? pad.Building.GetComponent<AutoShooter>() : null;
            bool show = shooter != null;
            if (rangePreview.gameObject.activeSelf == show) return;

            rangePreview.gameObject.SetActive(show);
            if (!show) return;
            Transform ring = rangePreview.transform;
            ring.DOKill();
            ring.localScale = Vector3.one;
            rangePreview.SetShooter(shooter);
            ring.localScale = Vector3.one * 0.6f;
            ring.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetLink(ring.gameObject);
        }

        private void Follow()
        {
            Vector3 screen = worldCamera.WorldToScreenPoint(pad.transform.position + Vector3.up * worldHeight);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screen, uiCamera, out Vector2 local);

            Rect bounds = container.rect;
            Vector2 size = panel.rect.size;
            Vector2 pivot = panel.pivot;
            local.x = Mathf.Clamp(local.x, bounds.xMin + size.x * pivot.x + screenPadding.x, bounds.xMax - size.x * (1f - pivot.x) - screenPadding.x);
            local.y = Mathf.Clamp(local.y, bounds.yMin + size.y * pivot.y + screenPadding.y, bounds.yMax - size.y * (1f - pivot.y) - screenPadding.y);
            panel.anchoredPosition = local;
        }
    }
}
