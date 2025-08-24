using Components;
using UnityEngine;

namespace Core.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Settings")]
        [SerializeField] private Transform _aimTransform;
        [SerializeField] private LayerMask _enemyLayerMask = -1;

        private IInputHandler _inputHandler;
        private Movement _movement;
        private Health _health;
        private WeaponController _weaponController;
        private EventSystem _eventSystem;

        // Cached components
        private Transform _transform;

        private void Awake()
        {
            _transform = transform;

            // Get required components
            _movement = GetComponent<Movement>();
            _health = GetComponent<Health>();
            _weaponController = GetComponent<WeaponController>();

            // Add components if missing
            if (_movement == null)
                _movement = gameObject.AddComponent<Movement>();

            if (_health == null)
                _health = gameObject.AddComponent<Health>();

            if (_weaponController == null)
                _weaponController = gameObject.AddComponent<WeaponController>();

            // Set aim transform to self if not assigned
            if (_aimTransform == null)
                _aimTransform = _transform;
        }

        private void Start()
        {
            // Get services
            _inputHandler = ServiceLocator.Get<IInputHandler>();
            _eventSystem = ServiceLocator.Get<EventSystem>();

            if (_inputHandler == null)
                Debug.LogError("InputHandler not found! Make sure InputManager is in the scene.");
        }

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
            Vector2 aimDirection = _inputHandler.AimDirection;

            if (aimDirection.magnitude > Floats.LargeFloat)
            {
                // Calculate rotation angle
                float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
                _aimTransform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }

        private void HandleShooting()
        {
            if (_inputHandler.FireInput && _weaponController != null)
            {
                Vector2 aimDirection = _inputHandler.AimDirection;
                Vector2 fireOrigin = _aimTransform.position;

                _weaponController.TryFire(aimDirection, fireOrigin);
            }
        }

        private void HandleWeaponSwitching()
        {
            if (_inputHandler.WeaponSwitchInput && _weaponController != null)
                _weaponController.SwitchWeapon();
        }

        private void OnTriggerEnter(Collider other)
        {
            // Check if collided with enemy
            if ((_enemyLayerMask.value & (1 << other.gameObject.layer)) != 0)
                _health.TakeDamage(1); // Default contact damage
        }

        public Vector3 GetPosition() => _transform.position;

        public float GetHealthPercentage() => _health.GetHealthPercentage();

        public bool IsAlive() => _health.IsAlive;

        public string GetCurrentWeaponName() => _weaponController.GetCurrentWeaponName() ?? "None";
    }
}