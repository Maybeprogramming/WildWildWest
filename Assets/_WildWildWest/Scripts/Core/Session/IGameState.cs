namespace WildWildWest.Core.Session
{
    /// <summary>One mode the run can be in. Enter and Exit are the only hooks.</summary>
    public interface IGameState
    {
        void Enter();

        void Exit();
    }
}
