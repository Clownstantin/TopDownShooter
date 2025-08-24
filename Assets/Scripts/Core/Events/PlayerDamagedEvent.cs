using UnityEngine;

namespace Core
{
    // Game Events
    public struct PlayerDamagedEvent : IGameEvent
    {
        public int Damage;
        public Vector3 Position;
    }
}
