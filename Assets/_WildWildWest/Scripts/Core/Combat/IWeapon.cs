namespace WildWildWest.Core.Combat
{
    /// <summary>
    /// A weapon the player can hold. Ranged and melee implementations are fully
    /// interchangeable: the holder only ever calls <see cref="TryAttack"/>.
    /// </summary>
    public interface IWeapon
    {
        string DisplayName { get; }

        /// <summary>True when holding the attack button keeps firing.</summary>
        bool IsAutomatic { get; }

        bool IsReady { get; }

        /// <summary>Attacks if the cooldown allows it. Returns true when it fired.</summary>
        bool TryAttack();

        void Equip();

        void Unequip();
    }
}
