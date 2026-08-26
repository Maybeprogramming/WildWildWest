using TMPro;
using UnityEngine;
using WildWildWest.Core.Waves;

namespace WildWildWest.UI.Hud
{
    /// <summary>Shows which wave is running and how many enemies are left in it.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/UI/Wave Hud View")]
    public sealed class WaveHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text waveLabel;
        [SerializeField] private TMP_Text enemiesLabel;
        [SerializeField] private string clearedText = "ALL WAVES CLEARED";

        private IWaveRunner runner;

        public void Construct(IWaveRunner runner)
        {
            Unsubscribe();

            this.runner = runner;

            Subscribe();
            Refresh();
        }

        private void Subscribe()
        {
            if (runner == null) return;

            runner.WaveStarted += OnWaveChanged;
            runner.RemainingEnemiesChanged += OnRemainingChanged;
            runner.AllWavesCleared += OnAllWavesCleared;
        }

        private void Unsubscribe()
        {
            if (runner == null) return;

            runner.WaveStarted -= OnWaveChanged;
            runner.RemainingEnemiesChanged -= OnRemainingChanged;
            runner.AllWavesCleared -= OnAllWavesCleared;
        }

        private void OnWaveChanged(int waveNumber) => Refresh();

        private void OnRemainingChanged(int remaining) => Refresh();

        private void OnAllWavesCleared()
        {
            if (waveLabel != null) waveLabel.text = clearedText;
            if (enemiesLabel != null) enemiesLabel.text = string.Empty;
        }

        private void Refresh()
        {
            if (runner == null)
            {
                if (waveLabel != null) waveLabel.text = string.Empty;
                if (enemiesLabel != null) enemiesLabel.text = string.Empty;
                return;
            }

            // Before the first wave starts there is nothing meaningful to count down.
            bool hasStarted = runner.CurrentWaveNumber > 0;

            if (waveLabel != null)
            {
                waveLabel.text = hasStarted
                    ? $"WAVE {runner.CurrentWaveNumber} / {runner.TotalWaves}"
                    : $"WAVE 1 / {runner.TotalWaves}";
            }

            if (enemiesLabel == null) return;

            enemiesLabel.text = hasStarted && runner.RemainingEnemies > 0
                ? $"ENEMIES {runner.RemainingEnemies}"
                : string.Empty;
        }
    }
}
