using UnityEngine;
using UnityEngine.InputSystem;

namespace Core
{
    public class InputManager : MonoBehaviour, IInputHandler
    {
        [Header("Input Settings")]
        [SerializeField] private bool _useMobileInput = false;
        [SerializeField] private float _joystickDeadZone = 0.1f;

        private Camera _mainCamera;
        private InputSystem_Actions _inputActions;

        // Input values
        private Vector2 _movementInput;
        private Vector2 _aimDirection;
        private bool _fireInput;
        private bool _weaponSwitchInput;

        public Vector2 MovementInput => _movementInput;
        public Vector2 AimDirection => _aimDirection;
        public bool FireInput => _fireInput;
        public bool WeaponSwitchInput => _weaponSwitchInput;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _inputActions = new InputSystem_Actions();

            // Auto-detect mobile platform
#if UNITY_ANDROID || UNITY_IOS
            _useMobileInput = true;
#endif
        }

        private void OnEnable()
        {
            _inputActions.Enable();

            // Subscribe to input events
            _inputActions.Player.Move.performed += OnMovePerformed;
            _inputActions.Player.Move.canceled += OnMoveCanceled;

            _inputActions.Player.Attack.performed += OnAttackPerformed;
            _inputActions.Player.Attack.canceled += OnAttackCanceled;

            _inputActions.Player.Previous.performed += OnWeaponSwitchPerformed;
            _inputActions.Player.Next.performed += OnWeaponSwitchPerformed;

            _inputActions.Player.Look.performed += OnLookPerformed;
        }

        private void OnDisable()
        {
            // Unsubscribe from input events
            _inputActions.Player.Move.performed -= OnMovePerformed;
            _inputActions.Player.Move.canceled -= OnMoveCanceled;

            _inputActions.Player.Attack.performed -= OnAttackPerformed;
            _inputActions.Player.Attack.canceled -= OnAttackCanceled;

            _inputActions.Player.Previous.performed -= OnWeaponSwitchPerformed;
            _inputActions.Player.Next.performed -= OnWeaponSwitchPerformed;

            _inputActions.Player.Look.performed -= OnLookPerformed;

            _inputActions.Disable();
        }

        private void Update()
        {
            UpdateAimDirection();

            // Reset weapon switch input after one frame
            if (_weaponSwitchInput)
                _weaponSwitchInput = false;
        }

        #region Input Event Handlers
        private void OnMovePerformed(InputAction.CallbackContext context) => _movementInput = context.ReadValue<Vector2>();

        private void OnMoveCanceled(InputAction.CallbackContext context) => _movementInput = Vector2.zero;

        private void OnAttackPerformed(InputAction.CallbackContext context) => _fireInput = true;

        private void OnAttackCanceled(InputAction.CallbackContext context) => _fireInput = false;

        private void OnWeaponSwitchPerformed(InputAction.CallbackContext context) => _weaponSwitchInput = true;

        private void OnLookPerformed(InputAction.CallbackContext context)
        {
            if (!_useMobileInput)
            {
                // For desktop, Look action provides mouse delta
            }
        }
        #endregion

        private void UpdateAimDirection()
        {
            if (_useMobileInput)
            {
                // Mobile: aim towards movement direction or use touch input
                if (_movementInput.magnitude > _joystickDeadZone)
                {
                    _aimDirection = _movementInput.normalized;
                }
                else
                {
                    // Use touch position if available
                    var touchPosition = Touchscreen.current?.primaryTouch?.position?.ReadValue();
                    if (touchPosition.HasValue)
                    {
                        Vector3 worldPos = ScreenToWorldPointOnPlane(touchPosition.Value);
                        Vector3 playerPos = transform.position;
                        _aimDirection = new Vector2(worldPos.x - playerPos.x, worldPos.z - playerPos.z).normalized;
                    }
                }
            }
            else
            {
                // Desktop: aim towards mouse cursor using raycast to ground plane
                Vector2? mousePosition = Mouse.current?.position?.ReadValue();
                if (mousePosition.HasValue)
                {
                    Vector3 worldPos = ScreenToWorldPointOnPlane(mousePosition.Value);
                    Vector3 playerPos = transform.position;
                    _aimDirection = new Vector2(worldPos.x - playerPos.x, worldPos.z - playerPos.z).normalized;
                }
            }
        }

        private Vector3 ScreenToWorldPointOnPlane(Vector2 screenPosition)
        {
            if (_mainCamera == null)
                return Vector3.zero;

            // Create a ray from camera through screen position
            Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

            // Прямое вычисление пересечения с Y=0 (самый быстрый вариант)
            if (Mathf.Abs(ray.direction.y) > Floats.SmallFloat)
            {
                float t = -ray.origin.y / ray.direction.y;
                return ray.origin + ray.direction * t;
            }

            return Vector3.zero;
        }

        #region Mobile Input Methods (called by UI)

        /// <summary>
        /// Set mobile input state (called by mobile UI)
        /// </summary>
        public void SetMobileMovement(Vector2 movement)
        {
            if (_useMobileInput)
                _movementInput = movement;
        }

        /// <summary>
        /// Set mobile fire input (called by mobile UI)
        /// </summary>
        public void SetMobileFire(bool firing)
        {
            if (_useMobileInput)
                _fireInput = firing;
        }

        /// <summary>
        /// Set mobile weapon switch (called by mobile UI)
        /// </summary>
        public void SetMobileWeaponSwitch()
        {
            if (_useMobileInput)
                _weaponSwitchInput = true;
        }

        #endregion

        private void OnDestroy() => _inputActions?.Dispose();
    }
}