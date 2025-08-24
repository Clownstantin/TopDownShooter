using UnityEngine;

namespace Core
{
    public struct EnemySpawnedEvent : IGameEvent
    {
        public Vector3 Position;
        public string EnemyType;
    }
}
