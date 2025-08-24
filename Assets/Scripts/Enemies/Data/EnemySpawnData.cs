using UnityEngine;

namespace Core.Enemies
{
    [System.Serializable]
    public struct EnemySpawnData
    {
        public BaseEnemy prefab;
        [Range(0f, 100f)] public float weight;
        public int poolSize;
    }
}