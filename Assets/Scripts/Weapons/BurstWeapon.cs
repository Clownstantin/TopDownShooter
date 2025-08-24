using UnityEngine;
using System.Collections;

namespace Weapons
{
    /// <summary>
    /// Burst weapon that fires multiple projectiles in quick succession
    /// </summary>
    public class BurstWeapon : BaseWeapon
    {
        [Header("Burst Settings")]
        [SerializeField] private int _burstCount = 3;
        [SerializeField] private float _burstDelay = 0.1f; // Delay between shots in burst
        [SerializeField] private float _spreadAngle = 10f; // Spread angle for burst shots
        [SerializeField] private bool _randomSpread = true;

        private bool _isBursting = false;
        private Coroutine _burstCoroutine;

        public override bool CanFire => base.CanFire && !_isBursting;

        protected override void Start()
        {
            _weaponName = "Burst Fire";
            _fireRate = 1.5f; // 1.5 bursts per second
            _damage = 12;
            _projectileSpeed = 18f;
            
            base.Start();
        }

        public override void Fire(Vector2 direction, Vector2 origin)
        {
            if (!CanFire)
                return;

            _lastFireTime = Time.time;
            
            // Start burst coroutine
            if (_burstCoroutine != null)
            {
                StopCoroutine(_burstCoroutine);
            }
            
            _burstCoroutine = StartCoroutine(FireBurst(direction, origin));
        }

        private IEnumerator FireBurst(Vector2 direction, Vector2 origin)
        {
            _isBursting = true;

            Vector3 origin3D = Convert2DTo3D(origin, transform.position.y);
            Vector3 baseDirection = CalculateProjectileDirection(direction);

            for (int i = 0; i < _burstCount; i++)
            {
                Vector3 shotDirection = CalculateBurstDirection(baseDirection, i);
                CreateProjectile(origin3D, shotDirection);

                // Wait before next shot (except for the last one)
                if (i < _burstCount - 1)
                {
                    yield return new WaitForSeconds(_burstDelay);
                }
            }

            _isBursting = false;
            Debug.Log($"{_weaponName} burst completed!");
        }

        private Vector3 CalculateBurstDirection(Vector3 baseDirection, int shotIndex)
        {
            if (_burstCount == 1)
                return baseDirection;

            Vector3 shotDirection = baseDirection;

            if (_randomSpread)
            {
                // Random spread for each shot
                float randomAngle = Random.Range(-_spreadAngle, _spreadAngle);
                Quaternion spreadRotation = Quaternion.AngleAxis(randomAngle, Vector3.up);
                shotDirection = spreadRotation * baseDirection;
            }
            else
            {
                // Even spread across the burst
                float angleStep = _spreadAngle * 2f / (_burstCount - 1);
                float angle = -_spreadAngle + (angleStep * shotIndex);
                Quaternion spreadRotation = Quaternion.AngleAxis(angle, Vector3.up);
                shotDirection = spreadRotation * baseDirection;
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
