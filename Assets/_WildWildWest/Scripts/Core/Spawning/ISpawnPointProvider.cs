using UnityEngine;

namespace WildWildWest.Core.Spawning
{
    /// <summary>
    /// Chooses where the next enemy appears. Implementations decide how to keep the
    /// spawn hidden; callers only ask for a position.
    /// </summary>
    public interface ISpawnPointProvider
    {
        int Count { get; }

        /// <summary>
        /// Picks a spawn position, preferring points the observer cannot see.
        /// </summary>
        /// <param name="observer">Transform the spawn should stay hidden from, usually the camera.</param>
        bool TryGetSpawnPosition(Transform observer, out Vector3 position);
    }
}
