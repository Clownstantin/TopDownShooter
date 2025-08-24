using UnityEngine;

namespace Core.Enemies
{
    [CreateAssetMenu(fileName = FileName, menuName = Strings.RootPath + FileName)]
    public class EnemySpawnConfig : ScriptableObject
    {
        private const string FileName = nameof(EnemySpawnConfig);

        [Header("Spawn Settings")]
        [field: SerializeField] public float SpawnRadius { get; private set; } = 15f;
        [field: SerializeField] public float MinSpawnDistance { get; private set; } = 8f;
        [field: SerializeField] public float InitialSpawnRate { get; private set; } = 2f;
        [field: SerializeField] public float SpawnRateIncrease { get; private set; } = 0.1f;
        [field: SerializeField] public int MaxEnemies { get; private set; } = 20;

        [Header("Enemy Data")]
        [field: SerializeField] public EnemySpawnData[] EnemySpawnData { get; private set; }

        public BaseEnemy ChooseRandomEnemy()
        {
            if (EnemySpawnData == null || EnemySpawnData.Length == 0)
                return null;

            // Calculate total weight
            float totalWeight = 0f;
            foreach (EnemySpawnData data in EnemySpawnData)
                totalWeight += data.weight;

            // Handle equal weights if all weights are 0
            if (totalWeight <= 0f)
                return EnemySpawnData[Random.Range(0, EnemySpawnData.Length)].prefab;

            // Weighted selection
            float randomValue = Random.Range(0f, totalWeight);
            float currentWeight = 0f;

            foreach (EnemySpawnData data in EnemySpawnData)
            {
                currentWeight += data.weight;
                if (randomValue <= currentWeight)
                    return data.prefab;
            }

            return EnemySpawnData[0].prefab; // Fallback
        }
    }
}