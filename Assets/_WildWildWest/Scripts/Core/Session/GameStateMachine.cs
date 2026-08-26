using System;

namespace WildWildWest.Core.Session
{
    /// <summary>
    /// Holds the current <see cref="IGameState"/> and is the only place allowed to
    /// switch it. Plain C#, so the transition rules are unit-tested without a scene.
    /// </summary>
    public sealed class GameStateMachine
    {
        public IGameState Current { get; private set; }

        public event Action<IGameState, IGameState> Transitioned;

        public void Start(IGameState initial)
        {
            if (initial == null) throw new ArgumentNullException(nameof(initial));
            if (Current != null) throw new InvalidOperationException("The state machine has already started.");

            Current = initial;
            Current.Enter();
        }

        public void TransitionTo(IGameState next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (ReferenceEquals(Current, next)) return;

            IGameState from = Current;
            from?.Exit();
            Current = next;
            Current.Enter();
            Transitioned?.Invoke(from, next);
        }
    }
}
