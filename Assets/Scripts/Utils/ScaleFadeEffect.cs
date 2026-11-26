using UnityEngine;

namespace SurvivalGame.Utils
{
    /// <summary>Simple effect: grows to size and fades, then is removed (rings, flashes).</summary>
    public class ScaleFadeEffect : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField, Min(0.05f)] private float duration = 0.35f;
        [Tooltip("Final size if Play was not called (e.g. an explosion effect)")]
        [SerializeField, Min(0.1f)] private float defaultSize = 1f;
        [SerializeField] private Renderer targetRenderer;

        private MaterialPropertyBlock block;
        private Color color;
        private float size;
        private float time;

        private void Awake()
        {
            if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
            size = defaultSize;
            block = new MaterialPropertyBlock();
            color = targetRenderer.sharedMaterial.GetColor(BaseColor);
        }

        public void Play(float targetSize)
        {
            size = targetSize;
            time = 0f;
        }

        private void Update()
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            float scale = Mathf.Lerp(0.2f, size, 1f - (1f - t) * (1f - t));
            transform.localScale = new Vector3(scale, transform.localScale.y, scale);

            Color c = color;
            c.a *= 1f - t;
            block.SetColor(BaseColor, c);
            targetRenderer.SetPropertyBlock(block);
            if (t >= 1f) Destroy(gameObject);
        }
    }
}
