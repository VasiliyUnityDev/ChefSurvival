using SurvivalGame.Combat;
using SurvivalGame.Core;
using SurvivalGame.Economy;
using SurvivalGame.Skills;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Creates the chef at the spawn point and connects him to input, camera, wallet, skills and the context.</summary>
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerPrefab;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform playerParent;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CameraFollow cameraFollow;
        [SerializeField] private GameContext context;
        [SerializeField] private Wallet wallet;

        public PlayerMovement Player { get; private set; }

        public void SetSpawnPoint(Transform point) => spawnPoint = point;

        private void Start() => Spawn();

        public void Spawn()
        {
            Transform point = spawnPoint != null ? spawnPoint : transform;
            Player = Instantiate(playerPrefab, point.position, point.rotation, playerParent);
            Player.name = playerPrefab.name;
            Player.Init(input, cameraFollow != null ? cameraFollow.transform : null);

            if (Player.TryGetComponent(out AutoShooter shooter)) shooter.SetProjectileParent(context.ProjectilesRoot);
            if (Player.TryGetComponent(out SkillHost skills)) skills.Init(context);
            if (Player.TryGetComponent(out PickupCollector collector) && Player.TryGetComponent(out PlayerSetup setup))
                collector.Init(wallet, setup.Config.pickupRadius, setup.Config.magnetSpeed);

            if (cameraFollow != null) cameraFollow.SetTarget(Player.transform, true);
            if (Player.TryGetComponent(out Targetable target)) context.SetPlayer(target);
        }
    }
}
