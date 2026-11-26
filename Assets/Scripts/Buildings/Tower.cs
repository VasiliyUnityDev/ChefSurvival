using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>Tower: shoots on its own through AutoShooter, gets new shooting parameters and grows with the level.</summary>
    [RequireComponent(typeof(AutoShooter))]
    public class Tower : Building
    {
        private static readonly List<Tower> all = new List<Tower>();

        [SerializeField] private Transform body;
        [SerializeField] private Transform head;
        [SerializeField, Min(0f)] private float heightPerLevel = 0.5f;

        private Vector3 bodyScale;
        private float headOffset;

        public static IReadOnlyList<Tower> All => all;
        public AutoShooter Shooter { get; private set; }

        private void Awake()
        {
            Shooter = GetComponent<AutoShooter>();
            if (body != null) bodyScale = body.localScale;
            if (body != null && head != null) headOffset = head.localPosition.y - body.localPosition.y - body.localScale.y;
        }

        private void OnEnable() => all.Add(this);
        private void OnDisable() => all.Remove(this);

        protected override void OnLevelChanged(int level)
        {
            if (Config is TowerConfig towerConfig) Shooter.SetConfig(towerConfig.ForLevel(level));
            if (Context != null) Shooter.SetProjectileParent(Context.ProjectilesRoot);
            Grow(level);
        }

        private void Grow(int level)
        {
            if (body == null) return;
            Vector3 scale = bodyScale;
            scale.y += heightPerLevel * (level - 1);
            body.localScale = scale;
            body.localPosition = new Vector3(body.localPosition.x, scale.y, body.localPosition.z);
            if (head != null) head.localPosition = new Vector3(head.localPosition.x, scale.y * 2f + headOffset, head.localPosition.z);
        }
    }
}
