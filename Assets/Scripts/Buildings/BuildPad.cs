using System;
using System.Collections.Generic;
using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Data;
using SurvivalGame.Economy;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>
    /// Building pad. Empty - one of the allowed buildings can be built.
    /// Built - the building can be upgraded up to the maximum level. One-off payment.
    /// </summary>
    public class BuildPad : MonoBehaviour
    {
        [SerializeField] private List<BuildingConfig> options = new List<BuildingConfig>();
        [SerializeField, Min(0.1f)] private float triggerRadius = 1.6f;
        [Tooltip("The pad opens only when something is built on this pad (e.g. the pantry)")]
        [SerializeField] private BuildPad requires;
        [Tooltip("The pad opens after this many nights are survived (0 - from the start)")]
        [SerializeField, Min(0)] private int unlockAfterNight;
        [Tooltip("What to hide while the pad is locked (the pad ring). The label is hidden by BuildPadView")]
        [SerializeField] private GameObject[] hiddenWhileLocked;

        private Wallet wallet;
        private WaveController waves;
        private GameContext context;
        private GameObject ruin;

        public IReadOnlyList<BuildingConfig> Options => options;
        public Building Building { get; private set; }
        public BuildingConfig Built => Building != null ? Building.Config : null;
        public bool IsEmpty => Building == null;
        public int Level => IsEmpty ? 0 : Building.Level;
        public bool IsMaxed => !IsEmpty && Level >= Built.MaxLevel;
        public int UpgradeCost => IsEmpty || IsMaxed ? 0 : Built.CostFor(Level + 1);
        public bool IsBuildTime => waves == null || waves.IsDay;
        public bool IsLocked => (requires != null && requires.IsEmpty) || (waves != null && waves.WaveIndex < unlockAfterNight);
        public float TriggerRadius => triggerRadius;
        /// <summary>What is built on an empty pad (each pad has one building type).</summary>
        public BuildingConfig Planned => options.Count > 0 ? options[0] : null;
        public int BuildCost => Planned != null ? Planned.CostFor(1) : 0;
        /// <summary>Coins already paid (arrived at the pad).</summary>
        public int Paid { get; private set; }
        /// <summary>Coins flying to the pad.</summary>
        public int Pending { get; private set; }
        /// <summary>How many coins still have to be sent.</summary>
        public int ToSend => IsEmpty ? Mathf.Max(0, BuildCost - Paid - Pending) : 0;
        /// <summary>How much is left to pay (for the price tag).</summary>
        public int Remaining => IsEmpty ? Mathf.Max(0, BuildCost - Paid) : 0;
        public bool CanPay => IsEmpty && !IsLocked && IsBuildTime && Planned != null;

        public event Action Changed;
        /// <summary>Any pad got a building (paid in full) or an upgrade: for sounds and effects.</summary>
        public static event Action<BuildPad> AnyBuilt;
        public static event Action<BuildPad> AnyUpgraded;
        /// <summary>Player wallet (null until Init).</summary>
        public Wallet Wallet => wallet;

        public void Init(Wallet playerWallet, WaveController waveController, GameContext gameContext)
        {
            wallet = playerWallet;
            waves = waveController;
            context = gameContext;
            waves.PhaseChanged += OnPhaseChanged;
            if (requires != null) requires.Changed += OnRequirementChanged;
            ApplyLock(false);
            Changed?.Invoke();
        }

        private void OnDestroy()
        {
            if (waves != null) waves.PhaseChanged -= OnPhaseChanged;
            if (requires != null) requires.Changed -= OnRequirementChanged;
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            if (phase == GamePhase.Day)
            {
                Restore();
                ApplyLock(true); // a night was survived - new pads may open
            }
            Changed?.Invoke();
        }

        private void OnRequirementChanged()
        {
            ApplyLock(true);
            Changed?.Invoke();
        }

        private void ApplyLock(bool animate)
        {
            if (hiddenWhileLocked == null) return;
            foreach (var go in hiddenWhileLocked)
            {
                if (go == null || go.activeSelf == !IsLocked) continue;
                go.SetActive(!IsLocked);
                if (!animate || IsLocked) continue;
                Vector3 size = go.transform.localScale;
                go.transform.localScale = Vector3.zero;
                go.transform.DOScale(size, 0.4f).SetEase(Ease.OutBack).SetLink(go);
            }
        }

        public bool Contains(Vector3 point)
        {
            Vector3 delta = point - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= triggerRadius * triggerRadius;
        }

        /// <summary>Coins flew off to the pad (already taken from the wallet).</summary>
        public void Reserve(int amount) => Pending += Mathf.Max(0, amount);

        /// <summary>Coins arrived. When the whole price is paid the building appears.</summary>
        public void Deposit(int amount)
        {
            Pending = Mathf.Max(0, Pending - amount);
            Paid += Mathf.Max(0, amount);
            if (IsEmpty && Planned != null && Paid >= BuildCost && Pending == 0)
            {
                Paid = 0;
                Build(Planned);
                return;
            }
            Changed?.Invoke();
        }

        public bool TryBuild(BuildingConfig config)
        {
            if (IsLocked || !IsEmpty || !IsBuildTime || !options.Contains(config) || !wallet.TrySpend(config.CostFor(1))) return false;
            Build(config);
            return true;
        }

        private void Build(BuildingConfig config)
        {

            Building = Instantiate(config.prefab, transform.position, transform.rotation, transform);
            Building.Init(config, context);
            Building.SetLevel(1);
            if (Building.TryGetComponent(out BuildingTarget target)) target.Destroyed += OnBuildingDestroyed;
            PlayAppear(Building.gameObject);
            Changed?.Invoke();
            AnyBuilt?.Invoke(this);
        }

        public bool TryUpgrade()
        {
            if (IsEmpty || IsMaxed || !IsBuildTime || !wallet.TrySpend(UpgradeCost)) return false;

            Building.SetLevel(Level + 1);
            AnyUpgraded?.Invoke(this);
            Building.transform.DOKill(true);
            Building.transform.DOPunchScale(Vector3.one * 0.2f, 0.35f, 6, 0.6f).SetLink(Building.gameObject);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Rats destroyed the building: it disappears until morning (the level is kept).</summary>
        private void OnBuildingDestroyed(BuildingTarget target)
        {
            if (Building == null || target.gameObject != Building.gameObject) return;
            GameObject go = Building.gameObject;
            go.transform.DOKill();
            if (Built.ruinPrefab != null)
            {
                go.SetActive(false);
                ruin = Instantiate(Built.ruinPrefab, go.transform.position, go.transform.rotation, transform);
                ruin.transform.DOPunchScale(new Vector3(0.15f, -0.2f, 0.15f), 0.35f, 6, 0.5f).SetLink(ruin);
                return;
            }
            go.transform.DOScale(0f, 0.3f).SetEase(Ease.InBack).SetLink(go).OnComplete(() => go.SetActive(false));
        }

        /// <summary>Building appearance: assembly piece by piece if it has parts, otherwise a "pop".</summary>
        private static void PlayAppear(GameObject go)
        {
            go.transform.DOKill();
            if (go.TryGetComponent(out AssembleAnimation assemble))
            {
                go.transform.localScale = Vector3.one;
                assemble.Play();
                return;
            }
            go.transform.localScale = Vector3.zero;
            go.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(go);
        }

        /// <summary>The night is over: a destroyed building comes back, health is restored.</summary>
        private void Restore()
        {
            if (Building == null) return;
            GameObject go = Building.gameObject;
            bool wasRuined = !go.activeSelf;
            if (ruin != null)
            {
                Destroy(ruin);
                ruin = null;
            }
            if (wasRuined)
            {
                go.SetActive(true);
                PlayAppear(go);
            }
            else
            {
                go.transform.DOKill();
                go.transform.localScale = Vector3.one;
            }
            Building.SetLevel(Building.Level);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
        }
    }
}
