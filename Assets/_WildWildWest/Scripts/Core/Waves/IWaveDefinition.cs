using System.Collections.Generic;

namespace WildWildWest.Core.Waves
{
    /// <summary>
    /// One wave as the runner sees it: who to spawn, in what order and how fast.
    /// </summary>
    public interface IWaveDefinition
    {
        string DisplayName { get; }

        /// <summary>Breathing room before the first enemy of this wave appears.</summary>
        float DelayBeforeStart { get; }

        /// <summary>Seconds between two spawns, so a wave arrives as a trickle, not a wall.</summary>
        float SpawnInterval { get; }

        /// <summary>Groups are spawned in order, which is how the boss ends up arriving last.</summary>
        IReadOnlyList<IEnemyGroup> Groups { get; }
    }
}
