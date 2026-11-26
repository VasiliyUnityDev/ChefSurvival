using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>DOTween initialisation with extra capacity for mass effects (flashes, deaths).</summary>
    public class TweenSetup : MonoBehaviour
    {
        [SerializeField, Min(50)] private int tweenersCapacity = 500;
        [SerializeField, Min(10)] private int sequencesCapacity = 150;

        private void Awake()
        {
            DOTween.Init(recycleAllByDefault: false, useSafeMode: true, logBehaviour: LogBehaviour.ErrorsOnly)
                .SetCapacity(tweenersCapacity, sequencesCapacity);
        }
    }
}
