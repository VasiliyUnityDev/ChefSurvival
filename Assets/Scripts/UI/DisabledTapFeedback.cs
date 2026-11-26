using DG.Tweening;
using SurvivalGame.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Tap on a disabled button (e.g. Upgrade without enough coins): error sound and a short shake.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class DisabledTapFeedback : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private AudioClip errorClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
        [Tooltip("Also flashes this text red (e.g. the price)")]
        [SerializeField] private Graphic flash;
        [SerializeField] private Color flashColor = new Color(1f, 0.25f, 0.2f);

        private Selectable selectable;

        private void Awake() => selectable = GetComponent<Selectable>();

        public void OnPointerClick(PointerEventData eventData)
        {
            if (selectable.IsInteractable()) return;
            Sfx.Play(errorClip, volume);
            transform.DOKill(true);
            transform.DOShakePosition(0.3f, new Vector3(14f, 0f, 0f), 18, 0f).SetUpdate(true).SetLink(gameObject);
            if (flash == null) return;
            Color baseColor = flash.color;
            flash.DOKill(true);
            flash.DOColor(flashColor, 0.08f).SetLoops(4, LoopType.Yoyo).SetUpdate(true).SetLink(flash.gameObject)
                .OnComplete(() => flash.color = baseColor);
        }
    }
}
