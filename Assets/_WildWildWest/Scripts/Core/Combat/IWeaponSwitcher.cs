using System;

namespace WildWildWest.Core.Combat
{
    /// <summary>Cycles through the weapons the player carries.</summary>
    public interface IWeaponSwitcher
    {
        IWeapon Current { get; }

        int CurrentIndex { get; }

        int Count { get; }

        void SwitchNext();

        /// <summary>Raised with the newly equipped weapon after a switch.</summary>
        event Action<IWeapon> CurrentChanged;
    }
}
