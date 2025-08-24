using UnityEngine;

namespace Weapons
{
    /// <summary>
    /// Single shot weapon that fires one projectile at a time
    /// </summary>
    public class SingleShotWeapon : BaseWeapon
    {
        [Header("Single Shot Settings")]
        [SerializeField] private float _accuracy = 1f; // 1 = perfect accuracy, 0 = very inaccurate
        [SerializeField] private float _maxSpread = 5f; // Maximum spread angle in degrees

        protected override void Start()
        {
            _weaponName = "Single Shot";
            _fireRate = 3f; // 3 shots per second
            _damage = 15;
            _projectileSpeed = 15f;
            
            base.Start();
        }

        public override void Fire(Vector2 direction, Vector2 origin)
        {
            if (!CanFire)
                return;

            _lastFireTime = Time.time;

            // Convert 2D to 3D
            Vector3 origin3D = Convert2DTo3D(origin, transform.position.y);
            Vector3 direction3D = CalculateProjectileDirection(direction);

            // Apply spread based on accuracy
            direction3D = ApplySpread(direction3D);

            CreateProjectile(origin3D, direction3D);

            Debug.Log($"{_weaponName} fired!");
        }

        private Vector3 ApplySpread(Vector3 direction)
        {
            if (_accuracy >= 1f)
                return direction;

            // Calculate spread angle based on accuracy
            float spreadAngle = _maxSpread * (1f - _accuracy);
            
            // Apply random spread in XZ plane
            float randomAngle = Random.Range(-spreadAngle, spreadAngle);
            
            // Rotate around Y axis for horizontal spread
            Quaternion spreadRotation = Quaternion.AngleAxis(randomAngle, Vector3.up);
            
            return spreadRotation * direction;
        }

        /// <summary>
        /// Set weapon accuracy (0-1)
        /// </summary>
        public void SetAccuracy(float accuracy)
        {
            _accuracy = Mathf.Clamp01(accuracy);
        }
    }
}
