using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Utils
{
    /// <summary>Pooled object tag: knows which pool to return to.</summary>
    [DisallowMultipleComponent]
    public sealed class PooledObject : MonoBehaviour
    {
        internal Stack<PooledObject> Owner;
        internal bool InPool;
    }

    /// <summary>
    /// Pools per prefab: Spawn takes a disabled instance (or creates a new one), Despawn disables and returns it.
    /// Despawn simply destroys an object without a pool - so projectile code works both with and without the pool.
    /// </summary>
    public static class PrefabPool
    {
        private static readonly Dictionary<GameObject, Stack<PooledObject>> Pools = new Dictionary<GameObject, Stack<PooledObject>>();

        // With Domain Reload disabled statics survive a Play restart - clear them manually.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Pools.Clear();

        public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent) where T : Component
        {
            Stack<PooledObject> pool = PoolFor(prefab.gameObject);
            PooledObject item = null;
            // Instances may have been destroyed with the scene - skip empty references.
            while (pool.Count > 0 && item == null) item = pool.Pop();

            if (item == null)
            {
                T created = Object.Instantiate(prefab, position, rotation, parent);
                item = created.gameObject.AddComponent<PooledObject>();
                item.Owner = pool;
                return created;
            }

            item.InPool = false;
            Transform t = item.transform;
            if (t.parent != parent) t.SetParent(parent, false);
            t.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            return item.GetComponent<T>();
        }

        /// <summary>Create instances in advance so there are no first Instantiate calls in battle.</summary>
        public static void Prewarm<T>(T prefab, int count, Transform parent) where T : Component
        {
            Stack<PooledObject> pool = PoolFor(prefab.gameObject);
            for (int i = pool.Count; i < count; i++)
            {
                T created = Object.Instantiate(prefab, parent);
                var item = created.gameObject.AddComponent<PooledObject>();
                item.Owner = pool;
                item.InPool = true;
                created.gameObject.SetActive(false);
                pool.Push(item);
            }
        }

        public static void Despawn(Component component)
        {
            if (component == null) return;
            if (!component.TryGetComponent(out PooledObject item) || item.Owner == null)
            {
                Object.Destroy(component.gameObject);
                return;
            }
            if (item.InPool) return;
            item.InPool = true;
            item.gameObject.SetActive(false);
            item.Owner.Push(item);
        }

        private static Stack<PooledObject> PoolFor(GameObject prefab)
        {
            if (!Pools.TryGetValue(prefab, out var pool)) Pools[prefab] = pool = new Stack<PooledObject>();
            return pool;
        }
    }
}
