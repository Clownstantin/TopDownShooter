using System;
using System.Collections.Generic;

namespace Core
{
    /// <summary>
    /// Event system for decoupled communication between game systems
    /// </summary>
    public class EventSystem
    {
        private readonly Dictionary<Type, List<Delegate>> _eventHandlers = new();

        /// <summary>
        /// Subscribe to an event
        /// </summary>
        public void Subscribe<T>(Action<T> handler) where T : IGameEvent
        {
            Type eventType = typeof(T);

            if (!_eventHandlers.ContainsKey(eventType))
                _eventHandlers[eventType] = new List<Delegate>();

            _eventHandlers[eventType].Add(handler);
        }

        /// <summary>
        /// Unsubscribe from an event
        /// </summary>
        public void Unsubscribe<T>(Action<T> handler) where T : IGameEvent
        {
            Type eventType = typeof(T);

            if (_eventHandlers.ContainsKey(eventType))
            {
                _eventHandlers[eventType].Remove(handler);

                if (_eventHandlers[eventType].Count == 0)
                    _eventHandlers.Remove(eventType);
            }
        }

        /// <summary>
        /// Publish an event to all subscribers
        /// </summary>
        public void Publish<T>(T eventData) where T : IGameEvent
        {
            Type eventType = typeof(T);

            if (_eventHandlers.ContainsKey(eventType))
            {
                List<Delegate> handlers = _eventHandlers[eventType];
                for (int i = handlers.Count - 1; i >= 0; i--)
                    ((Action<T>)handlers[i])?.Invoke(eventData);
            }
        }

        public void Clear() => _eventHandlers.Clear();
    }
}