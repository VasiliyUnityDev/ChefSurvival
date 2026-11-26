using SurvivalGame.Buildings;
using UnityEngine;

namespace SurvivalGame.Audio
{
    /// <summary>Sound of a finished building (and of an upgrade, if a clip is set).</summary>
    public class BuildSound : MonoBehaviour
    {
        [SerializeField] private AudioClip buildClip;
        [SerializeField, Range(0f, 1f)] private float buildVolume = 0.8f;
        [Tooltip("Optional: upgrade sound (empty - the build sound, a bit higher)")]
        [SerializeField] private AudioClip upgradeClip;
        [SerializeField, Range(0f, 1f)] private float upgradeVolume = 0.7f;

        private void OnEnable()
        {
            BuildPad.AnyBuilt += OnBuilt;
            BuildPad.AnyUpgraded += OnUpgraded;
        }

        private void OnDisable()
        {
            BuildPad.AnyBuilt -= OnBuilt;
            BuildPad.AnyUpgraded -= OnUpgraded;
        }

        private void OnBuilt(BuildPad _) => Sfx.Play(buildClip, buildVolume);

        private void OnUpgraded(BuildPad _)
        {
            if (upgradeClip != null) Sfx.Play(upgradeClip, upgradeVolume);
            else Sfx.Play(buildClip, upgradeVolume, 1.12f);
        }
    }
}
