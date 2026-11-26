using SurvivalGame.Core;
using UnityEngine;

namespace SurvivalGame.Visuals
{
    /// <summary>
    /// At night a dim light spot around the chef: a soft circle on the ground and a weak point light,
    /// so nearby rats are readable. Disabled during the day. Follows the chef.
    /// </summary>
    public class PlayerNightLight : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private GameContext context;
        [SerializeField] private DayNightCycle dayNight;
        [SerializeField] private Light pointLight;
        [SerializeField, Min(0f)] private float lightIntensity = 1.6f;
        [SerializeField] private Renderer groundGlow;
        [SerializeField] private Color glowColor = new Color(1f, 0.86f, 0.62f, 0.32f);

        private MaterialPropertyBlock block;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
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

        private void LateUpdate()
        {
            var player = context.Player;
            if (player == null) return;
            Vector3 position = player.Position;
            position.y = 0f;
            transform.position = position;
        }

        private void Apply(float night)
        {
            bool on = night > 0.01f;
            if (pointLight != null)
            {
                pointLight.enabled = on;
                pointLight.intensity = lightIntensity * night;
            }
            if (groundGlow != null)
            {
                groundGlow.enabled = on;
                Color c = glowColor;
                c.a *= night;
                block.SetColor(BaseColor, c);
                groundGlow.SetPropertyBlock(block);
            }
        }
    }
}
