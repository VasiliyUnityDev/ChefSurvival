using DamageNumbersPro;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Data
{
    /// <summary>Hit feedback settings: damage numbers, hit flash, death animation.</summary>
    [CreateAssetMenu(menuName = "SurvivalGame/Feedback Config", fileName = "FeedbackConfig")]
    public class FeedbackConfig : ScriptableObject
    {
        [Header("Damage numbers")]
        [Tooltip("DamageNumbersPro prefab with pooling enabled")]
        public DamageNumber damageNumberPrefab;
        [Tooltip("Height above the top of the enemy")]
        [Min(0f)] public float numberHeight = 0.4f;
        [Min(0f)] public float numberSpread = 0.35f;
        public Color playerColor = Color.white;
        public Color towerColor = new Color(1f, 0.85f, 0.4f);
        public Color skillColor = new Color(0.55f, 0.85f, 1f);
        [Tooltip("Critical hit")]
        public Color critColor = new Color(1f, 0.18f, 0.12f);
        [Min(0.1f)] public float critScale = 1.35f;
        [Tooltip("Oil damage")]
        public Color oilColor = new Color(1f, 0.9f, 0.15f);
        [Tooltip("Burn damage")]
        public Color fireColor = new Color(1f, 0.55f, 0.1f);

        [Header("Hit flash")]
        public Color hitColor = new Color(1f, 0.12f, 0.08f);
        [Min(0.01f)] public float hitFlashDuration = 0.08f;

        [Header("Death")]
        public Color deathColor = new Color(0.04f, 0.04f, 0.05f);
        [Min(0.05f)] public float deathDuration = 0.5f;
        [Tooltip("How far the enemy is knocked back")]
        [Min(0f)] public float deathDistance = 2.2f;
        [Min(0f)] public float deathJumpPower = 1.2f;
        [Tooltip("Backward tilt when falling, degrees")]
        public float deathTilt = -100f;
        [Min(0f)] public float deathShrinkDuration = 0.2f;

        public Color ColorFor(DamageSource source, DamageKind kind)
        {
            if (kind == DamageKind.Critical) return critColor;
            if (kind == DamageKind.Oil) return oilColor;
            if (kind == DamageKind.Fire) return fireColor;
            return ColorFor(source);
        }

        public Color ColorFor(DamageSource source)
        {
            switch (source)
            {
                case DamageSource.Tower: return towerColor;
                case DamageSource.Skill: return skillColor;
                default: return playerColor;
            }
        }
    }
}
