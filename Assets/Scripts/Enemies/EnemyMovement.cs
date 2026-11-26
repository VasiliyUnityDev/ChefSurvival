using UnityEngine;
using UnityEngine.AI;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Enemy movement via NavMeshAgent: a path to the target around obstacles,
    /// and local agent avoidance keeps enemies from walking into each other.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyMovement : MonoBehaviour
    {
        [Tooltip("How often to recalculate the path to a moving target")]
        [SerializeField, Min(0.02f)] private float repathInterval = 0.25f;
        [Tooltip("Recalculate the path immediately if the target moved further than this distance")]
        [SerializeField, Min(0f)] private float repathDistance = 0.75f;
        [Tooltip("Avoidance priority spread so the crowd does not jam")]
        [SerializeField] private Vector2Int avoidancePriorityRange = new Vector2Int(30, 70);

        private NavMeshAgent agent;
        private Vector3 lastDestination;
        private float repathTimer;
        private bool hasDestination;

        public bool IsActive => agent != null && agent.enabled && agent.isOnNavMesh;
        /// <summary>Current speed over the navmesh (for animation).</summary>
        public float CurrentSpeed => IsActive ? agent.velocity.magnitude : 0f;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.avoidancePriority = Random.Range(avoidancePriorityRange.x, avoidancePriorityRange.y + 1);
        }

        public void Init(float speed, float turnSpeed)
        {
            agent.speed = speed;
            agent.angularSpeed = turnSpeed;
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 4f, NavMesh.AllAreas)) agent.Warp(hit.position);
        }

        public void SetSpeed(float speed)
        {
            if (IsActive) agent.speed = speed;
        }

        /// <summary>Moves to a point. Returns true when the enemy is closer than stopDistance (horizontally).</summary>
        public bool MoveTo(Vector3 destination, float stopDistance, float dt)
        {
            if (!IsActive) return false;

            Vector3 delta = destination - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude <= stopDistance * stopDistance)
            {
                Halt();
                return true;
            }

            agent.stoppingDistance = stopDistance;
            repathTimer -= dt;
            bool targetMoved = (destination - lastDestination).sqrMagnitude > repathDistance * repathDistance;
            if (hasDestination && repathTimer > 0f && !targetMoved) return false;

            repathTimer = repathInterval;
            lastDestination = destination;
            hasDestination = true;
            agent.isStopped = false;
            agent.SetDestination(destination);
            return false;
        }

        public void Halt()
        {
            if (!IsActive || !hasDestination) return;
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            hasDestination = false;
        }

        /// <summary>Shift along the navmesh (knockback), does not push off the map or through obstacles.</summary>
        public void Push(Vector3 offset)
        {
            offset.y = 0f;
            if (IsActive) agent.Move(offset);
            else transform.position += offset;
        }

        /// <summary>Disables the agent so animations (death) can move the object freely.</summary>
        public void Disable()
        {
            if (agent == null || !agent.enabled) return;
            if (agent.isOnNavMesh) agent.isStopped = true;
            agent.enabled = false;
        }
    }
}
