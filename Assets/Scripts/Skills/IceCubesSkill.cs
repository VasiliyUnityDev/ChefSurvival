using System.Collections.Generic;
using SurvivalGame.Combat;
using SurvivalGame.Utils;
using UnityEngine;

namespace SurvivalGame.Skills
{
    /// <summary>Ice cubes: once per cooldown cubes fly from the chef at the nearest enemies, some of them freeze.</summary>
    public class IceCubesSkill : Skill<IceCubesDefinition>
    {
        private readonly List<Health> targets = new List<Health>();
        private float timer = 0.8f;
        private Vector3 sortFrom;

        protected override void OnLearned()
        {
            if (Config.prefab != null) PrefabPool.Prewarm(Config.prefab, 5, Host.Context.ProjectilesRoot);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f || Config.prefab == null) return;

            AreaQuery.Living(transform.position, Config.range, Host.EnemyMask, targets);
            if (targets.Count == 0) return;
            timer = Value(Config.cooldown);
            sortFrom = transform.position;
            targets.Sort(CompareDistance);
            Fire();
        }

        private int CompareDistance(Health a, Health b) =>
            (a.transform.position - sortFrom).sqrMagnitude.CompareTo((b.transform.position - sortFrom).sqrMagnitude);

        private void Fire()
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(Value(Config.count)));
            Vector3 origin = transform.position + Vector3.up * 0.9f;
            for (int i = 0; i < count; i++)
            {
                // Fewer enemies than cubes - the extra ones fly at the same targets with a small spread.
                Health target = targets[i % targets.Count];
                Vector3 aim = target.transform.position + Vector3.up * 0.4f - origin;
                if (i >= targets.Count) aim = Quaternion.Euler(0f, Random.Range(-12f, 12f), 0f) * aim;
                aim.y = 0f;
                var cube = PrefabPool.Spawn(Config.prefab, origin, Quaternion.LookRotation(aim), Host.Context.ProjectilesRoot);
                cube.Launch(aim, Config.speed, Config.range * 1.2f, Value(Config.damage), Value(Config.freezeChance), Value(Config.freezeDuration), Host.EnemyMask);
            }
        }
    }
}
