using System;

namespace WildWildWest.Core.Enemies
{
    /// <summary>
    /// Brings enemies into the arena. The wave logic drives this contract and stays
    /// free of pooling, NavMesh and prefab concerns.
    /// </summary>
    public interface IEnemySpawner
    {
        int AliveCount { get; }

        /// <summary>Spawns one enemy with the given stats. Returns false when no spawn point is usable.</summary>
        bool TrySpawn(IEnemyStats stats);

        void DespawnAll();

        /// <summary>Raised the moment an enemy's health reaches zero.</summary>
        event Action<IEnemyStats> EnemyDied;
    }
}
