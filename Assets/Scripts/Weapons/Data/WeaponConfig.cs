using UnityEngine;

namespace Core.Weapons
{
    [CreateAssetMenu(fileName = FileName, menuName = Strings.RootPath + FileName)]
    public class WeaponConfig : ScriptableObject
    {
        private const string FileName = nameof(WeaponConfig);

        [field: SerializeField] public BaseWeapon[] Weapons { get; private set; }
    }
}
