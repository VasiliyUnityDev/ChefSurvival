using System;
using SurvivalGame.Combat;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>Shared scene references many systems need: pantry, chef, spawn groups, enemy layer.</summary>
    public class GameContext : MonoBehaviour
    {
        [SerializeField] private Targetable baseTarget;
        [SerializeField] private Transform projectilesRoot;
        [SerializeField] private Transform pickupsRoot;
        [SerializeField] private Transform effectsRoot;
        [SerializeField] private LayerMask enemyMask;
        [SerializeField] private WaveController waves;

        public Targetable Base => baseTarget;
        public Targetable Player { get; private set; }
        public Transform ProjectilesRoot => projectilesRoot;
        public Transform PickupsRoot => pickupsRoot;
        public Transform EffectsRoot => effectsRoot != null ? effectsRoot : projectilesRoot;
        public LayerMask EnemyMask => enemyMask;
        public WaveController Waves => waves;

        public event Action<Targetable> PlayerChanged;
        /// <summary>The pantry was built (or replaced) - enemies and path indicators retarget to it.</summary>
        public event Action<Targetable> BaseChanged;
        public event Action<EnemyBase> EnemyKilled;

        public void SetPlayer(Targetable player)
        {
            Player = player;
            PlayerChanged?.Invoke(player);
        }

        public void SetBase(Targetable target)
        {
            baseTarget = target;
            BaseChanged?.Invoke(target);
        }

        public void NotifyEnemyKilled(EnemyBase enemy) => EnemyKilled?.Invoke(enemy);
    }
}
