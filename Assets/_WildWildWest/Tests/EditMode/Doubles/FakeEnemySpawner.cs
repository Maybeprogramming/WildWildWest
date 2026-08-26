using System;
using System.Collections.Generic;
using WildWildWest.Core.Enemies;

namespace WildWildWest.Tests.EditMode.Doubles
{
    /// <summary>
    /// Records what the wave runner asked for and lets a test kill enemies on demand.
    /// </summary>
    internal sealed class FakeEnemySpawner : IEnemySpawner
    {
        private readonly List<IEnemyStats> living = new List<IEnemyStats>();

        public List<IEnemyStats> Spawned { get; } = new List<IEnemyStats>();

        public int DespawnAllCallCount { get; private set; }

        /// <summary>When true, <see cref="TrySpawn"/> refuses, as it would with no free spawn point.</summary>
        public bool RefuseSpawns { get; set; }

        public int AliveCount => living.Count;

        public event Action<IEnemyStats> EnemyDied;

        public bool TrySpawn(IEnemyStats stats)
        {
            if (RefuseSpawns) return false;

            Spawned.Add(stats);
            living.Add(stats);
            return true;
        }

        public void DespawnAll()
        {
            DespawnAllCallCount++;
            living.Clear();
        }

        /// <summary>Kills the oldest living enemy and raises the event the runner listens to.</summary>
        public void KillOne()
        {
            if (living.Count == 0) throw new InvalidOperationException("Nothing to kill.");

            IEnemyStats victim = living[0];
            living.RemoveAt(0);

            EnemyDied?.Invoke(victim);
        }

        public void KillAll()
        {
            while (living.Count > 0) KillOne();
        }
    }
}
