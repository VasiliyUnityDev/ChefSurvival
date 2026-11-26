using SurvivalGame.Player;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>
    /// Second pistol: a pistol appears in the left hand and shoots the same target alternating with the right one.
    /// Levels raise the fire rate and damage of both pistols.
    /// </summary>
    public class SecondPistolSkill : Skill<SecondPistolDefinition>
    {
        private OffhandWeapon offhand;
        private float timer;

        protected override void OnLearned()
        {
            offhand = GetComponent<OffhandWeapon>();
            if (offhand != null) offhand.Equip();
            Host.Shooter.Fired += OnMainFired;
            OnLevelChanged();
        }

        protected override void OnLevelChanged()
        {
            Host.Shooter.FireRateMultiplier = Value(Config.fireRate);
            Host.Shooter.DamageMultiplier = Value(Config.damage);
        }

        private void OnDestroy()
        {
            if (Host == null || Host.Shooter == null) return;
            Host.Shooter.Fired -= OnMainFired;
            Host.Shooter.FireRateMultiplier = 1f;
            Host.Shooter.DamageMultiplier = 1f;
        }

        // The left gun fires between the right gun's shots - a right-left rhythm.
        private void OnMainFired(Combat.Health target, Vector3 direction) => timer = Interval * Config.offset;

        private float Interval => Host.Shooter.Config.fireInterval / Mathf.Max(0.05f, Host.Shooter.FireRateMultiplier);

        private void Update()
        {
            if (offhand == null || !Host.Shooter.HasTarget) return;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = Interval;
            if (Host.Shooter.FireFrom(offhand.Muzzle, Host.Shooter.CurrentTarget, Host.Shooter.DamageMultiplier))
                offhand.NotifyFired();
        }
    }
}
