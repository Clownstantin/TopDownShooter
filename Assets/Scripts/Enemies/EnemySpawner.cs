using System.Collections;
using Core.Player;
using UnityEngine;

namespace Core.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private EnemySpawnConfig _spawnConfig;
        [SerializeField] private Transform _playerTransform;

        private PoolManager _poolManager;
        private EventSystem _eventSystem;
        private GameManager _gameManager;
        private float _currentSpawnRate;
        private Coroutine _spawnCoroutine;
        private int _currentEnemyCount;

        private void Start()
        {
            // Get services
            _poolManager = ServiceLocator.Get<PoolManager>();
            _eventSystem = ServiceLocator.Get<EventSystem>();
            _gameManager = ServiceLocator.Get<GameManager>();

            // Find player if not assigned
            if (_playerTransform == null)
            {
                PlayerController player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                    _playerTransform = player.transform;
            }

            _currentSpawnRate = _spawnConfig.InitialSpawnRate;

            CreateEnemyPools();

            _eventSystem?.Subscribe<EnemyKilledEvent>(OnEnemyKilled);

            StartSpawning();
        }

        private void OnDestroy()
        {
            _eventSystem?.Unsubscribe<EnemyKilledEvent>(OnEnemyKilled);
            StopSpawning();
        }

        public void StartSpawning()
        {
            if (_spawnCoroutine != null)
                StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = StartCoroutine(SpawnEnemies());
        }

        public void StopSpawning()
        {
            if (_spawnCoroutine != null)
            {
                StopCoroutine(_spawnCoroutine);
                _spawnCoroutine = null;
            }
        }

        public void SetSpawnRateMultiplier(float multiplier) => _currentSpawnRate = _spawnConfig.InitialSpawnRate * multiplier;

        public int GetCurrentEnemyCount() => _currentEnemyCount;

        private IEnumerator SpawnEnemies()
        {
            while (_gameManager != null && _gameManager.IsGameRunning)
            {
                if (_currentEnemyCount < _spawnConfig.MaxEnemies && _playerTransform != null)
                    SpawnRandomEnemy();

                // Increase spawn rate over time
                _currentSpawnRate += _spawnConfig.SpawnRateIncrease * Time.deltaTime;

                yield return new WaitForSeconds(1f / _currentSpawnRate);
            }
        }

        private void SpawnRandomEnemy()
        {
            if (_spawnConfig == null)
                return;

            // Choose random enemy type based on weights
            BaseEnemy enemyPrefab = _spawnConfig.ChooseRandomEnemy();
            if (enemyPrefab == null)
                return;

            // Get spawn position
            Vector3 spawnPosition = GetRandomSpawnPosition();

            // Spawn enemy
            BaseEnemy enemy = null;
            string poolName = $"{enemyPrefab.GetType().Name}_Pool";

            if (_poolManager != null)
            {
                enemy = _poolManager.GetFromPool<BaseEnemy>(poolName);
            }

            if (enemy == null)
            {
                enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                enemy.transform.position = spawnPosition;
            }

            // Initialize enemy
            enemy.Initialize(_playerTransform);
            _currentEnemyCount++;

            // Publish spawn event
            EnemySpawnedEvent spawnEvent = new()
            {
                Position = spawnPosition,
                EnemyType = enemy.GetType().Name
            };
            _eventSystem?.Publish(spawnEvent);
        }

        private Vector3 GetRandomSpawnPosition()
        {
            if (_playerTransform == null)
                return Vector3.zero;

            Vector3 playerPosition = _playerTransform.position;
            Vector3 spawnPosition;
            int attempts = 0;
            const int maxAttempts = 20;

            do
            {
                // Generate random position in a circle around player
                Vector2 randomCircle = Random.insideUnitCircle.normalized * _spawnConfig.SpawnRadius;
                spawnPosition = playerPosition + new Vector3(randomCircle.x, 0f, randomCircle.y);
                attempts++;
            }
            while (Vector3.Distance(spawnPosition, playerPosition) < _spawnConfig.MinSpawnDistance && attempts < maxAttempts);

            return spawnPosition;
        }

        private void OnEnemyKilled(EnemyKilledEvent eventData) => _currentEnemyCount = Mathf.Max(0, _currentEnemyCount - 1);

        private void CreateEnemyPools()
        {
            if (_poolManager == null || _spawnConfig == null)
                return;

            foreach (EnemySpawnData data in _spawnConfig.EnemySpawnData)
                if (data.prefab != null)
                {
                    string poolName = $"{data.prefab.GetType().Name}_Pool";
                    _poolManager.CreatePool(poolName, data.prefab, data.poolSize);
                }
        }
    }
}