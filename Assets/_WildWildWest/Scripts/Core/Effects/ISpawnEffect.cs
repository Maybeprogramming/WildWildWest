using UnityEngine;

namespace WildWildWest.Core.Effects
{
    /// <summary>Plays a one-shot effect at a world position, typically a spawn puff.</summary>
    public interface ISpawnEffect
    {
        void PlayAt(Vector3 worldPosition);
    }
}
