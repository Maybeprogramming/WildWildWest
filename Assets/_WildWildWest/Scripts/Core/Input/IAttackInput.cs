using System;

namespace WildWildWest.Core.Input
{
    /// <summary>Combat intent, separated from movement so each consumer depends
    /// only on the part of the input it actually uses.</summary>
    public interface IAttackInput
    {
        bool IsAttackHeld { get; }

        event Action AttackPressed;

        event Action WeaponSwitchPressed;
    }
}
