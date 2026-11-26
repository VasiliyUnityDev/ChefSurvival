using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SurvivalGame.Loading
{
    /// <summary>
    /// Intro comic: the story slides "fly in" one by one onto a black background from top to bottom,
    /// after the last one - a pause and the game scene starts (it loads in the background from the very beginning).
    /// </summary>
    public class IntroSequence : MonoBehaviour
    {
        [SerializeField] private string sceneName = "Game";
        [Tooltip("Slides in display order. Their position and tilt in the scene are final, the animation leads to them")]
        [SerializeField] private RectTransform[] slides;
        [Tooltip("What to shake when a slide appears (usually the shared container)")]
        [SerializeField] private RectTransform shakeTarget;
        [SerializeField, Min(0f)] private float firstDelay = 0.4f;
        [Tooltip("Pause between slides")]
        [SerializeField, Min(0.1f)] private float interval = 1.2f;
        [SerializeField, Min(0.05f)] private float appearTime = 0.45f;
        [Tooltip("The slide flies in from a bigger size")]
        [SerializeField, Min(1f)] private float startScale = 1.35f;
        [Tooltip("Extra rotation when flying in, degrees")]
        [SerializeField] private float extraRotation = 8f;
        [SerializeField, Min(0f)] private float shakeStrength = 14f;
        [Tooltip("How long to wait after the last slide before the game starts")]
        [SerializeField, Min(0f)] private float holdAfterLast = 2f;

        private IEnumerator Start()
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
            load.allowSceneActivation = false;

            foreach (var slide in slides) Hide(slide);
            yield return new WaitForSeconds(firstDelay);

            for (int i = 0; i < slides.Length; i++)
            {
                Show(slides[i], i);
                yield return new WaitForSeconds(i < slides.Length - 1 ? interval : appearTime + holdAfterLast);
            }

            while (load.progress < 0.9f) yield return null;
            SurvivalGame.Meta.MetaProgress.IntroSeen = true;
            SurvivalGame.Meta.MetaProgress.SelectedChapter = 0;
            load.allowSceneActivation = true;
        }

        private static void Hide(RectTransform slide)
        {
            var group = Group(slide);
            group.alpha = 0f;
        }

        private void Show(RectTransform slide, int index)
        {
            var group = Group(slide);
            Vector3 finalRotation = slide.localEulerAngles;
            float side = index % 2 == 0 ? -1f : 1f;

            slide.localScale = Vector3.one * startScale;
            slide.localEulerAngles = finalRotation + new Vector3(0f, 0f, extraRotation * side);
            group.alpha = 0f;

            DOTween.Sequence()
                .Join(group.DOFade(1f, appearTime * 0.5f))
                .Join(slide.DOScale(1f, appearTime).SetEase(Ease.OutBack, 1.6f))
                .Join(slide.DOLocalRotate(finalRotation, appearTime).SetEase(Ease.OutCubic))
                .SetLink(slide.gameObject);

            // Impact when the slide "lands".
            if (shakeTarget != null && shakeStrength > 0f)
                shakeTarget.DOShakeAnchorPos(0.25f, shakeStrength, 18, 90f, false, true)
                    .SetDelay(appearTime * 0.55f).SetLink(shakeTarget.gameObject);
        }

        private static CanvasGroup Group(RectTransform slide)
        {
            if (!slide.TryGetComponent(out CanvasGroup group)) group = slide.gameObject.AddComponent<CanvasGroup>();
            return group;
        }
    }
}
