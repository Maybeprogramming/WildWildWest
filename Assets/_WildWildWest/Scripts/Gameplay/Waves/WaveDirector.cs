using System;
using UnityEngine;
using WildWildWest.Core.Enemies;
using WildWildWest.Core.Waves;

namespace WildWildWest.Gameplay.Waves
{
    /// <summary>
    /// The scene's hand on <see cref="WaveRunner"/>: owns the pure-C# runner, feeds
    /// it delta time and nothing else. All progression rules stay in the core.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Waves/Wave Director")]
    public sealed class WaveDirector : MonoBehaviour
    {
        [SerializeField] private WaveConfig[] waves = Array.Empty<WaveConfig>();
        [SerializeField] private bool beginOnConstruct = true;

        private WaveRunner runner;

        /// <summary>Available only after <see cref="Construct"/> has run.</summary>
        public IWaveRunner Runner => runner;

        public void Construct(IEnemySpawner spawner)
        {
            if (spawner == null) throw new ArgumentNullException(nameof(spawner));

            runner?.Dispose();
            runner = new WaveRunner(spawner, waves);

            if (beginOnConstruct) runner.Begin();
        }

        public void Begin() => runner?.Begin();

        public void Stop() => runner?.Stop();

        private void Update() => runner?.Tick(Time.deltaTime);

        private void OnDestroy() => runner?.Dispose();
    }
}
