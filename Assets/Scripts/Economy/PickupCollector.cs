using UnityEngine;

namespace SurvivalGame.Economy
{
    /// <summary>Chef magnet: pulls items within the radius.</summary>
    public class PickupCollector : MonoBehaviour
    {
        [SerializeField] private LayerMask pickupMask;

        private readonly Collider[] buffer = new Collider[32];
        private float speed = 14f;

        public Wallet Wallet { get; private set; }
        public float Radius { get; set; } = 3f;

        public void Init(Wallet wallet, float radius, float magnetSpeed)
        {
            Wallet = wallet;
            Radius = radius;
            speed = magnetSpeed;
        }

        private void Update()
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, Radius, buffer, pickupMask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
                if (buffer[i].TryGetComponent(out Pickup pickup) && !pickup.IsAttracted) pickup.Attract(this, speed);
        }
    }
}
