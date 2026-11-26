using SurvivalGame.Buildings;
using SurvivalGame.Data;
using SurvivalGame.Enemies;
using SurvivalGame.Meta;
using SurvivalGame.Player;
using UnityEngine;

namespace SurvivalGame.Level
{
    /// <summary>
    /// Spawns the location of the chapter chosen in the menu (or the first one) before anything else starts,
    /// and wires it to the player spawner, the wave spawner and the building system.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class LocationLoader : MonoBehaviour
    {
        [SerializeField] private ChapterListConfig chapters;
        [Tooltip("Used when the chapter has no location of its own")]
        [SerializeField] private Location fallback;
        [SerializeField] private Transform parent;
        [SerializeField] private PlayerSpawner playerSpawner;
        [SerializeField] private WaveSpawner waveSpawner;
        [SerializeField] private BuildingSystem buildings;

        public Location Current { get; private set; }

        private void Awake()
        {
            Location prefab = PickPrefab(MetaProgress.SelectedChapter);
            Current = Instantiate(prefab, Vector3.zero, Quaternion.identity, parent);
            Current.name = prefab.name;

            playerSpawner.SetSpawnPoint(Current.PlayerSpawn);
            waveSpawner.SetLocation(Current.BaseCenter, Current.SpawnZones, Current.Waves);
            buildings.SetPadsRoot(Current.PadsRoot);
        }

        private Location PickPrefab(int chapter)
        {
            if (chapters != null && chapters.chapters.Count > 0)
            {
                int index = Mathf.Clamp(chapter, 0, chapters.chapters.Count - 1);
                for (int i = index; i >= 0; i--)  // a chapter without a location uses the closest previous one
                    if (chapters.chapters[i].location != null) return chapters.chapters[i].location;
            }
            return fallback;
        }
    }
}
