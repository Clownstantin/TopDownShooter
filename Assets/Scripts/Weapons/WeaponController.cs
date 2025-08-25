using UnityEngine;

namespace Core.Weapons
{
    public class WeaponController : MonoBehaviour
    {
        [Header("Weapon Configuration")]
        [SerializeField] private WeaponConfig _weaponConfig;
        [SerializeField] private Transform _weaponPoint;
        [SerializeField] private int _currentWeaponIndex = 0;

        private EventSystem _eventSystem;
        private BaseWeapon[] _spawnedWeapons;
        private BaseWeapon _currentWeapon;

        private void Awake() => SpawnWeapons();

        private void Start()
        {
            _eventSystem = ServiceLocator.Get<EventSystem>();

            // Set initial weapon
            if (_spawnedWeapons != null && _spawnedWeapons.Length > 0)
                SetCurrentWeapon(_currentWeaponIndex);
        }

        public void TryFire(Vector2 direction)
        {
            if (_currentWeapon != null && _currentWeapon.CanFire)
                _currentWeapon.Fire(direction);
        }

        public void SwitchWeapon()
        {
            if (_spawnedWeapons == null || _spawnedWeapons.Length <= 1)
                return;

            _currentWeaponIndex = (_currentWeaponIndex + 1) % _spawnedWeapons.Length;
            SetCurrentWeapon(_currentWeaponIndex);
        }

        public void SwitchToWeapon(int weaponIndex)
        {
            if (_spawnedWeapons != null && weaponIndex >= 0 && weaponIndex < _spawnedWeapons.Length)
            {
                _currentWeaponIndex = weaponIndex;
                SetCurrentWeapon(_currentWeaponIndex);
            }
        }

        public void ReloadCurrentWeapon() => _currentWeapon?.Reload();

        public string GetCurrentWeaponName() => _currentWeapon?.WeaponName ?? "None";

        public BaseWeapon GetCurrentWeapon() => _currentWeapon;

        public int GetCurrentWeaponIndex() => _currentWeaponIndex;

        public int GetWeaponCount() => _spawnedWeapons?.Length ?? 0;

        public bool CanFire() => _currentWeapon?.CanFire ?? false;

        private void SpawnWeapons()
        {
            if (_weaponConfig == null)
            {
                Debug.LogError("No weapon config assigned to WeaponController!");
                return;
            }

            BaseWeapon[] weaponData = _weaponConfig.Weapons;
            if (weaponData == null || weaponData.Length == 0)
            {
                Debug.LogError("Weapon config has no weapons assigned!");
                return;
            }

            _spawnedWeapons = new BaseWeapon[weaponData.Length];

            for (int i = 0; i < weaponData.Length; i++)
            {
                if (weaponData[i] == null)
                {
                    Debug.LogWarning($"Weapon prefab at index {i} is null");
                    continue;
                }

                // Instantiate weapon as child of weapon point
                BaseWeapon weapon = Instantiate(weaponData[i], _weaponPoint);

                weapon.gameObject.SetActive(i == 0);
                _spawnedWeapons[i] = weapon;
            }
        }

        private void SetCurrentWeapon(int index)
        {
            if (_spawnedWeapons == null || index < 0 || index >= _spawnedWeapons.Length)
                return;

            // Disable current weapon
            if (_currentWeapon != null)
                _currentWeapon.gameObject.SetActive(false);

            // Enable new weapon
            _currentWeapon = _spawnedWeapons[index];
            if (_currentWeapon != null)
                _currentWeapon.gameObject.SetActive(true);

            // Publish weapon switch event
            WeaponSwitchedEvent switchEvent = new()
            {
                WeaponIndex = index,
                WeaponName = _currentWeapon?.WeaponName ?? "None"
            };
            _eventSystem?.Publish(switchEvent);

            Debug.Log($"Switched to weapon: {_currentWeapon?.WeaponName}");
        }
    }
}