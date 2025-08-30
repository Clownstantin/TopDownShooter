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
        private Vector2 _rawAimInput; // Raw screen/world position or movement direction
        private bool _isUsingMovementForAim; // Flag to indicate if using movement for aiming
        private bool _fireInput;
        private bool _weaponSwitchInput;

        public Vector2 MovementInput => _movementInput;
        public Vector2 RawAimInput => _rawAimInput;
        public bool IsUsingMovementForAim => _isUsingMovementForAim;
        public bool FireInput => _fireInput;
        public bool WeaponSwitchInput => _weaponSwitchInput;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _inputActions = new InputSystem_Actions();

            // Auto-detect mobile platform
#if UNITY_ANDROID || UNITY_IOS
            //_useMobileInput = true;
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

            _inputActions.Disable();
        }

        private void Update() => UpdateAimDirection();

        private void LateUpdate()
        {
            if (_weaponSwitchInput)
                _weaponSwitchInput = false;
        }

        private void OnDestroy() => _inputActions?.Dispose();

        #region Mobile Input Methods (called by UI)
        public void SetMobileMovement(Vector2 movement)
        {
            if (_useMobileInput)
                _movementInput = movement;
        }

        public void SetMobileFire(bool firing)
        {
            if (_useMobileInput)
                _fireInput = firing;
        }

        public void SetMobileWeaponSwitch()
        {
            if (_useMobileInput)
                _weaponSwitchInput = true;
        }
        #endregion

        #region Input Event Handlers
        private void OnMovePerformed(InputAction.CallbackContext context) => _movementInput = context.ReadValue<Vector2>();

        private void OnMoveCanceled(InputAction.CallbackContext context) => _movementInput = Vector2.zero;

        private void OnAttackPerformed(InputAction.CallbackContext context) => _fireInput = true;

        private void OnAttackCanceled(InputAction.CallbackContext context) => _fireInput = false;

        private void OnWeaponSwitchPerformed(InputAction.CallbackContext context) => _weaponSwitchInput = true;
        #endregion

        private void UpdateAimDirection()
        {
            if (_useMobileInput)
            {
                // Check for screen touch (not joystick)
                bool hasScreenTouch = HasScreenTouchOutsideJoystick();

                if (hasScreenTouch)
                {
                    // Use world position from touch
                    CalculateWorldAimPosition(true);
                    _isUsingMovementForAim = false;
                }
                else if (_movementInput.magnitude > _joystickDeadZone)
                {
                    // Use movement direction for aiming
                    _rawAimInput = _movementInput.normalized;
                    _isUsingMovementForAim = true;
                }
            }
            else
            {
                // Use world position from mouse
                CalculateWorldAimPosition();
                _isUsingMovementForAim = false;
            }
        }

        private bool HasScreenTouchOutsideJoystick()
        {
            var touch = Touchscreen.current?.primaryTouch;
            if (touch == null || !touch.press.isPressed)
                return false;

            Vector2 touchPos = touch.position.ReadValue();

            // For now, assume joystick is in bottom-left quarter of screen
            Vector2 screenSize = new(Screen.width, Screen.height);

            // Simple check: if touch is in right half or top half of screen, it's not joystick
            bool isOutsideJoystick = touchPos.x > screenSize.x * 0.5f || touchPos.y > screenSize.y * 0.5f;

            return isOutsideJoystick;
        }

        private Vector3 ScreenToWorldPointOnPlane(Vector2 screenPosition)
        {
            if (_mainCamera == null)
                return Vector3.zero;

            Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

            if (Mathf.Abs(ray.direction.y) > Floats.SmallFloat)
            {
                float t = -ray.origin.y / ray.direction.y;
                return ray.origin + ray.direction * t;
            }

            return Vector3.zero;
        }

        private void CalculateWorldAimPosition(bool isMobile = false)
        {
            Vector2? targetPos = isMobile ? Touchscreen.current?.primaryTouch?.position.ReadValue()
                                          : Mouse.current?.position.ReadValue();
            if (targetPos.HasValue)
            {
                Vector3 worldPos = ScreenToWorldPointOnPlane(targetPos.Value);
                _rawAimInput = new Vector2(worldPos.x, worldPos.z);
            }
        }
    }
}