using WildWildWest.Core.Enemies;

namespace WildWildWest.Core.Waves
{
    /// <summary>A number of identical enemies inside a wave.</summary>
    public interface IEnemyGroup
    {
        IEnemyStats Stats { get; }

        int Count { get; }
    }
}
