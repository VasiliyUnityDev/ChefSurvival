using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>
    /// Level up effect on the chef: a golden light pillar, a ring spreading over the floor,
    /// sparkles rising around him and a "LEVEL UP!" label popping above his head. Follows the chef while playing.
    /// </summary>
    public class LevelUpEffect : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer beam;
        [SerializeField] private Renderer ring;
        [SerializeField] private ParticleSystem sparkles;
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(0.1f)] private float duration = 1.5f;
        [SerializeField] private Color beamColor = new Color(1f, 0.85f, 0.35f, 1f);
        [SerializeField] private Color ringColor = new Color(1f, 0.8f, 0.3f, 1f);
        [SerializeField, Min(0.1f)] private float ringSize = 4.5f;
        [SerializeField, Min(0.1f)] private float labelHeight = 2.6f;

        private Transform target;
        private MaterialPropertyBlock block;
        private Sequence sequence;

        public void Play(Transform follow)
        {
            target = follow;
            block ??= new MaterialPropertyBlock();
            gameObject.SetActive(true); // kept inactive in the scene until needed
            transform.position = target.position;
            sequence?.Kill();

            float beamAlpha = 0f, ringAlpha = 0f, ringScale = 0.4f, beamWidth = 0.2f;
            Transform labelTransform = label.transform;
            labelTransform.localPosition = new Vector3(0f, labelHeight, 0f);
            labelTransform.localScale = Vector3.zero;
            label.alpha = 1f;
            if (sparkles != null)
            {
                sparkles.Clear(true);
                sparkles.Play(true);
            }

            sequence = DOTween.Sequence().SetLink(gameObject)
                // pillar flashes in wide and bright, then thins out and fades
                .Join(DOTween.To(() => beamAlpha, a => beamAlpha = a, 1f, 0.15f))
                .Join(DOTween.To(() => beamWidth, w => beamWidth = w, 1f, 0.25f).SetEase(Ease.OutBack))
                .Insert(0.55f, DOTween.To(() => beamAlpha, a => beamAlpha = a, 0f, duration - 0.6f).SetEase(Ease.InQuad))
                .Insert(0.55f, DOTween.To(() => beamWidth, w => beamWidth = w, 0.35f, duration - 0.6f))
                // ring spreads over the floor
                .Insert(0f, DOTween.To(() => ringAlpha, a => ringAlpha = a, 1f, 0.1f))
                .Insert(0f, DOTween.To(() => ringScale, s => ringScale = s, 1f, 0.7f).SetEase(Ease.OutCubic))
                .Insert(0.35f, DOTween.To(() => ringAlpha, a => ringAlpha = a, 0f, 0.6f))
                // label pops, floats up and fades at the end
                .Insert(0.1f, labelTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack, 2.2f))
                .Insert(0.1f, labelTransform.DOLocalMoveY(labelHeight + 0.6f, duration - 0.1f).SetEase(Ease.OutSine))
                .Insert(duration - 0.4f, DOTween.To(() => label.alpha, a => label.alpha = a, 0f, 0.4f))
                .OnUpdate(() =>
                {
                    Apply(beam, beamColor, beamAlpha);
                    beam.transform.localScale = new Vector3(beamWidth, 1f, beamWidth);
                    Apply(ring, ringColor, ringAlpha);
                    ring.transform.localScale = Vector3.one * ringSize * ringScale;
                })
                .OnComplete(() => gameObject.SetActive(false));
        }

        private void LateUpdate()
        {
            if (target != null) transform.position = target.position;
        }

        private void Apply(Renderer renderer, Color color, float alpha)
        {
            if (renderer == null) return;
            color.a *= alpha;
            renderer.GetPropertyBlock(block);
            block.SetColor(BaseColor, color);
            renderer.SetPropertyBlock(block);
        }
    }
}
