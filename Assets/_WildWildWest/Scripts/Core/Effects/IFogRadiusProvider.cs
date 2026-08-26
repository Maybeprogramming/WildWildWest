using UnityEngine;

namespace WildWildWest.Core.Effects
{
    /// <summary>
    /// Supplies the fog geometry to systems that must stay hidden behind it,
    /// such as enemy spawning. Consumers never touch the fog renderer directly.
    /// </summary>
    public interface IFogRadiusProvider
    {
        Vector3 Center { get; }

        FogRadii Radii { get; }
    }
}
