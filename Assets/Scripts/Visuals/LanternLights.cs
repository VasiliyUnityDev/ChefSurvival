using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Visuals
{
    /// <summary>
    /// Wall lanterns: at night the glass glows, with a soft halo around and a warm light pool on the floor.
    /// No real lights: the colours of shared (copied for the play session) materials change,
    /// so all lanterns under this object switch at once and cheaply.
    /// </summary>
    public class LanternLights : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private DayNightCycle dayNight;
        [Tooltip("Lantern glass material (Lit with emission)")]
        [SerializeField] private Material glass;
        [Tooltip("Halo around the lantern")]
        [SerializeField] private Material halo;
        [Tooltip("Light pool on the floor")]
        [SerializeField] private Material pool;
        [SerializeField] private Color glowColor = new Color(1f, 0.72f, 0.35f, 1f);
        [SerializeField] private Color dayEmission = new Color(0.25f, 0.16f, 0.05f);
        [SerializeField] private Color nightEmission = new Color(2.6f, 1.6f, 0.55f);
        [SerializeField, Range(0f, 1f)] private float haloStrength = 0.75f;
        [SerializeField, Range(0f, 1f)] private float poolStrength = 0.45f;
        [Tooltip("Halo brightness fraction during the day")]
        [SerializeField, Range(0f, 1f)] private float dayGlow = 0.06f;

        private Material glassRuntime, haloRuntime, poolRuntime;

        private void Awake()
        {
            if (dayNight == null) dayNight = FindObjectOfType<DayNightCycle>(); // spawned with a location prefab
            var copies = new Dictionary<Material, Material>();
            glassRuntime = Copy(glass, copies);
            haloRuntime = Copy(halo, copies);
            poolRuntime = Copy(pool, copies);
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                    if (mats[i] != null && copies.TryGetValue(mats[i], out var copy)) { mats[i] = copy; changed = true; }
                if (changed) r.sharedMaterials = mats;
            }
        }

        private static Material Copy(Material source, Dictionary<Material, Material> copies)
        {
            if (source == null) return null;
            var m = new Material(source);
            copies[source] = m;
            return m;
        }

        private void OnEnable()
        {
            if (dayNight != null) dayNight.NightChanged += Apply;
            Apply(dayNight != null ? dayNight.Night : 0f);
        }

        private void OnDisable()
        {
            if (dayNight != null) dayNight.NightChanged -= Apply;
        }

        private void Apply(float night)
        {
            if (glassRuntime != null) glassRuntime.SetColor(EmissionColor, Color.Lerp(dayEmission, nightEmission, night));
            float k = Mathf.Lerp(dayGlow, 1f, night);
            SetGlow(haloRuntime, haloStrength * k);
            SetGlow(poolRuntime, poolStrength * k);
        }

        private void SetGlow(Material m, float alpha)
        {
            if (m == null) return;
            Color c = glowColor;
            c.a = alpha;
            m.SetColor(BaseColor, c);
        }

        private void OnDestroy()
        {
            Destroy(glassRuntime);
            Destroy(haloRuntime);
            Destroy(poolRuntime);
        }
    }
}
