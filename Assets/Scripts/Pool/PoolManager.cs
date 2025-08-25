using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class PoolManager : MonoBehaviour
    {
        private readonly Dictionary<string, object> _pools = new();

        public ObjectPool<T> CreatePool<T>(string poolName, T prefab, int initialSize = 10) where T : Component
        {
            if (_pools.ContainsKey(poolName))
            {
                Debug.LogWarning($"Pool {poolName} already exists. Returning existing pool.");
                return _pools[poolName] as ObjectPool<T>;
            }

            Transform parent = new GameObject(poolName).transform;
            ObjectPool<T> pool = new(prefab, initialSize, parent);
            _pools[poolName] = pool;
            return pool;
        }

        public ObjectPool<T> GetPool<T>(string poolName) where T : Component
        {
            if (_pools.TryGetValue(poolName, out object pool))
                return pool as ObjectPool<T>;

            Debug.LogError($"Pool {poolName} not found.");
            return null;
        }

        public T GetFromPool<T>(string poolName) where T : Component
        {
            var pool = GetPool<T>(poolName);
            return pool?.Get();
        }

        public void ReturnToPool<T>(string poolName, T obj) where T : Component
        {
            var pool = GetPool<T>(poolName);
            pool?.Return(obj);
        }

        public void ClearAllPools()
        {
            foreach (object pool in _pools.Values)
                if (pool is ObjectPool<Component> componentPool)
                    componentPool.Clear();

            _pools.Clear();
        }

        private void OnDestroy() => ClearAllPools();
    }
}