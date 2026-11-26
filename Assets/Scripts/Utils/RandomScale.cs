using UnityEngine;

namespace SurvivalGame.Utils
{
    /// <summary>
    /// Random visual size on spawn - a crowd of identical enemies looks more alive.
    /// Scales only the model: the collider, navmesh agent and health bar stay the same.
    /// </summary>
    public class RandomScale : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 range = new Vector2(0.85f, 1.15f);
        [Tooltip("Above 1 - medium size more often, extreme values less often")]
        [SerializeField, Min(1)] private int bias = 2;

        private void Reset() => target = transform.Find("Visual");

        private void Awake()
        {
            if (target == null) return;
            float t = 0f;
            for (int i = 0; i < bias; i++) t += Random.value;
            target.localScale *= Mathf.Lerp(range.x, range.y, t / bias);
        }
    }
}
