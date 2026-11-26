using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>Ground stain (tomato juice puddle): splats, stays, then smoothly fades out and disappears.</summary>
    public class GroundStain : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer stain;
        [SerializeField] private Vector2 sizeRange = new Vector2(3.6f, 4.4f);
        [SerializeField, Min(0f)] private float appearTime = 0.12f;
        [SerializeField, Min(0f)] private float holdTime = 2.5f;
        [SerializeField, Min(0.05f)] private float fadeTime = 1.5f;

        private MaterialPropertyBlock block;
        private Color baseColor;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            baseColor = stain.sharedMaterial.GetColor(BaseColor);
        }

        private void Start()
        {
            float size = Random.Range(sizeRange.x, sizeRange.y);
            transform.localScale = new Vector3(size * 0.6f, 1f, size * 0.6f);
            SetAlpha(1f);
            float alpha = 1f;
            DOTween.Sequence().SetLink(gameObject)
                .Append(transform.DOScale(new Vector3(size, 1f, size), appearTime).SetEase(Ease.OutBack))
                .AppendInterval(holdTime)
                .Append(DOTween.To(() => alpha, a => { alpha = a; SetAlpha(a); }, 0f, fadeTime).SetEase(Ease.InQuad))
                .OnComplete(() => Destroy(gameObject));
        }

        private void SetAlpha(float a)
        {
            Color c = baseColor;
            c.a *= a;
            block.SetColor(BaseColor, c);
            stain.SetPropertyBlock(block);
        }
    }
}
