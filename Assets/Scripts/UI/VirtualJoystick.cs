using UnityEngine;
using UnityEngine.EventSystems;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Floating joystick: appears where the area was touched.
    /// Value - direction, length 0..1 = how far the stick is pulled (with a dead zone).
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform area;
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Min(1f)] private float radius = 140f;
        [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.08f;
        [SerializeField] private bool hideWhenIdle = true;

        private Camera uiCamera;
        private Vector2 idlePosition;
        private int pointerId = int.MinValue;

        public Vector2 Value { get; private set; }
        public bool IsPressed { get; private set; }

        private void Awake()
        {
            if (area == null) area = (RectTransform)transform;
            var canvas = GetComponentInParent<Canvas>();
            uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            idlePosition = background.anchoredPosition;
            Release();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsPressed) return;
            pointerId = eventData.pointerId;
            IsPressed = true;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, uiCamera, out Vector2 local);
            background.localPosition = local;
            background.gameObject.SetActive(true);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!IsPressed || eventData.pointerId != pointerId) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, uiCamera, out Vector2 offset);
            Vector2 clamped = Vector2.ClampMagnitude(offset, radius);
            handle.anchoredPosition = clamped;

            float strength = clamped.magnitude / radius;
            strength = strength < deadZone ? 0f : Mathf.InverseLerp(deadZone, 1f, strength);
            Value = strength > 0f ? clamped.normalized * strength : Vector2.zero;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == pointerId) Release();
        }

        private void OnDisable() => Release();

        private void Release()
        {
            IsPressed = false;
            pointerId = int.MinValue;
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (background == null) return;
            background.anchoredPosition = idlePosition;
            background.gameObject.SetActive(!hideWhenIdle);
        }
    }
}
