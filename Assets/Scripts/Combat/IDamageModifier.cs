namespace SurvivalGame.Combat
{
    /// <summary>Changes incoming damage (marks, shields, vulnerabilities). Registers in Health.</summary>
    public interface IDamageModifier
    {
        float Modify(float amount, DamageSource source);
    }
}
