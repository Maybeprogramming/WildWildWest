using System.Collections.Generic;
using WildWildWest.Core.Enemies;
using WildWildWest.Core.Waves;

namespace WildWildWest.Tests.EditMode.Waves
{
    /// <summary>Wave description without a ScriptableObject asset behind it.</summary>
    internal sealed class FakeWaveDefinition : IWaveDefinition
    {
        private sealed class Group : IEnemyGroup
        {
            public Group(IEnemyStats stats, int count)
            {
                Stats = stats;
                Count = count;
            }

            public IEnemyStats Stats { get; }

            public int Count { get; }
        }

        private readonly List<IEnemyGroup> groups = new List<IEnemyGroup>();

        public FakeWaveDefinition(string displayName = "Wave") => DisplayName = displayName;

        public string DisplayName { get; }

        public float DelayBeforeStart { get; set; }

        public float SpawnInterval { get; set; }

        public IReadOnlyList<IEnemyGroup> Groups => groups;

        public FakeWaveDefinition With(IEnemyStats stats, int count)
        {
            groups.Add(new Group(stats, count));
            return this;
        }
    }
}
