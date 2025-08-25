using UnityEngine;

namespace Core.Weapons
{
    public class SingleShotWeapon : BaseWeapon
    {
        [Header("Single Shot Settings")]
        [SerializeField, Range(0f, 1f)] private float _accuracy = 0.5f; // 1 = perfect accuracy, 0 = very inaccurate
        [SerializeField] private float _maxSpread = 5f; // Maximum spread angle in degrees

        public override void Fire(Vector2 direction)
        {
            if (!CanFire)
                return;

            lastFireTime = Time.time;

            // Convert 2D direction to 3D for accuracy calculation
            Vector3 targetDirection = CalculateProjectileDirection(direction);
            CreateProjectile(targetDirection);

            Debug.Log($"{weaponName} fired!");
        }

        protected override Vector3 CalculateFinalDirection(Vector3 firePointDirection, Vector3 targetDirection)
        {
            if (_accuracy >= 1f)
                return firePointDirection;

            // Calculate spread angle based on accuracy
            float spreadAngle = _maxSpread * (1f - _accuracy);

            // Apply random spread in XZ plane
            float randomAngle = Random.Range(-spreadAngle, spreadAngle);

            // Rotate around Y axis for horizontal spread
            Quaternion spreadRotation = Quaternion.AngleAxis(randomAngle, Vector3.up);

            return spreadRotation * firePointDirection;
        }

        public void SetAccuracy(float accuracy) => _accuracy = Mathf.Clamp01(accuracy);
    }
}