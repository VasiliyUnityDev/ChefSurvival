using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Zone the enemies come out of. If exits (sewer hatches) are set, enemies climb out of a random hatch;
    /// otherwise a random point inside the radius is used. The point is snapped to the navmesh.
    /// </summary>
    public class SpawnZone : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float radius = 3f;
        [Tooltip("Hatches the enemies climb out of")]
        [SerializeField] private List<Transform> exits = new List<Transform>();
        [SerializeField, Min(0f)] private float exitJitter = 0.15f;

        public float Radius => radius;
        public Vector3 Position => transform.position;

        public Vector3 RandomPoint() => RandomPoint(out _);

        public Vector3 RandomPoint(out Transform exit)
        {
            exit = PickExit();
            Vector3 point;
            if (exit != null)
            {
                Vector2 j = Random.insideUnitCircle * exitJitter;
                point = exit.position + new Vector3(j.x, 0f, j.y);
            }
            else
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                point = transform.position + new Vector3(offset.x, 0f, offset.y);
            }
            return NavMesh.SamplePosition(point, out NavMeshHit hit, radius + 2f, NavMesh.AllAreas) ? hit.position : point;
        }

        private Transform PickExit()
        {
            int count = 0;
            foreach (var e in exits) if (e != null && e.gameObject.activeInHierarchy) count++;
            if (count == 0) return null;
            int pick = Random.Range(0, count);
            foreach (var e in exits)
            {
                if (e == null || !e.gameObject.activeInHierarchy) continue;
                if (pick-- == 0) return e;
            }
            return null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.25f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
