using SurvivalGame.Data;
using SurvivalGame.Player;

namespace SurvivalGame.Skills
{
    /// <summary>Shotgun: replaces the pistol, fires a fan of buckshot. Levels raise the fire rate.</summary>
    public class ShotgunSkill : Skill<ShotgunDefinition>
    {
        private ShooterConfig previous;

        protected override void OnLearned()
        {
            previous = Host.Shooter.Config;
            Host.Shooter.SetConfig(Config.shooter);
            if (TryGetComponent(out MainWeapon weapon)) weapon.Replace(Config.weaponPrefab);
            OnLevelChanged();
        }

        protected override void OnLevelChanged() => Host.Shooter.FireRateMultiplier = Value(Config.fireRate);

        private void OnDestroy()
        {
            if (Host == null || Host.Shooter == null) return;
            Host.Shooter.FireRateMultiplier = 1f;
            if (previous != null) Host.Shooter.SetConfig(previous);
        }
    }
}
