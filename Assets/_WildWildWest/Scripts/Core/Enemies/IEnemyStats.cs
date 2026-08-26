using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Core.Enemies
{
    /// <summary>
    /// Everything that distinguishes one enemy kind from another. The boss is not a
    /// separate class, only a set of values behind this contract.
    /// </summary>
    public interface IEnemyStats
    {
        string DisplayName { get; }

        float MaxHealth { get; }

        float MoveSpeed { get; }

        float AttackDamage { get; }

        /// <summary>Seconds between two attacks.</summary>
        float AttackInterval { get; }

        /// <summary>Distance at which the enemy stops and starts attacking.</summary>
        float AttackRange { get; }

        /// <summary>Uniform scale applied to the body, which is how the boss looks bigger.</summary>
        float BodyScale { get; }

        Color BodyColor { get; }

        /// <summary>Size, colors and label of the bar above this kind of enemy.</summary>
        HealthBarStyle HealthBar { get; }
    }
}
