using Core;
using UnityEngine;

namespace Weapons
{
    public abstract class BaseWeapon : MonoBehaviour, IWeapon
    {
        [Header("Weapon Settings")]
        [SerializeField] protected string _weaponName = "Base Weapon";
        [SerializeField] protected float _fireRate = 1f;
        [SerializeField] protected int _damage = 10;
        [SerializeField] protected float _projectileSpeed = 10f;
        [SerializeField] protected Projectile _projectilePrefab;

        protected float _lastFireTime;
        protected PoolManager _poolManager;
        protected EventSystem _eventSystem;

        public string WeaponName => _weaponName;
        public float FireRate => _fireRate;
        public virtual bool CanFire => Time.time >= _lastFireTime + (1f / _fireRate);

        protected virtual void Start()
        {
            _poolManager = ServiceLocator.Get<PoolManager>();
            _eventSystem = ServiceLocator.Get<EventSystem>();

            _poolManager.CreatePool($"{_weaponName}_Projectiles", _projectilePrefab, 20);
        }

        public abstract void Fire(Vector2 direction, Vector2 origin);

        public virtual void Reload() { }

        protected virtual void CreateProjectile(Vector3 origin, Vector3 direction)
        {
            if (_projectilePrefab == null)
            {
                Debug.LogWarning($"No projectile prefab assigned to {_weaponName}");
                return;
            }

            Projectile projectile = null;

            // Try to get from pool first
            if (_poolManager != null)
                projectile = _poolManager.GetFromPool<Projectile>($"{_weaponName}_Projectiles");

            // Fallback to instantiation if pool is not available
            if (projectile == null)
            {
                Projectile projectileObj = Instantiate(_projectilePrefab, origin, Quaternion.identity);
                projectile = projectileObj.GetComponent<Projectile>();
            }

            if (projectile != null)
            {
                projectile.Initialize(direction, _projectileSpeed, _damage, gameObject.tag);
                projectile.transform.position = origin;
            }
        }

        protected virtual Vector3 CalculateProjectileDirection(Vector2 direction2D)
        {
            // Convert 2D direction to 3D (XZ plane)
            return new Vector3(direction2D.x, 0f, direction2D.y).normalized;
        }

        protected virtual Vector3 Convert2DTo3D(Vector2 position2D, float yOffset = 0f) => new(position2D.x, yOffset, position2D.y);
    }
}