using System.Collections;
using UnityEngine;

namespace Core.Weapons
{
    public class BurstWeapon : BaseWeapon
    {
        [Header("Burst Settings")]
        [SerializeField] private int _burstCount = 3;
        [SerializeField] private float _burstDelay = 0.1f; // Delay between shots in burst
        [SerializeField] private float _spreadAngle = 10f; // Spread angle for burst shots
        [SerializeField] private bool _randomSpread = true;

        private bool _isBursting = false;
        private Coroutine _burstCoroutine;
        private int _currentShotIndex = 0;

        public override bool CanFire => base.CanFire && !_isBursting;

        public override void Fire(Vector2 direction)
        {
            if (!CanFire)
                return;

            lastFireTime = Time.time;

            if (_burstCoroutine != null)
                StopCoroutine(_burstCoroutine);

            _burstCoroutine = StartCoroutine(FireBurst(direction));
        }

        private IEnumerator FireBurst(Vector2 direction)
        {
            _isBursting = true;

            Vector3 targetDirection = CalculateProjectileDirection(direction);

            for (int i = 0; i < _burstCount; i++)
            {
                // Store current shot index for CalculateFinalDirection
                _currentShotIndex = i;
                CreateProjectile(targetDirection);

                // Wait before next shot (except for the last one)
                if (i < _burstCount - 1)
                    yield return new WaitForSeconds(_burstDelay);
            }

            _isBursting = false;
            Debug.Log($"{weaponName} burst completed!");
        }

        protected override Vector3 CalculateFinalDirection(Vector3 firePointDirection, Vector3 targetDirection)
        {
            if (_burstCount == 1)
                return firePointDirection;

            Vector3 shotDirection;

            if (_randomSpread)
            {
                // Random spread for each shot
                float randomAngle = Random.Range(-_spreadAngle, _spreadAngle);
                Quaternion spreadRotation = Quaternion.AngleAxis(randomAngle, Vector3.up);
                shotDirection = spreadRotation * firePointDirection;
            }
            else
            {
                // Even spread across the burst
                float angleStep = _spreadAngle * 2f / (_burstCount - 1);
                float angle = -_spreadAngle + (angleStep * _currentShotIndex);
                Quaternion spreadRotation = Quaternion.AngleAxis(angle, Vector3.up);
                shotDirection = spreadRotation * firePointDirection;
            }

            return shotDirection;
        }

        /// <summary>
        /// Set burst count
        /// </summary>
        public void SetBurstCount(int count)
        {
            _burstCount = Mathf.Max(1, count);
        }

        /// <summary>
        /// Set burst delay between shots
        /// </summary>
        public void SetBurstDelay(float delay)
        {
            _burstDelay = Mathf.Max(0.01f, delay);
        }

        /// <summary>
        /// Set spread angle for burst
        /// </summary>
        public void SetSpreadAngle(float angle)
        {
            _spreadAngle = Mathf.Max(0f, angle);
        }

        private void OnDisable()
        {
            if (_burstCoroutine != null)
            {
                StopCoroutine(_burstCoroutine);
                _isBursting = false;
            }
        }
    }
}
