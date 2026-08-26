using System;
using UnityEngine;
using WildWildWest.Core.Session;
using WildWildWest.Core.Waves;
using WildWildWest.Gameplay.Player;
using WildWildWest.Gameplay.Waves;
using WildWildWest.Infrastructure.Input;
using WildWildWest.UI.Screens;

namespace WildWildWest.Bootstrap
{
    /// <summary>
    /// Unity-side hand on <see cref="GameSession"/>. Listens for death and a full
    /// clear, then pauses the run and shows the matching screen.
    /// </summary>
    public sealed class GameFlow : IDisposable
    {
        private readonly GameSession session;
        private readonly IWaveRunner waves;
        private readonly PlayerDeathHandler death;
        private readonly WaveDirector waveDirector;
        private readonly CursorLocker cursor;
        private readonly EndScreenView victoryScreen;
        private readonly EndScreenView defeatScreen;

        public GameFlow(
            IWaveRunner waves,
            PlayerDeathHandler death,
            WaveDirector waveDirector,
            CursorLocker cursor,
            EndScreenView victoryScreen,
            EndScreenView defeatScreen)
        {
            this.waves = waves;
            this.death = death;
            this.waveDirector = waveDirector;
            this.cursor = cursor;
            this.victoryScreen = victoryScreen;
            this.defeatScreen = defeatScreen;

            victoryScreen?.Hide();
            defeatScreen?.Hide();

            var machine = new GameStateMachine();
            session = new GameSession(
                machine,
                new GameplayState(),
                new VictoryState(() => Finish(this.victoryScreen)),
                new DefeatState(() => Finish(this.defeatScreen)));

            if (this.waves != null) this.waves.AllWavesCleared += session.NotifyWavesCleared;
            if (this.death != null) this.death.Died += session.NotifyPlayerDied;

            session.Begin();
        }

        public void Dispose()
        {
            if (waves != null) waves.AllWavesCleared -= session.NotifyWavesCleared;
            if (death != null) death.Died -= session.NotifyPlayerDied;
        }

        private void Finish(EndScreenView screen)
        {
            waveDirector?.Stop();
            cursor?.Release();
            Time.timeScale = 0f;
            screen?.Show();
        }
    }
}
