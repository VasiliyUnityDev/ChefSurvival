using DG.Tweening;
using SurvivalGame.Buildings;
using SurvivalGame.Economy;
using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Empty pad: a zone with the building icon and a centred price tag (coin + amount left to pay).
    /// While the player can afford the rest, the zone pulses and its frame blinks.
    /// Built pad and night - everything is hidden.
    /// </summary>
    public class BuildPadView : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private BuildPad pad;
        [Tooltip("Zone root: frame, icon, price tag")]
        [SerializeField] private GameObject root;
        [SerializeField] private Renderer iconRenderer;
        [SerializeField] private TMP_Text priceLabel;
        [SerializeField] private string freeText = "0";

        [Header("Price tag layout")]
        [SerializeField] private RectTransform priceTag;
        [SerializeField] private RectTransform coinIcon;
        [SerializeField] private float tagPadding = 18f;
        [SerializeField] private float coinGap = 6f;

        [Header("Affordable pulse")]
        [SerializeField] private Transform pulseTarget;
        [SerializeField] private Renderer frameRenderer;
        [SerializeField] private Color blinkColor = new Color(1f, 0.85f, 0.3f, 1f);
        [SerializeField] private float pulseScale = 1.08f;
        [SerializeField] private float pulsePeriod = 0.9f;

        private int shownPrice = -1;
        private Wallet wallet;
        private Sequence pulse;
        private MaterialPropertyBlock block;
        private float blink;
        private Vector3 baseScale = Vector3.one;

        private void Awake()
        {
            // Own material instance per pad: the building icon (there are few pads, this is cheap).
            if (iconRenderer != null && pad.Planned != null && pad.Planned.icon != null)
                iconRenderer.material.SetTexture(BaseMap, pad.Planned.icon.texture);
            if (pulseTarget != null) baseScale = pulseTarget.localScale;
        }

        private void OnEnable()
        {
            pad.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            pad.Changed -= Refresh;
            if (wallet != null) wallet.Changed -= OnCoins;
            wallet = null;
            StopPulse();
        }

        private void OnCoins(int _) => Refresh();

        private void Refresh()
        {
            if (wallet == null && pad.Wallet != null)
            {
                wallet = pad.Wallet;
                wallet.Changed += OnCoins;
            }

            bool visible = pad.IsBuildTime && !pad.IsLocked && pad.IsEmpty;
            if (root.activeSelf != visible) root.SetActive(visible);
            if (!visible)
            {
                StopPulse();
                return;
            }

            UpdatePrice();
            bool affordable = wallet != null && pad.CanPay && pad.ToSend > 0 && wallet.CanAfford(pad.ToSend);
            if (affordable) StartPulse();
            else StopPulse();
        }

        private void UpdatePrice()
        {
            int price = pad.Remaining;
            if (price == shownPrice) return;
            bool punch = shownPrice >= 0 && price < shownPrice;
            shownPrice = price;
            if (price == 0 && pad.BuildCost == 0) priceLabel.text = freeText;
            else priceLabel.SetText("{0}", price);
            Layout();
            if (punch)
            {
                priceLabel.transform.DOKill(true);
                priceLabel.transform.DOPunchScale(Vector3.one * 0.25f, 0.15f, 4, 0.5f).SetLink(priceLabel.gameObject);
            }
        }

        /// <summary>Coin + number as one group centred on the tag; the tag width follows the content.</summary>
        private void Layout()
        {
            if (priceTag == null || coinIcon == null) return;
            priceLabel.ForceMeshUpdate();
            float textW = priceLabel.GetRenderedValues(true).x;
            if (float.IsNaN(textW) || textW < 0f) textW = 0f;
            float coinW = coinIcon.sizeDelta.x;
            float content = coinW + coinGap + textW;
            priceTag.sizeDelta = new Vector2(content + tagPadding * 2f, priceTag.sizeDelta.y);
            float left = -content * 0.5f;
            coinIcon.anchoredPosition = new Vector2(left + coinW * 0.5f, coinIcon.anchoredPosition.y);
            var text = priceLabel.rectTransform;
            text.anchoredPosition = new Vector2(left + coinW + coinGap + textW * 0.5f, text.anchoredPosition.y);
        }

        private void StartPulse()
        {
            if (pulse != null || pulseTarget == null) return;
            float half = pulsePeriod * 0.5f;
            pulse = DOTween.Sequence()
                .Append(pulseTarget.DOScale(baseScale * pulseScale, half * 0.4f).SetEase(Ease.OutQuad))
                .Join(DOTween.To(() => blink, SetBlink, 1f, half * 0.4f))
                .Append(pulseTarget.DOScale(baseScale, half * 0.6f).SetEase(Ease.OutBack))
                .Append(DOTween.To(() => blink, SetBlink, 0f, half))
                .SetLoops(-1)
                .SetLink(pulseTarget.gameObject);
        }

        private void StopPulse()
        {
            if (pulse == null) return;
            pulse.Kill();
            pulse = null;
            if (pulseTarget != null) pulseTarget.localScale = baseScale;
            SetBlink(0f);
        }

        private void SetBlink(float value)
        {
            blink = value;
            if (frameRenderer == null) return;
            block ??= new MaterialPropertyBlock();
            frameRenderer.GetPropertyBlock(block);
            block.SetColor(BaseColor, Color.Lerp(Color.white, blinkColor, value) * (1f + value * 0.6f));
            frameRenderer.SetPropertyBlock(block);
        }
    }
}
