using UnityEngine;

namespace Core
{
    public struct EnemyKilledEvent : IGameEvent
    {
        public Vector3 Position;
        public int Score;
    }
}
