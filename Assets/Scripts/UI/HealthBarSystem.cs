using System.Collections.Generic;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Health bars on one shared canvas: appear on the first damage, follow the character,
    /// are hidden on death or full recovery. Widgets are taken from a pool.
    /// </summary>
    public class HealthBarSystem : MonoBehaviour
    {
        [SerializeField] private RectTransform container;
        [SerializeField] private Camera worldCamera;

        private class Entry
        {
            public Health Health;
            public HealthBarAnchor Anchor;
            public HealthBarView View;
        }

        private readonly List<Entry> active = new List<Entry>();
        private readonly Dictionary<HealthBarView, Stack<HealthBarView>> pools = new Dictionary<HealthBarView, Stack<HealthBarView>>();
        private readonly Dictionary<HealthBarView, HealthBarView> prefabOf = new Dictionary<HealthBarView, HealthBarView>();
        private Camera uiCamera;

        private void Awake()
        {
            if (worldCamera == null) worldCamera = Camera.main;
            var canvas = container.GetComponentInParent<Canvas>();
            uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        }

        private void OnEnable() => Health.AnyDamaged += OnAnyDamaged;
        private void OnDisable() => Health.AnyDamaged -= OnAnyDamaged;

        private void OnAnyDamaged(Health health, float amount, DamageSource source)
        {
            if (!health.IsAlive || IndexOf(health) >= 0) return;
            if (!health.TryGetComponent(out HealthBarAnchor anchor) || anchor.BarPrefab == null) return;

            active.Add(new Entry { Health = health, Anchor = anchor, View = Take(anchor.BarPrefab) });
            health.Died += OnDied;
        }

        private void OnDied(Health health)
        {
            if (!health.IsDown) Release(IndexOf(health));
        }

        private void LateUpdate()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Entry entry = active[i];
                bool down = entry.Health != null && entry.Health.IsDown;
                if (entry.Health == null || (!entry.Health.IsAlive && !down) || (!down && entry.Health.Current >= entry.Health.Max))
                {
                    Release(i);
                    continue;
                }
                Place(entry);
            }
        }

        private void Place(Entry entry)
        {
            Vector3 screen = worldCamera.WorldToScreenPoint(entry.Anchor.WorldPosition);
            bool visible = screen.z > 0f;
            if (entry.View.gameObject.activeSelf != visible) entry.View.gameObject.SetActive(visible);
            if (!visible) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screen, uiCamera, out Vector2 local);
            entry.View.Rect.anchoredPosition = local;
            entry.View.SetValue(entry.Health.Current, entry.Health.Max, entry.Health.IsDown);
        }

        private int IndexOf(Health health)
        {
            for (int i = 0; i < active.Count; i++)
                if (active[i].Health == health) return i;
            return -1;
        }

        private HealthBarView Take(HealthBarView prefab)
        {
            if (!pools.TryGetValue(prefab, out var pool)) pools[prefab] = pool = new Stack<HealthBarView>();
            HealthBarView view = pool.Count > 0 ? pool.Pop() : Instantiate(prefab, container);
            prefabOf[view] = prefab;
            view.gameObject.SetActive(true);
            return view;
        }

        private void Release(int index)
        {
            if (index < 0) return;
            Entry entry = active[index];
            active.RemoveAt(index);
            if (entry.Health != null) entry.Health.Died -= OnDied;
            entry.View.gameObject.SetActive(false);
            pools[prefabOf[entry.View]].Push(entry.View);
        }
    }
}
