using System;
using System.Collections.Generic;
using System.Linq;

namespace WildWildWest.Core.Combat
{
    /// <summary>
    /// Round-robin weapon selection. Pure logic, so switching order is unit tested
    /// without instantiating a player.
    /// </summary>
    public sealed class WeaponSwitcher : IWeaponSwitcher
    {
        private readonly IReadOnlyList<IWeapon> weapons;
        private int index;

        public WeaponSwitcher(IEnumerable<IWeapon> weapons)
        {
            if (weapons == null) throw new ArgumentNullException(nameof(weapons));

            this.weapons = weapons.Where(weapon => weapon != null).ToArray();
            if (this.weapons.Count == 0)
                throw new ArgumentException("At least one weapon is required.", nameof(weapons));

            Current.Equip();
        }

        public IWeapon Current => weapons[index];

        public int CurrentIndex => index;

        public int Count => weapons.Count;

        public event Action<IWeapon> CurrentChanged;

        public void SwitchNext()
        {
            if (weapons.Count < 2) return;

            Current.Unequip();
            index = (index + 1) % weapons.Count;
            Current.Equip();

            CurrentChanged?.Invoke(Current);
        }
    }
}
