using System;
using System.Collections.Generic;
using SurvivalGame.Core;
using SurvivalGame.Economy;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>Prepares all pads and tracks which one the chef is standing on (daytime only).</summary>
    public class BuildingSystem : MonoBehaviour
    {
        [SerializeField] private Transform padsRoot;
        [SerializeField] private Wallet wallet;
        [SerializeField] private WaveController waves;
        [SerializeField] private GameContext context;

        private readonly List<BuildPad> pads = new List<BuildPad>();

        public BuildPad ActivePad { get; private set; }

        public event Action<BuildPad> ActivePadChanged;
        /// <summary>A building was built or upgraded on some pad.</summary>
        public event Action AnyPadChanged;

        public void SetPadsRoot(Transform root) => padsRoot = root;

        private void Start()
        {
            pads.AddRange(padsRoot.GetComponentsInChildren<BuildPad>());
            foreach (var pad in pads)
            {
                pad.Init(wallet, waves, context);
                pad.Changed += () => AnyPadChanged?.Invoke();
            }
        }

        private void Update()
        {
            BuildPad current = FindPadUnderPlayer();
            if (current == ActivePad) return;
            ActivePad = current;
            ActivePadChanged?.Invoke(current);
        }

        private BuildPad FindPadUnderPlayer()
        {
            if (!waves.IsDay || context.Player == null || !context.Player.IsAlive) return null;
            Vector3 position = context.Player.Position;
            foreach (var pad in pads)
                if (!pad.IsLocked && pad.Contains(position)) return pad;
            return null;
        }
    }
}
