using UnityEngine;

namespace SurvivalGame.Visuals
{
    /// <summary>
    /// The floor swaps tiles with the time of day: one texture by day, another at night.
    /// During the transition a transparent layer with the night tiles lies on top - only for those seconds,
    /// the rest of the time there is no extra transparent rendering.
    /// </summary>
    public class FloorDayNight : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private DayNightCycle dayNight;
        [SerializeField] private Renderer floor;
        [Tooltip("Transparent copy of the floor slightly above it, a transparent material")]
        [SerializeField] private Renderer overlay;
        [SerializeField] private Texture dayTexture;
        [SerializeField] private Texture nightTexture;

        private MaterialPropertyBlock floorBlock;
        private MaterialPropertyBlock overlayBlock;

        private void Awake()
        {
            if (dayNight == null) dayNight = FindObjectOfType<DayNightCycle>(); // spawned with a location prefab
            floorBlock = new MaterialPropertyBlock();
            overlayBlock = new MaterialPropertyBlock();
            Apply(dayNight != null ? dayNight.Night : 0f);
        }

        private void OnEnable()
        {
            if (dayNight != null) dayNight.NightChanged += Apply;
        }

        private void OnDisable()
        {
            if (dayNight != null) dayNight.NightChanged -= Apply;
        }

        private void Apply(float night)
        {
            bool fullNight = night >= 0.999f;
            floor.GetPropertyBlock(floorBlock);
            floorBlock.SetTexture(BaseMap, fullNight ? nightTexture : dayTexture);
            floor.SetPropertyBlock(floorBlock);

            bool blending = night > 0.001f && !fullNight;
            if (overlay.enabled != blending) overlay.enabled = blending;
            if (!blending) return;
            overlay.GetPropertyBlock(overlayBlock);
            overlayBlock.SetTexture(BaseMap, nightTexture);
            overlayBlock.SetColor(BaseColor, new Color(1f, 1f, 1f, night));
            overlay.SetPropertyBlock(overlayBlock);
        }
    }
}
