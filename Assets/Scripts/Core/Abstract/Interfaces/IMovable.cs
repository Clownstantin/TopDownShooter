using UnityEngine;

namespace Core
{
    public interface IMovable
    {
        void Move(Vector2 direction);
        float MoveSpeed { get; }
        Vector2 Position { get; }
        Vector3 GetPosition3D();
    }
}