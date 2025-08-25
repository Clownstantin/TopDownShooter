using Components;
using UnityEngine;

namespace Core.Enemies
{
    public abstract class BaseEnemy : MonoBehaviour, IEnemyAI, IPoolable
    {
        [Header("Enemy Settings")]
        [SerializeField] protected int maxHealth = 30;
        [SerializeField] protected float moveSpeed = 3f;
        [SerializeField] protected int contactDamage = 1;
        [SerializeField] protected int scoreValue = 10;

        protected Transform _target;
        protected Health _health;
        protected Movement _movement;
        protected EventSystem _eventSystem;
        protected bool _isActive;

        public Transform Target => _target;
        public virtual float DetectionRange => 50f; // Large range for top-down
        public bool IsActive => _isActive;

        protected virtual void Awake()
        {
            _health = GetComponent<Health>();
            _movement = GetComponent<Movement>();

            // Init components
            _health.SetMaxHealth(maxHealth);
            _movement.SetMoveSpeed(moveSpeed);
        }

        protected virtual void Start()
        {
            _eventSystem = ServiceLocator.Get<EventSystem>();

            // Subscribe to health events
            if (_health != null)
            {
                // We'll handle death in Update for now
            }
        }

        protected virtual void Update()
        {
            if (!_isActive || !_health.IsAlive)
            {
                if (_health != null && !_health.IsAlive)
                {
                    OnDeath();
                }
                return;
            }

            UpdateAI();
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            // Deal contact damage to player
            if (other.CompareTag(Strings.PlayerTag) && other.TryGetComponent(out Health playerHealth))
                playerHealth.TakeDamage(contactDamage);

            OnDeath();
        }

        public virtual void Initialize(Transform target)
        {
            _target = target;
            OnSpawn();
        }

        public abstract void UpdateAI();

        protected virtual void OnDeath()
        {
            // Publish enemy killed event
            EnemyKilledEvent killedEvent = new()
            {
                Position = transform.position,
                Score = scoreValue
            };
            _eventSystem?.Publish(killedEvent);

            OnDespawn();
        }

        public virtual void OnSpawn()
        {
            _isActive = true;
            gameObject.SetActive(true);

            if (_health != null)
                _health.RestoreFullHealth();
        }

        public virtual void OnDespawn()
        {
            _isActive = false;

            if (_movement != null)
                _movement.Stop();

            // Return to pool or deactivate
            PoolManager poolManager = ServiceLocator.Get<PoolManager>();
            if (poolManager != null)
            {
                poolManager.ReturnToPool($"{GetType().Name}_Pool", this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        protected float GetDistanceToTarget()
        {
            if (_target == null)
                return float.MaxValue;
            return Vector3.Distance(transform.position, _target.position);
        }

        protected Vector3 GetDirectionToTarget()
        {
            if (_target == null) return Vector3.zero;
            return (_target.position - transform.position).normalized;
        }

        protected bool IsTargetInRange() => GetDistanceToTarget() <= DetectionRange;
    }
}