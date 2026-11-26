namespace SurvivalGame.Combat
{
    /// <summary>Anything that can take damage.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(float amount, DamageSource source, DamageKind kind = DamageKind.Normal);
    }
}
