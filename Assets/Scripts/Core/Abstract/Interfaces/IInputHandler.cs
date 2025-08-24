using UnityEngine;

namespace Core
{
    public interface IInputHandler
    {
        Vector2 MovementInput { get; }
        Vector2 AimDirection { get; }
        bool FireInput { get; }
        bool WeaponSwitchInput { get; }
    }
}