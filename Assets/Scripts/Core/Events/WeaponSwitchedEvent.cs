namespace Core
{
    public struct WeaponSwitchedEvent : IGameEvent
    {
        public int WeaponIndex;
        public string WeaponName;
    }
}
