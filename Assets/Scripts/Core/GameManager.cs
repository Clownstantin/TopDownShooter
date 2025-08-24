using UnityEngine;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        [Header("Game Settings")]
        [SerializeField] private int _playerLives = 3;
        [SerializeField] private float _gameTime = 0f;

        private EventSystem _eventSystem;
        private PoolManager _poolManager;
        private InputManager _inputManager;
        private bool _isGameRunning = false;
        private int _currentScore = 0;

        public static GameManager Instance { get; private set; }

        public bool IsGameRunning => _isGameRunning;
        public int CurrentScore => _currentScore;
        public float GameTime => _gameTime;
        public int PlayerLives => _playerLives;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeCore();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeCore()
        {
            // Initialize core systems
            _eventSystem = new EventSystem();
            _poolManager = gameObject.AddComponent<PoolManager>();
            _inputManager = gameObject.AddComponent<InputManager>();
            gameObject.AddComponent<ServiceLocator>();

            // Register services
            ServiceLocator.Register(_eventSystem);
            ServiceLocator.Register<IInputHandler>(_inputManager);
            ServiceLocator.Register(_poolManager);
            ServiceLocator.Register(this);

            // Subscribe to game events
            _eventSystem.Subscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            _eventSystem.Subscribe<PlayerDeathEvent>(OnPlayerDeath);
            _eventSystem.Subscribe<EnemyKilledEvent>(OnEnemyKilled);

            Debug.Log("Core systems initialized successfully");
        }

        private void Start() => StartGame();

        private void Update()
        {
            if (_isGameRunning)
                _gameTime += Time.deltaTime;
        }

        public void StartGame()
        {
            _isGameRunning = true;
            _gameTime = 0f;
            _currentScore = 0;
            _playerLives = 3;

            Debug.Log("Game Started");
        }

        public void EndGame()
        {
            _isGameRunning = false;

            GameOverEvent gameOverEvent = new()
            {
                FinalScore = _currentScore,
                SurvivalTime = _gameTime
            };

            _eventSystem.Publish(gameOverEvent);
            Debug.Log($"Game Over! Score: {_currentScore}, Time: {_gameTime:F2}s");
        }

        private void OnPlayerDamaged(PlayerDamagedEvent eventData)
        {
            _playerLives -= eventData.Damage;
            Debug.Log($"Player damaged! Lives remaining: {_playerLives}");

            if (_playerLives <= 0)
            {
                PlayerDeathEvent deathEvent = new() { Position = eventData.Position };
                _eventSystem.Publish(deathEvent);
            }
        }

        private void OnPlayerDeath(PlayerDeathEvent eventData) => EndGame();

        private void OnEnemyKilled(EnemyKilledEvent eventData)
        {
            _currentScore += eventData.Score;
            Debug.Log($"Enemy killed! Score: {_currentScore}");
        }

        private void OnDestroy() => _eventSystem?.Clear();
    }
}