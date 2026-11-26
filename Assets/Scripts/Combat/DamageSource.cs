namespace SurvivalGame.Combat
{
    /// <summary>Who dealt the damage. Needed by skills and statuses that boost damage from a specific source.</summary>
    public enum DamageSource
    {
        Player,
        Tower,
        Skill,
        Enemy
    }
}
