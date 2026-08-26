using System.Collections.Generic;
using NUnit.Framework;
using WildWildWest.Core.Enemies;
using WildWildWest.Core.Waves;
using WildWildWest.Tests.EditMode.Doubles;

namespace WildWildWest.Tests.EditMode.Waves
{
    [TestFixture]
    public sealed class WaveRunnerTests
    {
        private FakeEnemySpawner spawner;
        private FakeEnemyStats bandit;
        private FakeEnemyStats boss;

        [SetUp]
        public void SetUp()
        {
            spawner = new FakeEnemySpawner();
            bandit = new FakeEnemyStats("Bandit");
            boss = new FakeEnemyStats("Boss");
        }

        [Test]
        public void Begin_WithoutTick_SpawnsNothing()
        {
            WaveRunner runner = Create(Wave(bandit, 2));

            runner.Begin();

            Assert.That(spawner.Spawned, Is.Empty);
        }

        [Test]
        public void Tick_BeforeDelayElapses_SpawnsNothing()
        {
            WaveRunner runner = Create(Wave(bandit, 2, delay: 5f));
            runner.Begin();

            runner.Tick(4f);

            Assert.That(spawner.Spawned, Is.Empty);
        }

        [Test]
        public void Tick_AfterDelay_StartsSpawning()
        {
            WaveRunner runner = Create(Wave(bandit, 2, delay: 5f));
            runner.Begin();

            runner.Tick(5f);
            runner.Tick(0f);

            Assert.That(spawner.Spawned.Count, Is.EqualTo(1));
        }

        [Test]
        public void Tick_RespectsSpawnInterval()
        {
            WaveRunner runner = Create(Wave(bandit, 3, spawnInterval: 1f));
            runner.Begin();
            runner.Tick(0f);
            runner.Tick(0f);

            runner.Tick(0.5f);

            Assert.That(spawner.Spawned.Count, Is.EqualTo(1));
        }

        [Test]
        public void Tick_WhenSpawnPointIsBusy_RetriesTheSameEnemy()
        {
            WaveRunner runner = Create(Wave(bandit, 1));
            spawner.RefuseSpawns = true;
            runner.Begin();
            runner.Tick(0f);
            runner.Tick(0f);

            spawner.RefuseSpawns = false;
            runner.Tick(1f);

            Assert.That(spawner.Spawned, Is.EqualTo(new IEnemyStats[] { bandit }));
        }

        [Test]
        public void Groups_SpawnInDeclaredOrder()
        {
            WaveRunner runner = Create(new FakeWaveDefinition().With(bandit, 2).With(boss, 1));
            runner.Begin();

            RunUntilIdle(runner);

            Assert.That(spawner.Spawned, Is.EqualTo(new IEnemyStats[] { bandit, bandit, boss }));
        }

        [Test]
        public void WaveStarted_ReportsOneBasedNumber()
        {
            var started = new List<int>();
            WaveRunner runner = Create(Wave(bandit, 1), Wave(boss, 1));
            runner.WaveStarted += started.Add;
            runner.Begin();

            PlayThroughWave(runner);
            PlayThroughWave(runner);

            Assert.That(started, Is.EqualTo(new[] { 1, 2 }));
        }

        [Test]
        public void NextWave_DoesNotStartWhileEnemiesAreAlive()
        {
            WaveRunner runner = Create(Wave(bandit, 2), Wave(boss, 1));
            runner.Begin();
            RunUntilIdle(runner);

            spawner.KillOne();
            RunUntilIdle(runner);

            Assert.That(runner.CurrentWaveNumber, Is.EqualTo(1));
        }

        [Test]
        public void NextWave_StartsAfterAFullClear()
        {
            WaveRunner runner = Create(Wave(bandit, 2), Wave(boss, 1));
            runner.Begin();
            RunUntilIdle(runner);

            spawner.KillAll();
            RunUntilIdle(runner);

            Assert.That(runner.CurrentWaveNumber, Is.EqualTo(2));
        }

        [Test]
        public void RemainingEnemies_CountsUnspawnedAndAlive()
        {
            WaveRunner runner = Create(Wave(bandit, 3, spawnInterval: 1f));
            runner.Begin();
            runner.Tick(0f);
            runner.Tick(0f);

            Assert.That(runner.RemainingEnemies, Is.EqualTo(3));
        }

        [Test]
        public void RemainingEnemies_DropsOnEachKill()
        {
            WaveRunner runner = Create(Wave(bandit, 3));
            runner.Begin();
            RunUntilIdle(runner);

            spawner.KillOne();

            Assert.That(runner.RemainingEnemies, Is.EqualTo(2));
        }

        [Test]
        public void AllWavesCleared_RaisedAfterTheLastWave()
        {
            int cleared = 0;
            WaveRunner runner = Create(Wave(bandit, 1));
            runner.AllWavesCleared += () => cleared++;
            runner.Begin();

            PlayThroughWave(runner);

            Assert.That(cleared, Is.EqualTo(1));
        }

        [Test]
        public void AllWavesCleared_RaisedImmediatelyWhenThereAreNoWaves()
        {
            int cleared = 0;
            WaveRunner runner = Create();
            runner.AllWavesCleared += () => cleared++;

            runner.Begin();

            Assert.That(cleared, Is.EqualTo(1));
        }

        [Test]
        public void IsFinished_TrueOnlyAfterTheRunEnds()
        {
            WaveRunner runner = Create(Wave(bandit, 1));
            runner.Begin();
            RunUntilIdle(runner);

            Assert.That(runner.IsFinished, Is.False);
        }

        [Test]
        public void Stop_ClearsTheArena()
        {
            WaveRunner runner = Create(Wave(bandit, 2));
            runner.Begin();
            RunUntilIdle(runner);

            runner.Stop();

            Assert.That(spawner.DespawnAllCallCount, Is.EqualTo(1));
        }

        [Test]
        public void Stop_HaltsFurtherSpawning()
        {
            WaveRunner runner = Create(Wave(bandit, 5, spawnInterval: 1f));
            runner.Begin();
            runner.Tick(0f);
            runner.Tick(0f);

            runner.Stop();
            RunUntilIdle(runner);

            Assert.That(spawner.Spawned.Count, Is.EqualTo(1));
        }

        [Test]
        public void Begin_CalledTwice_DoesNotRestartTheRun()
        {
            WaveRunner runner = Create(Wave(bandit, 1), Wave(boss, 1));
            runner.Begin();
            PlayThroughWave(runner);

            runner.Begin();

            Assert.That(runner.CurrentWaveNumber, Is.EqualTo(2));
        }

        private WaveRunner Create(params IWaveDefinition[] waves) => new WaveRunner(spawner, waves);

        private static FakeWaveDefinition Wave(
            IEnemyStats stats,
            int count,
            float delay = 0f,
            float spawnInterval = 0f) =>
            new FakeWaveDefinition { DelayBeforeStart = delay, SpawnInterval = spawnInterval }.With(stats, count);

        /// <summary>Ticks until the runner stops changing anything by itself.</summary>
        private static void RunUntilIdle(WaveRunner runner)
        {
            for (int i = 0; i < 64; i++) runner.Tick(1f);
        }

        /// <summary>Spawns the whole current wave and kills everything in it.</summary>
        private void PlayThroughWave(WaveRunner runner)
        {
            RunUntilIdle(runner);
            spawner.KillAll();
            RunUntilIdle(runner);
        }
    }
}
