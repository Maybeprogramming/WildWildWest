using WildWildWest.Core.Combat;

namespace WildWildWest.Tests.EditMode.Doubles
{
    internal sealed class FakeWeapon : IWeapon
    {
        public FakeWeapon(string displayName) => DisplayName = displayName;

        public string DisplayName { get; }

        public bool IsAutomatic => false;

        public bool IsReady => true;

        public int EquipCount { get; private set; }

        public int UnequipCount { get; private set; }

        public int AttackCount { get; private set; }

        public bool TryAttack()
        {
            AttackCount++;
            return true;
        }

        public void Equip() => EquipCount++;

        public void Unequip() => UnequipCount++;
    }
}
