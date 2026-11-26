using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>Tints all renderers of the object towards a colour without creating material copies.</summary>
    public class TintController : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private Renderer[] renderers;
        private Color[] originals;
        private MaterialPropertyBlock block;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
            originals = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                var material = renderers[i].sharedMaterial;
                originals[i] = material != null && material.HasProperty(BaseColor) ? material.GetColor(BaseColor) : Color.white;
            }
            block = new MaterialPropertyBlock();
        }

        /// <summary>amount: 0 - original colour, 1 - fully tinted.</summary>
        public void Apply(Color tint, float amount)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].GetPropertyBlock(block);
                block.SetColor(BaseColor, Color.Lerp(originals[i], tint, amount));
                renderers[i].SetPropertyBlock(block);
            }
        }
    }
}
