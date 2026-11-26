using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Badges over enemy exit zones with the number of enemies in the next wave (at night - how many are still to come).
    /// If the zone is off screen, the badge is pinned to the screen edge - as in the original.
    /// </summary>
    public class SpawnMarkerSystem : MonoBehaviour
    {
        [SerializeField] private WaveController waves;
        [SerializeField] private RectTransform container;
        [SerializeField] private SpawnMarkerView markerPrefab;
        [SerializeField] private Camera worldCamera;
        [Tooltip("Badge height above the zone ground")]
        [SerializeField, Min(0f)] private float height = 1.5f;
        [Tooltip("Margin from the screen edges, canvas px")]
        [SerializeField] private Vector2 edgePadding = new Vector2(90f, 160f);

        private readonly List<SpawnMarkerView> views = new List<SpawnMarkerView>();
        private Camera uiCamera;

        private void Awake()
        {
            if (worldCamera == null) worldCamera = Camera.main;
            var canvas = container.GetComponentInParent<Canvas>();
            uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        }

        private void Start()
        {
            foreach (var zone in waves.Spawner.Zones)
            {
                var view = Instantiate(markerPrefab, container);
                view.Rect.DOScale(1.08f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(view.gameObject);
                views.Add(view);
            }
        }

        private void LateUpdate()
        {
            var zones = waves.Spawner.Zones;
            bool spawning = !waves.IsDay;
            var wave = waves.HasNextWave ? waves.Spawner.Config.waves[waves.WaveIndex] : null;

            for (int i = 0; i < views.Count; i++)
            {
                SpawnZone zone = i < zones.Count ? zones[i] : null;
                int count = zone != null ? waves.Spawner.CountFor(zone, wave, spawning) : 0;
                bool visible = count > 0;
                if (views[i].gameObject.activeSelf != visible) views[i].gameObject.SetActive(visible);
                if (!visible) continue;
                views[i].SetCount(count);
                Place(views[i], zone.Position + Vector3.up * height);
            }
        }

        private void Place(SpawnMarkerView view, Vector3 world)
        {
            Vector3 screen = worldCamera.WorldToScreenPoint(world);
            if (screen.z < 0f) screen = -screen;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screen, uiCamera, out Vector2 local);
            Rect r = container.rect;
            local.x = Mathf.Clamp(local.x, r.xMin + edgePadding.x, r.xMax - edgePadding.x);
            local.y = Mathf.Clamp(local.y, r.yMin + edgePadding.y, r.yMax - edgePadding.y);
            view.Rect.anchoredPosition = local;
        }
    }
}
