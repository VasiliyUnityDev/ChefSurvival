using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>Shot parameters the shooter passes to the projectile.</summary>
    public struct ProjectileShot
    {
        public Vector3 Direction;
        public Vector3 TargetPoint;
        public float Speed;
        public float Damage;
        public LayerMask Mask;
        public float MaxDistance;
        public DamageSource Source;
        public DamageKind Kind;
    }
}
