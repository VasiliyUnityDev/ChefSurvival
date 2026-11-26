using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>
    /// The building assembles from parts: each one drops from above into its place in turn and bounces a little.
    /// Parts are listed from bottom to top (base, stand, head...).
    /// </summary>
    public class AssembleAnimation : MonoBehaviour
    {
        [SerializeField] private Transform[] parts;
        [SerializeField, Min(0f)] private float dropHeight = 2.5f;
        [SerializeField, Min(0.05f)] private float partDuration = 0.35f;
        [SerializeField, Min(0f)] private float interval = 0.15f;

        private Vector3[] restPositions;
        private Vector3[] restScales;
        private Sequence sequence;

        public bool IsPlaying => sequence != null && sequence.IsActive() && sequence.IsPlaying();

        private void Awake() => CacheRest();

        private void CacheRest()
        {
            if (restPositions != null) return;
            restPositions = new Vector3[parts.Length];
            restScales = new Vector3[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                restPositions[i] = parts[i].localPosition;
                restScales[i] = parts[i].localScale;
            }
        }

        public void Play()
        {
            CacheRest();
            sequence?.Kill();
            sequence = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < parts.Length; i++)
            {
                Transform part = parts[i];
                part.DOKill();
                part.localPosition = restPositions[i] + Vector3.up * dropHeight;
                part.localScale = restScales[i] * 0.7f;
                float at = i * interval;
                sequence.Insert(at, part.DOLocalMove(restPositions[i], partDuration).SetEase(Ease.InQuad));
                sequence.Insert(at, part.DOScale(restScales[i], partDuration * 0.6f).SetEase(Ease.OutQuad));
                // impact: a short squash
                sequence.Insert(at + partDuration, part.DOPunchScale(new Vector3(0.12f, -0.18f, 0.12f), 0.22f, 5, 0.6f));
            }
        }
    }
}
