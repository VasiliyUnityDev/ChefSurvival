using UnityEngine;

namespace SurvivalGame.Visuals
{
    /// <summary>
    /// Ground fog outside the restaurant: shared semi-transparent layers with a slowly drifting texture.
    /// One Update for all layers - texture offset on a shared material. The colour follows the day/night change.
    /// </summary>
    public class FogLayer : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Material material;
        [SerializeField] private DayNightCycle dayNight;
        [SerializeField] private Color dayColor = new Color(0.92f, 0.9f, 0.86f, 0.55f);
        [SerializeField] private Color nightColor = new Color(0.32f, 0.42f, 0.62f, 0.6f);
        [Tooltip("Fog texture drift speed, UV per second")]
        [SerializeField] private Vector2 drift = new Vector2(0.012f, 0.006f);

        private Material runtime;
        private Vector2 offset;

        private void Awake()
        {
            if (dayNight == null) dayNight = FindObjectOfType<DayNightCycle>(); // spawned with a location prefab
            // Own material copy so the animation does not change the asset.
            runtime = new Material(material);
            foreach (var r in GetComponentsInChildren<Renderer>()) r.sharedMaterial = runtime;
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

        private void Update()
        {
            offset += drift * Time.deltaTime;
            offset.x = Mathf.Repeat(offset.x, 1f);
            offset.y = Mathf.Repeat(offset.y, 1f);
            runtime.SetTextureOffset(BaseMap, offset);
        }

        private void Apply(float night) => runtime.SetColor(BaseColor, Color.Lerp(dayColor, nightColor, night));

        private void OnDestroy()
        {
            if (runtime != null) Destroy(runtime);
        }
    }
}
