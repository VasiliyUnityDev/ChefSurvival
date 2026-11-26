using System.Collections.Generic;
using SurvivalGame.Data;
using SurvivalGame.Enemies;
using UnityEngine;

namespace SurvivalGame.Level
{
    /// <summary>
    /// Root of a location prefab: the room, its navmesh, build pads and enemy exits.
    /// Tells the scene systems where the chef starts, where the base is and where the rats come from.
    /// </summary>
    public class Location : MonoBehaviour
    {
        [SerializeField] private Transform playerSpawn;
        [SerializeField] private Transform baseCenter;
        [SerializeField] private Transform padsRoot;
        [SerializeField] private List<SpawnZone> spawnZones = new List<SpawnZone>();
        [Tooltip("Optional: own wave set for this location (empty - the scene default)")]
        [SerializeField] private WaveSetConfig waves;

        public Transform PlayerSpawn => playerSpawn;
        public Transform BaseCenter => baseCenter;
        public Transform PadsRoot => padsRoot;
        public IReadOnlyList<SpawnZone> SpawnZones => spawnZones;
        public WaveSetConfig Waves => waves;
    }
}
