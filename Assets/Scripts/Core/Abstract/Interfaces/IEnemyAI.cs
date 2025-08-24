using UnityEngine;

namespace Core
{
    public interface IEnemyAI
    {
        void Initialize(Transform target);
        void UpdateAI();
        Transform Target { get; }
        float DetectionRange { get; }
    }
}