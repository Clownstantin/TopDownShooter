using UnityEngine;

namespace Core.Weapons
{
    public abstract class BaseWeapon : MonoBehaviour, IWeapon
    {
        [Header("Weapon Settings")]
        [SerializeField] protected string weaponName = "Base Weapon";
        [SerializeField] protected float fireRate = 1f;
        [SerializeField] protected int damage = 10;
        [SerializeField] protected float projectileSpeed = 10f;
        [SerializeField] protected Projectile projectilePrefab;
        [SerializeField] protected Transform firePoint;

        protected float lastFireTime;
        protected PoolManager poolManager;
        protected EventSystem eventSystem;

        public string WeaponName => weaponName;
        public float FireRate => fireRate;
        public virtual bool CanFire => Time.time >= lastFireTime + (1f / fireRate);

        protected virtual void Start()
        {
            poolManager = ServiceLocator.Get<PoolManager>();
            eventSystem = ServiceLocator.Get<EventSystem>();

            string poolName = GetPoolName();
            poolManager.CreatePool(poolName, projectilePrefab, 20);
        }

        public abstract void Fire(Vector2 direction);

        public virtual void Reload() { }

        protected virtual void CreateProjectile(Vector3 targetDirection)
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning($"No projectile prefab assigned to {weaponName}");
                return;
            }

            Vector3 origin = firePoint.position;
            Vector3 fireDirection = firePoint.forward;

            // Apply accuracy and spread calculations here if needed
            Vector3 finalDirection = CalculateFinalDirection(fireDirection, targetDirection);

            string poolName = GetPoolName();
            Projectile projectile = poolManager.GetFromPool<Projectile>(poolName);
            projectile.transform.position = origin;
            projectile.Initialize(finalDirection, projectileSpeed, damage, gameObject.tag, poolName);
        }

        protected virtual Vector3 CalculateFinalDirection(Vector3 firePointDirection, Vector3 targetDirection)
        {
            // Override in derived classes for modifications
            return firePointDirection.normalized;
        }

        protected virtual Vector3 CalculateProjectileDirection(Vector2 direction2D)
        {
            // Convert 2D direction to 3D (XZ plane)
            return new Vector3(direction2D.x, 0f, direction2D.y).normalized;
        }

        protected virtual Vector3 Convert2DTo3D(Vector2 position2D, float yOffset = 0f) => new(position2D.x, yOffset, position2D.y);

        private string GetPoolName() => $"{weaponName}_{Strings.ProjectileTag}";
    }
}