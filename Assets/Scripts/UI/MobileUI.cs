using Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MobileUI : MonoBehaviour
    {
        [Header("Mobile Controls")]
        [SerializeField] private GameObject _mobileControlsPanel;
        [SerializeField] private VirtualJoystick _movementJoystick;
        [SerializeField] private Button _fireButton;
        [SerializeField] private Button _weaponSwitchButton;

        [Header("HUD Elements")]
        [SerializeField] private Slider _healthBar;
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _weaponText;

        private IInputHandler _inputHandler;
        private GameManager _gameManager;
        private bool _isMobile;

        private void Start()
        {
            // Get services
            _inputHandler = ServiceLocator.Get<IInputHandler>();
            _gameManager = ServiceLocator.Get<GameManager>();

            // Check if mobile platform
            _isMobile = Application.isMobilePlatform;

            // Show/hide mobile controls
            if (_mobileControlsPanel != null)
                _mobileControlsPanel.SetActive(_isMobile);

            // Setup mobile controls
            if (_isMobile)
                SetupMobileControls();

            // Subscribe to game events
            EventSystem eventSystem = ServiceLocator.Get<EventSystem>();
            eventSystem?.Subscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            eventSystem?.Subscribe<EnemyKilledEvent>(OnEnemyKilled);
            eventSystem?.Subscribe<WeaponSwitchedEvent>(OnWeaponSwitched);
        }

        private void Update() => UpdateHUD();

        private void SetupMobileControls()
        {
            // Setup movement joystick
            if (_movementJoystick != null)
            {
                _movementJoystick.OnJoystickMoved += OnJoystickMoved;
            }

            // Setup fire button
            if (_fireButton != null)
            {
                _fireButton.onClick.AddListener(() => OnFireButtonPressed(true));

                // Add event triggers for press/release
                if (!_fireButton.gameObject.TryGetComponent<UnityEngine.EventSystems.EventTrigger>(out var eventTrigger))
                    eventTrigger = _fireButton.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

                var pointerDown = new UnityEngine.EventSystems.EventTrigger.Entry();
                pointerDown.eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown;
                pointerDown.callback.AddListener((data) => OnFireButtonPressed(true));
                eventTrigger.triggers.Add(pointerDown);

                var pointerUp = new UnityEngine.EventSystems.EventTrigger.Entry();
                pointerUp.eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp;
                pointerUp.callback.AddListener((data) => OnFireButtonPressed(false));
                eventTrigger.triggers.Add(pointerUp);
            }

            // Setup weapon switch button
            if (_weaponSwitchButton != null)
            {
                _weaponSwitchButton.onClick.AddListener(OnWeaponSwitchPressed);
            }
        }

        private void UpdateHUD()
        {
            if (_gameManager == null) return;

            // Update score
            if (_scoreText != null)
                _scoreText.text = $"Score: {_gameManager.CurrentScore}";

            // Update health bar
            var player = FindFirstObjectByType<Core.Player.PlayerController>();
            if (player != null && _healthBar != null)
            {
                _healthBar.value = player.GetHealthPercentage();
            }

            // Update weapon text
            if (player != null && _weaponText != null)
            {
                _weaponText.text = player.GetCurrentWeaponName();
            }
        }

        #region Mobile Input Callbacks
        private void OnJoystickMoved(Vector2 direction)
        {
            if (_inputHandler is InputManager inputManager)
                inputManager.SetMobileMovement(direction);
        }

        private void OnFireButtonPressed(bool isPressed)
        {
            if (_inputHandler is InputManager inputManager)
                inputManager.SetMobileFire(isPressed);
        }

        private void OnWeaponSwitchPressed()
        {
            if (_inputHandler is InputManager inputManager)
                inputManager.SetMobileWeaponSwitch();
        }
        #endregion

        #region Event Handlers
        private void OnPlayerDamaged(PlayerDamagedEvent eventData)
        {
            // Could add screen shake or damage indicator here
        }

        private void OnEnemyKilled(EnemyKilledEvent eventData)
        {
            // Could add kill feedback here
        }

        private void OnWeaponSwitched(WeaponSwitchedEvent eventData)
        {
            // Weapon text will be updated in UpdateHUD
        }
        #endregion

        private void OnDestroy()
        {
            // Cleanup joystick events
            if (_movementJoystick != null)
            {
                _movementJoystick.OnJoystickMoved -= OnJoystickMoved;
            }

            // Unsubscribe from game events
            var eventSystem = ServiceLocator.Get<EventSystem>();
            eventSystem?.Unsubscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            eventSystem?.Unsubscribe<EnemyKilledEvent>(OnEnemyKilled);
            eventSystem?.Unsubscribe<WeaponSwitchedEvent>(OnWeaponSwitched);
        }
    }
}
