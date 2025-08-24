using UnityEngine;
using Weapons;

namespace Core.Player
{
    public class WeaponController : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] private Transform _firePoint;
        [SerializeField] private IWeapon[] _weapons;
        [SerializeField] private int _currentWeaponIndex = 0;

        private EventSystem _eventSystem;
        private IWeapon _currentWeapon;

        private void Awake()
        {
            // Set fire point to self if not assigned
            if (_firePoint == null)
                _firePoint = transform;

            // Initialize weapons array if empty
            if (_weapons == null || _weapons.Length == 0)
                InitializeDefaultWeapons();
        }

        private void Start()
        {
            _eventSystem = ServiceLocator.Get<EventSystem>();

            // Set initial weapon
            if (_weapons.Length > 0)
                SetCurrentWeapon(_currentWeaponIndex);
        }

        public void TryFire(Vector2 direction, Vector2 origin)
        {
            if (_currentWeapon != null && _currentWeapon.CanFire)
                _currentWeapon.Fire(direction, origin);
        }

        public void SwitchWeapon()
        {
            if (_weapons.Length <= 1)
                return;

            _currentWeaponIndex = (_currentWeaponIndex + 1) % _weapons.Length;
            SetCurrentWeapon(_currentWeaponIndex);
        }

        public void SwitchToWeapon(int weaponIndex)
        {
            if (weaponIndex >= 0 && weaponIndex < _weapons.Length)
            {
                _currentWeaponIndex = weaponIndex;
                SetCurrentWeapon(_currentWeaponIndex);
            }
        }

        public void ReloadCurrentWeapon() => _currentWeapon?.Reload();

        public string GetCurrentWeaponName() => _currentWeapon?.WeaponName ?? "None";

        public int GetCurrentWeaponIndex() => _currentWeaponIndex;

        public int GetWeaponCount() => _weapons?.Length ?? 0;

        public bool CanFire() => _currentWeapon?.CanFire ?? false;

        private void InitializeDefaultWeapons()
        {
            // Create default weapons programmatically
            SingleShotWeapon singleShotWeapon = gameObject.AddComponent<SingleShotWeapon>();
            BurstWeapon burstWeapon = gameObject.AddComponent<BurstWeapon>();

            _weapons = new IWeapon[] { singleShotWeapon, burstWeapon };
        }

        private void SetCurrentWeapon(int index)
        {
            if (index >= 0 && index < _weapons.Length)
            {
                _currentWeapon = _weapons[index];

                // Publish weapon switch event
                WeaponSwitchedEvent switchEvent = new()
                {
                    WeaponIndex = index,
                    WeaponName = _currentWeapon.WeaponName
                };
                _eventSystem?.Publish(switchEvent);

                Debug.Log($"Switched to weapon: {_currentWeapon.WeaponName}");
            }
        }
    }
}