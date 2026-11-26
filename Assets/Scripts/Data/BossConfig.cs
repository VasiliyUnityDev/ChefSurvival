using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Boss parameters: everything a regular rat has plus an arcing acid volley.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Boss Config", fileName = "BossConfig")]
    public class BossConfig : EnemyConfig
    {
        [Header("Acid volley")]
        [Tooltip("Pause between volleys (random within the range), seconds")]
        public Vector2 volleyInterval = new Vector2(5f, 7f);
        [Tooltip("The first volley no sooner than this time after spawning")]
        [Min(0f)] public float firstVolleyDelay = 3f;
        [Tooltip("Projectiles per volley")]
        [Min(1)] public int shotsPerVolley = 3;
        [Tooltip("When the first projectile flies from the animation start (rearing up)")]
        [Min(0f)] public float windup = 0.5f;
        [Tooltip("Pause between projectiles of one volley (head nods)")]
        [Min(0f)] public float shotGap = 0.23f;
        [Tooltip("Full duration of the volley stop (animation length)")]
        [Min(0.1f)] public float volleyDuration = 1.5f;
        [Tooltip("Volley range: targets (chef, buildings) are searched within this radius")]
        [Min(1f)] public float volleyRange = 9f;
        [Tooltip("If there are no targets nearby the acid lands around the boss at this distance")]
        public Vector2 randomRange = new Vector2(2.5f, 5.5f);
        [Tooltip("Landing point spread around the target")]
        [Min(0f)] public float aimSpread = 1f;
        [Min(0f)] public float acidDamage = 60f;
        [Tooltip("Flight speed (horizontal) - the lower, the longer it flies and the easier to dodge")]
        [Min(0.5f)] public float acidSpeed = 6f;
        [Tooltip("Who the acid hits")]
        public LayerMask acidMask = (1 << 0) | (1 << 8);
    }
}
