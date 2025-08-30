using UnityEngine;

namespace Core
{
    public interface IInputHandler
    {
        Vector2 MovementInput { get; }
        Vector2 RawAimInput { get; }
        bool FireInput { get; }
        bool WeaponSwitchInput { get; }
        bool IsUsingMovementForAim { get; }
    }
}