using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SurvivalGame.Audio
{
    /// <summary>
    /// Click sound for every UI button and toggle: on a press, finds the interactable Selectable
    /// under the finger. Works for buttons created at runtime too (skill cards etc.). One per scene.
    /// </summary>
    public class UiClickSound : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
        [SerializeField] private Vector2 pitchRange = new Vector2(0.96f, 1.04f);

        private readonly List<RaycastResult> hits = new List<RaycastResult>();
        private PointerEventData pointer;

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0) || EventSystem.current == null) return;
            pointer ??= new PointerEventData(EventSystem.current);
            pointer.position = Input.mousePosition;
            hits.Clear();
            EventSystem.current.RaycastAll(pointer, hits);
            if (hits.Count == 0) return;

            // The top UI hit decides: the button itself or one of its children (label, icon).
            var selectable = hits[0].gameObject.GetComponentInParent<Selectable>();
            if (selectable == null || !selectable.IsInteractable()) return;
            Sfx.Play(clip, volume, Random.Range(pitchRange.x, pitchRange.y));
        }
    }
}
