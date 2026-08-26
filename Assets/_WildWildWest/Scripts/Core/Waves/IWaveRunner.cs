using System;

namespace WildWildWest.Core.Waves
{
    /// <summary>
    /// Drives the arena through its waves. The HUD and the game states listen here
    /// instead of watching the spawner.
    /// </summary>
    public interface IWaveRunner
    {
        /// <summary>One-based number of the wave in progress, zero before the first one starts.</summary>
        int CurrentWaveNumber { get; }

        int TotalWaves { get; }

        /// <summary>Enemies of the current wave still to be killed, spawned or not.</summary>
        int RemainingEnemies { get; }

        bool IsFinished { get; }

        event Action<int> WaveStarted;

        event Action<int> WaveCleared;

        event Action<int> RemainingEnemiesChanged;

        event Action AllWavesCleared;

        void Begin();

        /// <summary>Advances timers. Called once per frame by the Unity-side director.</summary>
        void Tick(float deltaTime);

        /// <summary>Halts the run and clears the arena, used on defeat and restart.</summary>
        void Stop();
    }
}
