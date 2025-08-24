using Core;
using UnityEngine;

namespace Components
{
    public class Movement : MonoBehaviour, IMovable
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _acceleration = 10f;
        [SerializeField] private float _deceleration = 10f;
        [SerializeField] private bool _smoothMovement = true;

        private Rigidbody _rigidbody;
        private Vector3 _currentVelocity;
        private Vector3 _targetVelocity;
        private CharacterController _characterController;

        public float MoveSpeed => _moveSpeed;
        public Vector2 Position => new(transform.position.x, transform.position.z);
        public Vector2 CurrentVelocity => new(_currentVelocity.x, _currentVelocity.z);

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _characterController = GetComponent<CharacterController>();
        }

        private void FixedUpdate()
        {
            if (_rigidbody != null)
                UpdateRigidbodyMovement();
            else if (_characterController != null)
                UpdateCharacterControllerMovement();
        }

        private void UpdateRigidbodyMovement()
        {
            if (_smoothMovement)
                UpdateSmoothMovement();
            else
                _rigidbody.linearVelocity = _targetVelocity;

            _currentVelocity = _rigidbody.linearVelocity;
        }

        private void UpdateCharacterControllerMovement()
        {
            Vector3 movement = _targetVelocity * Time.fixedDeltaTime;
            _characterController.Move(movement);
            _currentVelocity = _targetVelocity;
        }

        public void Move(Vector2 direction)
        {
            // Normalize direction to prevent faster diagonal movement
            if (direction.magnitude > 1f)
                direction.Normalize();

            // Convert 2D input to 3D movement (XZ plane)
            _targetVelocity = new Vector3(direction.x, 0f, direction.y) * _moveSpeed;
        }

        private void UpdateSmoothMovement()
        {
            Vector3 currentVel = _rigidbody.linearVelocity;
            float accelerationRate = _targetVelocity.magnitude > Floats.MediumFloat ? _acceleration : _deceleration;
            Vector3 newVelocity = Vector3.MoveTowards(currentVel, _targetVelocity, accelerationRate * Time.fixedDeltaTime);

            _rigidbody.linearVelocity = newVelocity;
        }

        public void SetMoveSpeed(float newSpeed)
        {
            _moveSpeed = Mathf.Max(0f, newSpeed);
        }

        public void Stop()
        {
            _targetVelocity = Vector3.zero;
            if (!_smoothMovement)
            {
                if (_rigidbody != null)
                    _rigidbody.linearVelocity = Vector3.zero;
            }
        }

        public void Teleport(Vector2 position)
        {
            transform.position = new Vector3(position.x, transform.position.y, position.y);
            if (_rigidbody != null)
            {
                _rigidbody.linearVelocity = Vector3.zero;
            }
            _currentVelocity = Vector3.zero;
            _targetVelocity = Vector3.zero;
        }

        public void AddImpulse(Vector2 impulse)
        {
            if (_rigidbody != null)
            {
                Vector3 impulse3D = new(impulse.x, 0f, impulse.y);
                _rigidbody.AddForce(impulse3D, ForceMode.Impulse);
            }
        }

        public bool IsMoving() => _currentVelocity.magnitude > Floats.LargeFloat;

        public Vector2 GetMovementDirection()
        {
            Vector3 direction3D = _currentVelocity.normalized;
            return new Vector2(direction3D.x, direction3D.z);
        }

        public Vector3 GetPosition3D() => transform.position;
    }
}