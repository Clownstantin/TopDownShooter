using UnityEngine;

namespace Core
{
    public struct PlayerDeathEvent : IGameEvent
    {
        public Vector3 Position;
    }
}
