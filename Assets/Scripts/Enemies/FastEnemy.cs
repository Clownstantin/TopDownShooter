using UnityEngine;

namespace Core.Enemies
{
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
            _movement.Move(dashDirection2D);
        }

        private void EndDash()
        {
            _isDashing = false;
            _movement.ResetMoveSpeed();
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