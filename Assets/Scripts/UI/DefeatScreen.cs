using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Defeat screen: only when the pantry is completely destroyed.</summary>
    public class DefeatScreen : ResultScreen
    {
        private Health baseHealth;

        private void OnEnable()
        {
            context.BaseChanged += Watch;
            Watch(context.Base);
        }

        private void OnDisable()
        {
            context.BaseChanged -= Watch;
            Watch(null);
        }

        private void Watch(Targetable target)
        {
            if (baseHealth != null) baseHealth.Died -= OnBaseDestroyed;
            baseHealth = target != null ? target.GetComponent<Health>() : null;
            if (baseHealth != null) baseHealth.Died += OnBaseDestroyed;
        }

        private void OnBaseDestroyed(Health _) => Show();

        protected override void FillInfo()
        {
            if (info != null && context.Waves != null) info.SetText("{0} of {1}", context.Waves.WaveIndex, context.Waves.WaveCount);
        }
    }
}
