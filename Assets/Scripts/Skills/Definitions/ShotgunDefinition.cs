using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Skills
{
    [CreateAssetMenu(menuName = "SurvivalGame/Skills/Shotgun", fileName = "Shotgun")]
    public class ShotgunDefinition : SkillDefinition<ShotgunSkill>
    {
        [Tooltip("Shotgun fire rate multiplier per level")]
        public float[] fireRate = { 1f, 1.2f, 1.4f, 1.6f, 1.85f };
        [Tooltip("Shotgun shooting parameters: buckshot, spread, damage, range")]
        public ShooterConfig shooter;
        [Tooltip("Shotgun model with a Muzzle child - goes into the hand instead of the pistol")]
        public GameObject weaponPrefab;
    }
}
