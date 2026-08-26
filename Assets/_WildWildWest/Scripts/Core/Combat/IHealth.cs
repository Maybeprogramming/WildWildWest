using System;

namespace WildWildWest.Core.Combat
{
    /// <summary>Read-only view of a hit point pool, for UI and game rules.</summary>
    public interface IHealth
    {
        float Current { get; }

        float Max { get; }

        /// <summary>Current value in the 0..1 range, for bars and shaders.</summary>
        float Normalized { get; }

        bool IsAlive { get; }

        /// <summary>Raised with (current, max) whenever the value changes.</summary>
        event Action<float, float> Changed;

        /// <summary>Raised exactly once per life, when the pool reaches zero.</summary>
        event Action Died;
    }
}
