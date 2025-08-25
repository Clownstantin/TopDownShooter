using UnityEngine;
using UnityEngine.UI;

namespace Core.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("HUD Elements")]
        [SerializeField] private Slider _healthBar;
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _weaponText;
        [SerializeField] private Text _gameTimeText;
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private Text _finalScoreText;
        [SerializeField] private Button _restartButton;

        private GameManager _gameManager;
        private Player.PlayerController _player;
        private EventSystem _eventSystem;

        private void Start()
        {
            // Get services
            _gameManager = ServiceLocator.Get<GameManager>();
            _eventSystem = ServiceLocator.Get<EventSystem>();

            // Find player
            _player = FindFirstObjectByType<Player.PlayerController>();

            // Subscribe to events
            _eventSystem?.Subscribe<GameOverEvent>(OnGameOver);

            // Setup restart button
            if (_restartButton != null)
                _restartButton.onClick.AddListener(RestartGame);

            // Hide game over panel initially
            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(false);
        }

        private void Update() => UpdateHUD();

        private void OnDestroy() => _eventSystem?.Unsubscribe<GameOverEvent>(OnGameOver);

        private void UpdateHUD()
        {
            if (_gameManager == null) return;

            // Update score
            if (_scoreText != null)
                _scoreText.text = $"Score: {_gameManager.CurrentScore}";

            // Update game time
            if (_gameTimeText != null)
            {
                int minutes = Mathf.FloorToInt(_gameManager.GameTime / 60f);
                int seconds = Mathf.FloorToInt(_gameManager.GameTime % 60f);
                _gameTimeText.text = $"Time: {minutes:00}:{seconds:00}";
            }

            // Update health bar
            if (_player != null && _healthBar != null)
            {
                _healthBar.value = _player.GetHealthPercentage();
            }

            // Update weapon text
            if (_player != null && _weaponText != null)
            {
                _weaponText.text = _player.GetCurrentWeaponName();
            }
        }

        private void OnGameOver(GameOverEvent eventData)
        {
            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(true);

                if (_finalScoreText != null)
                {
                    int minutes = Mathf.FloorToInt(eventData.SurvivalTime / 60f);
                    int seconds = Mathf.FloorToInt(eventData.SurvivalTime % 60f);
                    _finalScoreText.text = $"Final Score: {eventData.FinalScore}\nSurvival Time: {minutes:00}:{seconds:00}";
                }
            }

            // Pause the game
            Time.timeScale = 0f;
        }

        private void RestartGame()
        {
            // Resume time
            Time.timeScale = 1f;

            // Hide game over panel
            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(false);

            // Restart the game
            _gameManager?.StartGame();
        }
    }
}