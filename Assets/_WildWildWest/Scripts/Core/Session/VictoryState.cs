using System;

namespace WildWildWest.Core.Session
{
    /// <summary>Every wave is cleared. The enter callback shows the victory screen.</summary>
    public sealed class VictoryState : IGameState
    {
        private readonly Action onEnter;

        public VictoryState(Action onEnter) =>
            this.onEnter = onEnter ?? throw new ArgumentNullException(nameof(onEnter));

        public void Enter() => onEnter();

        public void Exit()
        {
        }
    }
}
