using SurvivalGame.Combat;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Applies PlayerConfig to the chef components: health and shooting.</summary>
    public class PlayerSetup : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        public PlayerConfig Config => config;

        private void Awake()
        {
            if (TryGetComponent(out Health health)) health.Init(config.maxHealth);
            if (TryGetComponent(out AutoShooter shooter) && config.shooter != null) shooter.SetConfig(config.shooter);
        }
    }
}
