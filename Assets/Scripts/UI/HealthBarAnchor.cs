using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Marks a character: it needs a health bar of this kind at this height.</summary>
    public class HealthBarAnchor : MonoBehaviour
    {
        [SerializeField] private HealthBarView barPrefab;
        [Tooltip("Height above the character's origin (multiplied by its scale)")]
        [SerializeField, Min(0f)] private float height = 2.2f;

        public HealthBarView BarPrefab => barPrefab;
        public Vector3 WorldPosition => transform.position + Vector3.up * height * transform.lossyScale.y;
    }
}
