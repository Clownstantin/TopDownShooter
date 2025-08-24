using Core;
using UnityEngine;

namespace Weapons
{
    /// <summary>
    /// Projectile component for bullets and other projectiles
    /// </summary>
    public class Projectile : MonoBehaviour, IPoolable
    {
        [Header("Projectile Settings")]
        [SerializeField] private float _lifeTime = 5f;
        [SerializeField] private LayerMask _targetLayerMask = -1;

        private Vector3 _direction;
        private float _speed;
        private int _damage;
        private string _ownerTag;
        private float _spawnTime;
        private Rigidbody _rigidbody;
        private bool _isActive;

        public bool IsActive => _isActive;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            if (_rigidbody == null)
            {
                _rigidbody = gameObject.AddComponent<Rigidbody>();
                _rigidbody.useGravity = false;
                _rigidbody.freezeRotation = true;
            }
        }

        private void Update()
        {
            if (_isActive && Time.time >= _spawnTime + _lifeTime)
                OnDespawn();
        }

        private void OnTriggerEnter(Collider other)
        {
            // Don't hit owner
            if (other.CompareTag(_ownerTag))
                return;

            // Check if target is in valid layer
            if (!((_targetLayerMask.value & (1 << other.gameObject.layer)) != 0))
                return;

            // Apply damage
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage);

                // Publish enemy killed event if enemy died
                if (!damageable.IsAlive && other.CompareTag(Strings.EnemyTag))
                {
                    EventSystem eventSystem = ServiceLocator.Get<EventSystem>();
                    EnemyKilledEvent killedEvent = new()
                    {
                        Position = transform.position,
                        Score = 10 // Default score
                    };
                    eventSystem?.Publish(killedEvent);
                }
            }

            // Despawn projectile on hit
            OnDespawn();
        }

        public void Initialize(Vector3 direction, float speed, int damage, string ownerTag)
        {
            _direction = direction.normalized;
            _speed = speed;
            _damage = damage;
            _ownerTag = ownerTag;
            _spawnTime = Time.time;

            // Set velocity
            if (_rigidbody != null)
                _rigidbody.linearVelocity = _direction * _speed;

            // Rotate to face direction
            if (_direction != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(_direction);
        }

        public void OnSpawn()
        {
            _isActive = true;
            gameObject.SetActive(true);
        }

        public void OnDespawn()
        {
            _isActive = false;

            // Stop movement
            if (_rigidbody != null)
                _rigidbody.linearVelocity = Vector3.zero;

            // Return to pool 
            PoolManager poolManager = ServiceLocator.Get<PoolManager>();
            if (poolManager != null)
                poolManager.ReturnToPool("Projectiles", this);
            else
                gameObject.SetActive(false);
        }

        public void SetLifeTime(float lifeTime) => _lifeTime = lifeTime;

        public void SetTargetLayerMask(LayerMask layerMask) => _targetLayerMask = layerMask;
    }
}