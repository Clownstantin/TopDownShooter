using UnityEngine;

namespace Core.Enemies
{
    /// <summary>
    /// Fast enemy with higher speed but lower health
    /// </summary>
    public class FastEnemy : BaseEnemy
    {
        [Header("Fast Enemy Settings")]
        [SerializeField] private float _dashCooldown = 3f;
        [SerializeField] private float _dashSpeed = 8f;
        [SerializeField] private float _dashDuration = 0.5f;

        private float _lastDashTime;
        private bool _isDashing;
        private float _dashStartTime;
        private Vector3 _dashDirection;

        public override float DetectionRange => 25f;

        protected override void Awake()
        {
            base.Awake();

            // Configure fast enemy stats
            _maxHealth = 15;
            _moveSpeed = 4f;
            _contactDamage = 1;
            _scoreValue = 15;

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

            if (!_isDashing)
            {
                float distanceToTarget = GetDistanceToTarget();
                if (Time.time >= _lastDashTime + _dashCooldown && distanceToTarget < 10f)
                    StartDash();
                else
                    MoveTowardTarget();
            }
            else
                UpdateDash();
        }

        private void MoveTowardTarget()
        {
            Vector3 directionToTarget = GetDirectionToTarget();
            Vector2 moveDirection = new(directionToTarget.x, directionToTarget.z);

            if (_movement != null)
                _movement.Move(moveDirection);

            // Rotate to face target
            if (directionToTarget != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(directionToTarget);
        }

        private void StartDash()
        {
            _isDashing = true;
            _dashStartTime = Time.time;
            _lastDashTime = Time.time;
            _dashDirection = GetDirectionToTarget();

            // Set higher speed for dash
            if (_movement != null)
                _movement.SetMoveSpeed(_dashSpeed);
        }

        private void UpdateDash()
        {
            if (Time.time >= _dashStartTime + _dashDuration)
            {
                EndDash();
                return;
            }

            // Continue dashing in the same direction
            Vector2 dashDirection2D = new(_dashDirection.x, _dashDirection.z);
            if (_movement != null)
                _movement.Move(dashDirection2D);
        }

        private void EndDash()
        {
            _isDashing = false;

            // Reset to normal speed
            if (_movement != null)
                _movement.SetMoveSpeed(_moveSpeed);
        }

        public override void OnSpawn()
        {
            base.OnSpawn();

            // Reset dash state
            _isDashing = false;
            _lastDashTime = Time.time - _dashCooldown; // Allow immediate dash
        }
    }
}