using Components;
using Core.Weapons;
using UnityEngine;

namespace Core.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Settings")]
        [SerializeField] private float _rotationSpeed = 10f;

        private IInputHandler _inputHandler;
        private Movement _movement;
        private Health _health;
        private WeaponController _weaponController;

        // Cached components
        private Transform _transform;

        private void Awake()
        {
            _transform = transform;

            // Get required components
            _movement = GetComponent<Movement>();
            _health = GetComponent<Health>();
            _weaponController = GetComponent<WeaponController>();
        }

        private void Start() => _inputHandler = ServiceLocator.Get<IInputHandler>();

        private void Update()
        {
            if (_inputHandler == null || !_health.IsAlive)
                return;

            HandleMovement();
            HandleAiming();
            HandleShooting();
            HandleWeaponSwitching();
        }

        private void HandleMovement()
        {
            Vector2 movementInput = _inputHandler.MovementInput;
            _movement.Move(movementInput);
        }

        private void HandleAiming()
        {
            Vector2 aimDirection = CalculateAimDirection();

            if (aimDirection.magnitude > Floats.SmallFloat)
            {
                // Calculate target rotation for Y-axis rotation (top-down)
                float angle = Mathf.Atan2(aimDirection.x, aimDirection.y) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.up);

                _transform.rotation = Quaternion.Slerp(_transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }
        }

        private void HandleShooting()
        {
            if (_inputHandler.FireInput && _weaponController != null)
            {
                Vector2 aimDirection = CalculateAimDirection();
                _weaponController.TryFire(aimDirection);
            }
        }

        private void HandleWeaponSwitching()
        {
            if (_inputHandler.WeaponSwitchInput)
                _weaponController.SwitchWeapon();
        }

        public Vector3 GetPosition() => _transform.position;

        public float GetHealthPercentage() => _health.GetHealthPercentage();

        public bool IsAlive() => _health.IsAlive;

        public string GetCurrentWeaponName() => _weaponController.GetCurrentWeaponName() ?? "None";

        private Vector2 CalculateAimDirection()
        {
            Vector2 playerPos = new(_transform.position.x, _transform.position.z);

            if (_inputHandler.IsUsingMovementForAim)
            {
                return _inputHandler.RawAimInput;
            }
            else
            {
                Vector2 targetPos = _inputHandler.RawAimInput;
                return (targetPos - playerPos).normalized;
            }
        }
    }
}