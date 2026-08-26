using System;
using System.Collections.Generic;
using WildWildWest.Core.Enemies;

namespace WildWildWest.Core.Waves
{
    /// <summary>
    /// Wave state machine. Plain C# driven by an injected delta time, so the whole
    /// progression — delays, trickled spawns, the "next wave only after a full
    /// clear" rule and victory — is covered by unit tests without a scene.
    /// </summary>
    public sealed class WaveRunner : IWaveRunner, IDisposable
    {
        /// <summary>Retry delay when every spawn point is momentarily unusable.</summary>
        private const float SpawnRetryInterval = 0.25f;

        private enum Phase
        {
            NotStarted,
            Delay,
            Running,
            Finished
        }

        private readonly IEnemySpawner spawner;
        private readonly IReadOnlyList<IWaveDefinition> waves;
        private readonly Queue<IEnemyStats> pending = new Queue<IEnemyStats>();

        private Phase phase = Phase.NotStarted;
        private int waveIndex = -1;
        private int aliveCount;
        private float timer;

        public WaveRunner(IEnemySpawner spawner, IReadOnlyList<IWaveDefinition> waves)
        {
            this.spawner = spawner ?? throw new ArgumentNullException(nameof(spawner));
            this.waves = waves ?? throw new ArgumentNullException(nameof(waves));

            this.spawner.EnemyDied += OnEnemyDied;
        }

        public int CurrentWaveNumber => waveIndex + 1;

        public int TotalWaves => waves.Count;

        public int RemainingEnemies => pending.Count + aliveCount;

        public bool IsFinished => phase == Phase.Finished;

        public event Action<int> WaveStarted;

        public event Action<int> WaveCleared;

        public event Action<int> RemainingEnemiesChanged;

        public event Action AllWavesCleared;

        public void Begin()
        {
            if (phase != Phase.NotStarted) return;

            if (waves.Count == 0)
            {
                Finish();
                return;
            }

            EnterDelay(0);
        }

        public void Tick(float deltaTime)
        {
            switch (phase)
            {
                case Phase.Delay:
                    TickDelay(deltaTime);
                    break;

                case Phase.Running:
                    TickSpawns(deltaTime);
                    if (RemainingEnemies == 0) CompleteWave();
                    break;
            }
        }

        public void Stop()
        {
            if (phase == Phase.Finished) return;

            phase = Phase.Finished;
            pending.Clear();
            aliveCount = 0;

            spawner.DespawnAll();
            RemainingEnemiesChanged?.Invoke(0);
        }

        public void Dispose() => spawner.EnemyDied -= OnEnemyDied;

        private void TickDelay(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f) return;

            StartWave();
        }

        private void TickSpawns(float deltaTime)
        {
            if (pending.Count == 0) return;

            timer -= deltaTime;
            if (timer > 0f) return;

            if (!spawner.TrySpawn(pending.Peek()))
            {
                timer = SpawnRetryInterval;
                return;
            }

            pending.Dequeue();
            aliveCount++;
            timer = CurrentWave.SpawnInterval;
        }

        private void EnterDelay(int index)
        {
            waveIndex = index;
            phase = Phase.Delay;
            timer = Math.Max(0f, CurrentWave.DelayBeforeStart);
        }

        private void StartWave()
        {
            pending.Clear();
            aliveCount = 0;

            foreach (IEnemyGroup group in CurrentWave.Groups)
            {
                if (group?.Stats == null) continue;

                for (int i = 0; i < group.Count; i++) pending.Enqueue(group.Stats);
            }

            if (pending.Count == 0)
            {
                CompleteWave();
                return;
            }

            phase = Phase.Running;
            timer = 0f;

            WaveStarted?.Invoke(CurrentWaveNumber);
            RemainingEnemiesChanged?.Invoke(RemainingEnemies);
        }

        private void CompleteWave()
        {
            WaveCleared?.Invoke(CurrentWaveNumber);

            if (waveIndex + 1 >= waves.Count)
            {
                Finish();
                return;
            }

            EnterDelay(waveIndex + 1);
        }

        private void Finish()
        {
            phase = Phase.Finished;

            AllWavesCleared?.Invoke();
        }

        private void OnEnemyDied(IEnemyStats stats)
        {
            if (phase != Phase.Running) return;
            if (aliveCount > 0) aliveCount--;

            RemainingEnemiesChanged?.Invoke(RemainingEnemies);
        }

        private IWaveDefinition CurrentWave => waves[waveIndex];
    }
}
