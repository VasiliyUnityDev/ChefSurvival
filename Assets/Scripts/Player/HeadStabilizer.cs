using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>
    /// Damps the head bobbing from the animation (very visible with a tall hat):
    /// after the Animator, pulls the head rotation towards a calm pose relative to the body.
    /// </summary>
    public class HeadStabilizer : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [Tooltip("What to keep the head level relative to (usually the model root)")]
        [SerializeField] private Transform reference;
        [Tooltip("0 - as in the animation, 1 - the head is fixed relative to the body")]
        [SerializeField, Range(0f, 1f)] private float strength = 0.8f;

        private Quaternion restRelative;

        private void Awake()
        {
            if (reference == null) reference = transform;
            if (head != null) restRelative = Quaternion.Inverse(reference.rotation) * head.rotation;
        }

        private void LateUpdate()
        {
            if (head == null) return;
            head.rotation = Quaternion.Slerp(head.rotation, reference.rotation * restRelative, strength);
        }
    }
}
