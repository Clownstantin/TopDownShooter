using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Simple dependency injection container without external dependencies
    /// </summary>
    public class ServiceLocator : MonoBehaviour
    {
        private static ServiceLocator _instance;
        private readonly Dictionary<Type, object> _services = new();

        public static ServiceLocator Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<ServiceLocator>();
                    if (_instance == null)
                    {
                        GameObject go = new(nameof(ServiceLocator));
                        _instance = go.AddComponent<ServiceLocator>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
                Destroy(gameObject);
        }

        /// <summary>
        /// Register a service instance
        /// </summary>
        public static void Register<T>(T service) where T : class
        {
            Type type = typeof(T);
            if (Instance._services.ContainsKey(type))
            {
                Debug.LogWarning($"Service {type.Name} is already registered. Overwriting.");
            }
            Instance._services[type] = service;
        }

        /// <summary>
        /// Get a registered service
        /// </summary>
        public static T Get<T>() where T : class
        {
            Type type = typeof(T);
            if (Instance._services.TryGetValue(type, out object service))
                return service as T;

            Debug.LogError($"Service {type.Name} not found. Make sure it's registered.");
            return null;
        }

        /// <summary>
        /// Check if service is registered
        /// </summary>
        public static bool IsRegistered<T>() where T : class => Instance._services.ContainsKey(typeof(T));

        /// <summary>
        /// Unregister a service
        /// </summary>
        public static void Unregister<T>() where T : class
        {
            Type type = typeof(T);
            if (Instance._services.ContainsKey(type))
                Instance._services.Remove(type);
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _services.Clear();
        }
    }
}
