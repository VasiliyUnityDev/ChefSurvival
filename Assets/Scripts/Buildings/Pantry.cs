using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>Pantry: once built it becomes the enemy target (base) and gives coins every morning.</summary>
    [RequireComponent(typeof(Targetable))]
    public class Pantry : Mine
    {
        protected override void OnLevelChanged(int level)
        {
            base.OnLevelChanged(level);
            if (Context != null && Context.Base == null) Context.SetBase(GetComponent<Targetable>());
        }
    }
}
