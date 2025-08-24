using Core;
using UnityEngine;

namespace Components
{
    public class Health : MonoBehaviour, IDamageable
    {
        [Header("Health Settings")]
        [SerializeField] private int _maxHealth = 100;
        [SerializeField] private int _currentHealth;
        [SerializeField] private bool _isInvulnerable = false;
        [SerializeField] private float _invulnerabilityDuration = 0.5f;

        private float _invulnerabilityTimer = 0f;
        private EventSystem _eventSystem;

        public int MaxHealth => _maxHealth;
        public int CurrentHealth => _currentHealth;
        public bool IsAlive => _currentHealth > 0;
        public bool IsInvulnerable => _isInvulnerable;

        private void Awake() => _currentHealth = _maxHealth;

        private void Start() => _eventSystem = ServiceLocator.Get<EventSystem>();

        private void Update()
        {
            if (_isInvulnerable)
            {
                _invulnerabilityTimer -= Time.deltaTime;
                if (_invulnerabilityTimer <= 0f)
                    _isInvulnerable = false;
            }
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive || _isInvulnerable || damage <= 0)
                return;

            _currentHealth = Mathf.Max(0, _currentHealth - damage);

            // Trigger invulnerability
            if (_invulnerabilityDuration > 0f)
            {
                _isInvulnerable = true;
                _invulnerabilityTimer = _invulnerabilityDuration;
            }

            // Publish damage event
            if (gameObject.CompareTag(Strings.PlayerTag))
            {
                PlayerDamagedEvent damageEvent = new()
                {
                    Damage = damage,
                    Position = transform.position
                };
                _eventSystem?.Publish(damageEvent);

                if (!IsAlive)
                {
                    PlayerDeathEvent deathEvent = new() { Position = transform.position };
                    _eventSystem?.Publish(deathEvent);
                }
            }

            Debug.Log($"{gameObject.name} took {damage} damage. Health: {_currentHealth}/{_maxHealth}");
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0)
                return;

            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            Debug.Log($"{gameObject.name} healed {amount}. Health: {_currentHealth}/{_maxHealth}");
        }

        public void SetMaxHealth(int newMaxHealth)
        {
            _maxHealth = Mathf.Max(1, newMaxHealth);
            _currentHealth = Mathf.Min(_currentHealth, _maxHealth);
        }

        public void RestoreFullHealth() => _currentHealth = _maxHealth;

        public float GetHealthPercentage() => _maxHealth > 0 ? (float)_currentHealth / _maxHealth : 0f;
    }
}