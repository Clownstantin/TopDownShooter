using UnityEngine;

namespace Core.Enemies
{
    public class BasicEnemy : BaseEnemy
    {
        [Header("Basic Enemy Settings")]
        [SerializeField] private float _stoppingDistance = 1f;
        [SerializeField] private float _rotationSpeed = 5f;

        public override float DetectionRange => 30f;

        protected override void Awake()
        {
            base.Awake();

            // Configure basic enemy stats
            _maxHealth = 20;
            _moveSpeed = 2.5f;
            _contactDamage = 1;
            _scoreValue = 10;

            // Apply settings to components
            if (_health != null)
                _health.SetMaxHealth(_maxHealth);
            if (_movement != null)
                _movement.SetMoveSpeed(_moveSpeed);
        }

        public override void UpdateAI()
        {
            if (_target == null || !IsTargetInRange())
                return;

            float distanceToTarget = GetDistanceToTarget();

            // Move toward target if not too close
            if (distanceToTarget > _stoppingDistance)
            {
                MoveTowardTarget();
            }
            else
            {
                // Stop moving when close enough
                if (_movement != null)
                {
                    _movement.Stop();
                }
            }

            RotateTowardTarget();
        }

        private void MoveTowardTarget()
        {
            Vector3 directionToTarget = GetDirectionToTarget();

            // Convert 3D direction to 2D for movement component
            Vector2 moveDirection = new(directionToTarget.x, directionToTarget.z);

            if (_movement != null)
                _movement.Move(moveDirection);
        }

        private void RotateTowardTarget()
        {
            Vector3 directionToTarget = GetDirectionToTarget();

            if (directionToTarget != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }
        }
    }
}