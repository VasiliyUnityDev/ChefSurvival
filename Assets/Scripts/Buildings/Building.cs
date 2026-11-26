using SurvivalGame.Core;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>Base building: knows its config and level. What changes with the level is decided by subclasses.</summary>
    public abstract class Building : MonoBehaviour
    {
        public BuildingConfig Config { get; private set; }
        public int Level { get; private set; }
        protected GameContext Context { get; private set; }

        public void Init(BuildingConfig config, GameContext context)
        {
            Config = config;
            Context = context;
        }

        public void SetLevel(int level)
        {
            Level = level;
            if (TryGetComponent(out BuildingTarget target) && Config != null) target.SetMaxHealth(Config.HealthFor(level));
            OnLevelChanged(level);
        }

        protected abstract void OnLevelChanged(int level);
    }
}
