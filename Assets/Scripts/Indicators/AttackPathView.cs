using System.Collections;
using System.Collections.Generic;
using SurvivalGame.Buildings;
using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Enemies;
using UnityEngine;
using UnityEngine.AI;

namespace SurvivalGame.Indicators
{
    /// <summary>
    /// During the day shows the attack path: navmesh arrows from every enemy exit zone to the pantry.
    /// The path is recalculated when the pantry and buildings are built (they carve the navmesh), the arrows are hidden at night.
    /// </summary>
    public class AttackPathView : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private GameContext context;
        [SerializeField] private WaveController waves;
        [SerializeField] private BuildingSystem buildings;
        [SerializeField] private Renderer chevronPrefab;
        [SerializeField, Min(0.3f)] private float spacing = 1.3f;
        [Tooltip("Do not put arrows right at the zone and right at the pantry")]
        [SerializeField, Min(0f)] private float startOffset = 1.5f;
        [SerializeField, Min(0f)] private float endOffset = 0.8f;
        [SerializeField, Min(0f)] private float height = 0.04f;
        [Header("Running wave")]
        [SerializeField] private Color color = new Color(1f, 0.32f, 0.25f, 0.9f);
        [SerializeField, Min(0f)] private float waveSpeed = 6f;
        [SerializeField, Min(0.1f)] private float waveLength = 5f;
        [SerializeField, Range(0f, 1f)] private float dimAlpha = 0.35f;

        private readonly List<Renderer> chevrons = new List<Renderer>();
        private readonly List<float> distances = new List<float>();
        private readonly HashSet<BuildingTarget> visited = new HashSet<BuildingTarget>();
        private float routeOffset;
        private NavMeshPath path;
        private MaterialPropertyBlock block;
        private int used;
        private Coroutine pending;

        private void Awake()
        {
            path = new NavMeshPath();
            block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            context.BaseChanged += OnChanged;
            waves.PhaseChanged += OnPhaseChanged;
            if (buildings != null) buildings.AnyPadChanged += OnChanged;
            BuildingTarget.ListChanged += OnChanged;
            RequestRebuild();
        }

        private void OnDisable()
        {
            context.BaseChanged -= OnChanged;
            waves.PhaseChanged -= OnPhaseChanged;
            if (buildings != null) buildings.AnyPadChanged -= OnChanged;
            BuildingTarget.ListChanged -= OnChanged;
        }

        private void OnChanged(Targetable _) => RequestRebuild();
        private void OnChanged() => RequestRebuild();
        private void OnPhaseChanged(GamePhase _) => RequestRebuild();

        private void RequestRebuild()
        {
            if (!isActiveAndEnabled) return;
            if (pending != null) StopCoroutine(pending);
            pending = StartCoroutine(RebuildDelayed());
        }

        /// <summary>Wait a couple of frames: navmesh carving by a new building is not applied instantly.</summary>
        private IEnumerator RebuildDelayed()
        {
            yield return null;
            yield return null;
            pending = null;
            Rebuild();
        }

        private void Rebuild()
        {
            used = 0;
            distances.Clear();
            Targetable target = context.Base;
            if (waves.IsDay && target != null)
                foreach (var zone in waves.Spawner.Zones)
                    if (zone != null && zone.isActiveAndEnabled) PlaceRoute(zone.Position);

            for (int i = 0; i < chevrons.Count; i++) chevrons[i].gameObject.SetActive(i < used);
        }

        /// <summary>
        /// Same route as the rats: from the zone to the nearest building, then to the next nearest, and so on to the pantry.
        /// </summary>
        private void PlaceRoute(Vector3 from)
        {
            visited.Clear();
            routeOffset = 0f;
            Vector3 current = from;
            for (int step = 0; step < 8; step++)
            {
                BuildingTarget next = NearestUnvisited(current);
                if (next == null) return;
                visited.Add(next);
                PlaceAlong(current, next.Target);
                if (next.Target == context.Base) return;
                current = next.Position;
            }
        }

        private BuildingTarget NearestUnvisited(Vector3 point)
        {
            BuildingTarget best = null;
            float bestSqr = float.MaxValue;
            foreach (var target in BuildingTarget.All)
            {
                if (!target.IsAlive || visited.Contains(target)) continue;
                Vector3 delta = target.Position - point;
                delta.y = 0f;
                if (delta.sqrMagnitude < bestSqr) { bestSqr = delta.sqrMagnitude; best = target; }
            }
            return best;
        }

        private void PlaceAlong(Vector3 from, Targetable target)
        {
            Vector3 toZone = from - target.Position;
            toZone.y = 0f;
            Vector3 goal = target.Position + toZone.normalized * (target.Radius + 0.5f);
            if (!NavMesh.SamplePosition(from, out NavMeshHit a, 4f, NavMesh.AllAreas)) return;
            if (!NavMesh.SamplePosition(goal, out NavMeshHit b, 3f, NavMesh.AllAreas)) return;
            if (!NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path) || path.corners.Length < 2) return;

            Vector3[] corners = path.corners;
            float total = 0f;
            for (int i = 1; i < corners.Length; i++) total += Vector3.Distance(corners[i - 1], corners[i]);
            float end = total - endOffset;

            float walked = 0f;
            float next = startOffset;
            for (int i = 1; i < corners.Length && next <= end; i++)
            {
                Vector3 p0 = corners[i - 1], p1 = corners[i];
                float length = Vector3.Distance(p0, p1);
                while (next <= walked + length && next <= end)
                {
                    float t = (next - walked) / Mathf.Max(length, 0.0001f);
                    Vector3 direction = p1 - p0;
                    direction.y = 0f;
                    Place(Vector3.Lerp(p0, p1, t) + Vector3.up * height, direction, routeOffset + next);
                    next += spacing;
                }
                walked += length;
            }
            routeOffset += total;
        }

        private void Place(Vector3 position, Vector3 direction, float distance)
        {
            if (used == chevrons.Count) chevrons.Add(Instantiate(chevronPrefab, transform));
            Transform chevron = chevrons[used].transform;
            chevron.SetPositionAndRotation(position, direction.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(direction) : Quaternion.identity);
            distances.Add(distance);
            used++;
        }

        private void Update()
        {
            if (used == 0) return;
            float head = Time.time * waveSpeed;
            for (int i = 0; i < used; i++)
            {
                // A bright crest runs along the path to the pantry, the other arrows are dimmed.
                float phase = Mathf.Repeat(head - distances[i], waveLength) / waveLength;
                float glow = Mathf.Pow(1f - phase, 3f);
                Color c = color;
                c.a = color.a * Mathf.Lerp(dimAlpha, 1f, glow);
                chevrons[i].GetPropertyBlock(block);
                block.SetColor(BaseColor, c);
                chevrons[i].SetPropertyBlock(block);
                chevrons[i].transform.localScale = Vector3.one * (1f + 0.25f * glow);
            }
        }
    }
}
