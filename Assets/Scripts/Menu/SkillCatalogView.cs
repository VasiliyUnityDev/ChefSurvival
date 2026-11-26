using System;
using SurvivalGame.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivalGame.Menu
{
    internal sealed class SkillCatalogView
    {
        private static readonly Color Cream = new Color32(255, 229, 189, 255);
        private static readonly Color Ink = new Color32(74, 42, 34, 255);
        private readonly TMP_FontAsset font;
        private readonly Sprite panelSprite;
        private readonly RectTransform root;
        private readonly RectTransform detail;
        private readonly TextMeshProUGUI detailTitle, detailText;
        private readonly Image detailIcon;
        private readonly ScrollRect detailScroll;

        public SkillCatalogView(RectTransform settingsOverlay, TMP_FontAsset font, Sprite panelSprite,
            Sprite card, Sprite star, SkillDefinition[] skills)
        {
            this.font = font;
            this.panelSprite = panelSprite;
            var parent = (RectTransform)settingsOverlay.parent;
            root = Rect("Skill Catalog", parent, Vector2.zero, Vector2.one, new Vector2(0, 212), Vector2.zero);
            root.SetSiblingIndex(settingsOverlay.GetSiblingIndex());
            Paint(root, null, new Color32(104, 52, 36, 255), true);
            var title = Label("SKILLS", root, 58, Cream);
            Place(title.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(28, -125), new Vector2(-28, -28));

            var gridScroll = Scroll("Catalog Scroll", root, new Vector2(28, 18), new Vector2(-28, -144));
            var grid = gridScroll.content.gameObject.AddComponent<GridLayoutGroup>();
            grid.padding = new RectOffset(0, 0, 6, 18);
            grid.spacing = new Vector2(12, 12);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            float width = Mathf.Max(48, (parent.rect.width - 80) / 3f);
            grid.cellSize = new Vector2(width, width * 2.15f);
            foreach (var skill in skills)
            {
                if (skill == null) continue;
                var tile = Rect(skill.DisplayName, gridScroll.content, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var background = Paint(tile, card, Color.white, true);
                var button = tile.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                button.onClick.AddListener(() => ShowDetails(skill));
                var name = Label(skill.DisplayName, tile, 31, Cream);
                Place(name.rectTransform, new Vector2(.105f, .765f), new Vector2(.895f, .855f), Vector2.zero, Vector2.zero);
                Icon(tile, skill, new Vector2(.175f, .37f), new Vector2(.825f, .745f));
                var marker = Rect("Level Star", tile, new Vector2(.20f, .28f), new Vector2(.33f, .36f), Vector2.zero, Vector2.zero);
                Paint(marker, star, Color.white, false).preserveAspect = true;
                var level = Label($"MAX LV. {skill.MaxLevel}", tile, 21, Cream);
                Place(level.rectTransform, new Vector2(.32f, .28f), new Vector2(.81f, .36f), Vector2.zero, Vector2.zero);
                var desc = Label(string.IsNullOrWhiteSpace(skill.Summary) ? skill.DescriptionFor(1) : skill.Summary, tile, 22, Ink);
                Place(desc.rectTransform, new Vector2(.11f, .11f), new Vector2(.89f, .25f), Vector2.zero, Vector2.zero);
                desc.overflowMode = TextOverflowModes.Ellipsis;
            }

            detail = Rect("Skill Details", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Paint(detail, null, new Color32(24, 16, 22, 213), true);
            var window = Rect("Detail Panel", detail, new Vector2(.06f, .08f), new Vector2(.94f, .92f), Vector2.zero, Vector2.zero);
            Paint(window, panelSprite, panelSprite ? Color.white : new Color32(45, 31, 41, 255), true).type = Image.Type.Sliced;
            detailTitle = Label("", window, 50, Cream);
            Place(detailTitle.rectTransform, new Vector2(.055f, .86f), new Vector2(.945f, .97f), Vector2.zero, Vector2.zero);
            detailIcon = Paint(Rect("Skill Icon", window, new Vector2(.34f, .66f), new Vector2(.66f, .86f), Vector2.zero, Vector2.zero), null, Color.white, false);
            detailIcon.preserveAspect = true;

            detailScroll = Scroll("Description Scroll", window, Vector2.zero, Vector2.zero);
            Place((RectTransform)detailScroll.transform, new Vector2(.07f, .15f), new Vector2(.93f, .63f), Vector2.zero, Vector2.zero);
            var textLayout = detailScroll.content.gameObject.AddComponent<VerticalLayoutGroup>();
            textLayout.childControlWidth = true;
            textLayout.childControlHeight = true;
            textLayout.childForceExpandHeight = false;
            detailText = Label("", detailScroll.content, 33, Cream);
            detailText.alignment = TextAlignmentOptions.TopLeft;
            detailText.enableAutoSizing = false;

            var back = Rect("Back Button", window, new Vector2(.28f, .035f), new Vector2(.72f, .13f), Vector2.zero, Vector2.zero);
            var backButton = back.gameObject.AddComponent<Button>();
            backButton.targetGraphic = Paint(back, panelSprite, panelSprite ? Color.white : new Color32(100, 63, 43, 255), true);
            ((Image)backButton.targetGraphic).type = Image.Type.Sliced;
            backButton.onClick.AddListener(() => detail.gameObject.SetActive(false));
            var backLabel = Label("BACK", back, 36, Cream);
            Place(backLabel.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            detail.gameObject.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            detail.gameObject.SetActive(false);
            root.gameObject.SetActive(visible);
        }

        private void ShowDetails(SkillDefinition skill)
        {
            detailTitle.text = skill.DisplayName;
            detailIcon.sprite = skill.Icon;
            detailIcon.enabled = skill.Icon != null;
            var text = new System.Text.StringBuilder();
            if (!string.IsNullOrWhiteSpace(skill.Summary)) text.AppendLine(skill.Summary).AppendLine();
            for (int i = 1; i <= skill.MaxLevel; i++)
            {
                if (i > 1) text.AppendLine().AppendLine();
                text.Append("LV. ").Append(i).AppendLine().Append(skill.DescriptionFor(i));
            }
            detailText.text = text.ToString();
            detail.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            detailScroll.verticalNormalizedPosition = 1f;
        }

        private void Icon(RectTransform tile, SkillDefinition skill, Vector2 min, Vector2 max)
        {
            if (skill.Icon == null)
            {
                var fallback = Label(skill.DisplayName.Length > 0 ? skill.DisplayName.Substring(0, 1) : "?", tile, 86, Cream);
                Place(fallback.rectTransform, min, max, Vector2.zero, Vector2.zero);
                return;
            }

            Paint(Rect("Icon", tile, min, max, Vector2.zero, Vector2.zero), skill.Icon, Color.white, false)
                .preserveAspect = true;
        }

        private ScrollRect Scroll(string name, RectTransform parent, Vector2 min, Vector2 max)
        {
            var viewport = Rect(name, parent, Vector2.zero, Vector2.one, min, max);
            Paint(viewport, null, Color.clear, true);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Rect("Content", viewport, new Vector2(0, 1), Vector2.one, Vector2.zero, Vector2.zero);
            content.pivot = new Vector2(.5f, 1);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 48;
            return scroll;
        }

        private TextMeshProUGUI Label(string text, RectTransform parent, float size, Color color)
        {
            var label = Rect("Label", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.fontSizeMin = size * .65f;
            label.fontSizeMax = size;
            label.enableAutoSizing = true;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }

        private static Image Paint(RectTransform rect, Sprite sprite, Color tint, bool raycast)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = tint;
            image.raycastTarget = raycast;
            return image;
        }

        private static RectTransform Rect(string name, RectTransform parent, Vector2 min, Vector2 max,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            Place(rect, min, max, offsetMin, offsetMax);
            return rect;
        }

        private static void Place(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
