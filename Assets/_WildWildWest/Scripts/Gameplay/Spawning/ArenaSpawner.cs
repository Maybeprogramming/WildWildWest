using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Enemies;
using WildWildWest.Core.Spawning;
using WildWildWest.Core.Time;
using WildWildWest.Gameplay.Enemies;
using WildWildWest.Infrastructure.Pooling;

namespace WildWildWest.Gameplay.Spawning
{
    /// <summary>
    /// Puts pooled enemies onto spawn points and tracks who is still alive. Holds no
    /// wave rules: the wave runner drives it through <see cref="IEnemySpawner"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Spawning/Arena Spawner")]
    public sealed class ArenaSpawner : MonoBehaviour, IEnemySpawner
    {
        [Header("Pool")]
        [SerializeField] private EnemyComposition enemyPrefab;
        [SerializeField] private Transform poolParent;
        [SerializeField, Min(0)] private int prewarmCount = 8;

        [Header("Placement")]
        [SerializeField] private SpawnPointProvider spawnPoints;

        [Header("Corpses")]
        [SerializeField, Min(0f)] private float corpseLifetime = 4f;

        [Header("Preview")]
        [Tooltip("Enemies spawned on start before the wave system takes over. Set to 0 once waves drive the arena.")]
        [SerializeField, Min(0)] private int previewSpawnCount;
        [SerializeField] private EnemyConfig previewConfig;

        [Header("Presentation")]
        [SerializeField] private SpawnVfxPlayer spawnVfx;

        private readonly HashSet<EnemyComposition> alive = new HashSet<EnemyComposition>();
        private readonly HashSet<EnemyComposition> corpses = new HashSet<EnemyComposition>();

        private ITimeProvider time;
        private Transform target;
        private IDamageable targetDamageable;
        private Transform observer;
        private MonoBehaviourPool<EnemyComposition> pool;

        public int AliveCount => alive.Count;

        public event Action<IEnemyStats> EnemyDied;

        /// <param name="observer">Viewpoint used to keep spawns off screen.</param>
        public void Construct(
            ITimeProvider time,
            Transform target,
            IDamageable targetDamageable,
            Transform observer)
        {
            this.time = time;
            this.target = target;
            this.targetDamageable = targetDamageable;
            this.observer = observer;

            if (enemyPrefab == null)
            {
                Debug.LogError($"{nameof(ArenaSpawner)} has no enemy prefab assigned.", this);
                return;
            }

            pool = new MonoBehaviourPool<EnemyComposition>(
                enemyPrefab,
                poolParent != null ? poolParent : transform,
                prewarmCount);

            SpawnPreview();
        }

        public bool TrySpawn(IEnemyStats stats)
        {
            if (pool == null || stats == null) return false;

            ISpawnPointProvider provider = spawnPoints;
            if (provider == null || !provider.TryGetSpawnPosition(observer, out Vector3 position)) return false;

            EnemyComposition enemy = pool.Get();

            enemy.Died -= OnEnemyDied;
            enemy.Died += OnEnemyDied;
            enemy.Construct(stats, time, target, targetDamageable, position);
            spawnVfx?.PlayAt(position);

            alive.Add(enemy);
            return true;
        }

        public void DespawnAll()
        {
            if (pool == null) return;

            // Cancels pending corpse timers so nothing is released twice.
            StopAllCoroutines();

            var snapshot = new List<EnemyComposition>(alive);
            snapshot.AddRange(corpses);

            alive.Clear();
            corpses.Clear();

            foreach (EnemyComposition enemy in snapshot) Release(enemy);
        }

        private void SpawnPreview()
        {
            if (previewSpawnCount <= 0 || previewConfig == null) return;

            for (int i = 0; i < previewSpawnCount; i++) TrySpawn(previewConfig);
        }

        private void OnEnemyDied(EnemyComposition enemy)
        {
            if (!alive.Remove(enemy)) return;

            EnemyDied?.Invoke(enemy.Stats);

            if (corpseLifetime <= 0f)
            {
                Release(enemy);
                return;
            }

            corpses.Add(enemy);
            StartCoroutine(ReleaseAfterDelay(enemy));
        }

        private IEnumerator ReleaseAfterDelay(EnemyComposition enemy)
        {
            yield return new WaitForSeconds(corpseLifetime);

            corpses.Remove(enemy);
            Release(enemy);
        }

        private void Release(EnemyComposition enemy)
        {
            if (enemy == null || pool == null) return;

            enemy.Died -= OnEnemyDied;
            pool.Release(enemy);
        }
    }
}
