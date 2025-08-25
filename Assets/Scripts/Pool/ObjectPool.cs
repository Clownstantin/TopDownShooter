using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class ObjectPool<T> where T : Component
    {
        private readonly Queue<T> _pool = new();
        private readonly T _prefab;
        private readonly Transform _parent;

        public int PoolSize => _pool.Count;

        public ObjectPool(T prefab, int initialSize = 10, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;

            _pool = new Queue<T>(initialSize);
        }

        public T Get()
        {
            if (_pool.Count > 0)
            {
                T obj = _pool.Dequeue();
                obj.gameObject.SetActive(true);
                return obj;
            }

            T newObj = Object.Instantiate(_prefab, _parent);
            _pool.Enqueue(newObj);
            return newObj;
        }

        public void Return(T obj)
        {
            if (obj != null)
            {
                obj.gameObject.SetActive(false);
                _pool.Enqueue(obj);
            }
        }

        public void Clear()
        {
            while (_pool.Count > 0)
            {
                T obj = _pool.Dequeue();
                if (obj != null)
                    Object.Destroy(obj.gameObject);
            }
        }
    }
}