using UnityEngine;

namespace Core
{
    public interface IWeapon
    {
        void Fire(Vector2 direction);
        bool CanFire { get; }
        string WeaponName { get; }
        float FireRate { get; }
        void Reload();
    }
}