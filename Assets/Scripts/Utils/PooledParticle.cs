using UnityEngine;

namespace SurvivalGame.Utils
{
    /// <summary>One-shot pooled effect: returns itself to the pool when the particles end.</summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledParticle : MonoBehaviour
    {
        private void Awake()
        {
            var main = GetComponent<ParticleSystem>().main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }

        private void OnParticleSystemStopped() => PrefabPool.Despawn(this);
    }
}
