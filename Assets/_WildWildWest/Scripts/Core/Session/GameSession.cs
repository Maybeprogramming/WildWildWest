using System;

namespace WildWildWest.Core.Session
{
    /// <summary>
    /// Owns the three run states and the rule that a finished run cannot change
    /// outcome: death after a clear, or a late wave-clear after death, is ignored.
    /// </summary>
    public sealed class GameSession
    {
        private readonly GameStateMachine machine;
        private readonly IGameState gameplay;
        private readonly IGameState victory;
        private readonly IGameState defeat;

        public GameSession(
            GameStateMachine machine,
            IGameState gameplay,
            IGameState victory,
            IGameState defeat)
        {
            this.machine = machine ?? throw new ArgumentNullException(nameof(machine));
            this.gameplay = gameplay ?? throw new ArgumentNullException(nameof(gameplay));
            this.victory = victory ?? throw new ArgumentNullException(nameof(victory));
            this.defeat = defeat ?? throw new ArgumentNullException(nameof(defeat));
        }

        public IGameState Current => machine.Current;

        public bool IsPlaying => ReferenceEquals(machine.Current, gameplay);

        public void Begin() => machine.Start(gameplay);

        public void NotifyPlayerDied()
        {
            if (!IsPlaying) return;

            machine.TransitionTo(defeat);
        }

        public void NotifyWavesCleared()
        {
            if (!IsPlaying) return;

            machine.TransitionTo(victory);
        }
    }
}
