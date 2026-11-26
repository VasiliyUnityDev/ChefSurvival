using UnityEngine;

namespace SurvivalGame.Economy
{
    /// <summary>Item on the ground: when the chef is near, it is pulled to him and picked up. The effect is in subclasses.</summary>
    [RequireComponent(typeof(Collider))]
    public abstract class Pickup : MonoBehaviour
    {
        [Tooltip("Shadow sprite on the ground - hidden while the item flies to the chef")]
        [SerializeField] private GameObject shadow;

        private PickupCollector collector;
        private float speed;
        private bool collected;

        public bool IsAttracted => collector != null;

        public void Attract(PickupCollector by, float attractSpeed)
        {
            collector = by;
            speed = attractSpeed;
            if (shadow != null) shadow.SetActive(false);
        }

        protected virtual void Update()
        {
            if (collector == null || collected) return;
            Vector3 target = collector.transform.position + Vector3.up * 0.6f;
            speed += speed * 1.5f * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            if ((transform.position - target).sqrMagnitude > 0.04f) return;

            collected = true;
            OnCollected(collector);
            Destroy(gameObject);
        }

        protected abstract void OnCollected(PickupCollector by);
    }
}
