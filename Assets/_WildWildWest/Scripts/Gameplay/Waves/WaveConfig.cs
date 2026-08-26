using System;
using System.Collections.Generic;
using UnityEngine;
using WildWildWest.Core.Enemies;
using WildWildWest.Core.Waves;
using WildWildWest.Gameplay.Enemies;

namespace WildWildWest.Gameplay.Waves
{
    /// <summary>
    /// One wave authored in the inspector. Groups spawn in the listed order, so
    /// putting the boss last is all it takes to make it the closing act.
    /// </summary>
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "Wild Wild West/Waves/Wave Config", order = 0)]
    public sealed class WaveConfig : ScriptableObject, IWaveDefinition
    {
        [Serializable]
        public sealed class EnemyGroup : IEnemyGroup
        {
            [SerializeField] private EnemyConfig enemy;
            [SerializeField, Min(1)] private int count = 1;

            public IEnemyStats Stats => enemy;

            public int Count => count;
        }

        [SerializeField] private string displayName = "Wave";
        [SerializeField, Min(0f)] private float delayBeforeStart = 4f;
        [SerializeField, Min(0f)] private float spawnInterval = 0.8f;
        [SerializeField] private EnemyGroup[] groups = Array.Empty<EnemyGroup>();

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;

        public float DelayBeforeStart => delayBeforeStart;

        public float SpawnInterval => spawnInterval;

        public IReadOnlyList<IEnemyGroup> Groups => groups;
    }
}
