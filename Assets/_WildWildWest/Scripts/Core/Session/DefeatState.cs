using System;

namespace WildWildWest.Core.Session
{
    /// <summary>The player died. The enter callback shows the defeat screen.</summary>
    public sealed class DefeatState : IGameState
    {
        private readonly Action onEnter;

        public DefeatState(Action onEnter) =>
            this.onEnter = onEnter ?? throw new ArgumentNullException(nameof(onEnter));

        public void Enter() => onEnter();

        public void Exit()
        {
        }
    }
}
