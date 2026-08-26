using UnityEngine;

namespace WildWildWest.Core.Input
{
    /// <summary>
    /// Movement and camera intent, expressed as normalized axes. Consumers stay
    /// unaware of the Input System, keyboards or gamepads.
    /// </summary>
    public interface IMoveInput
    {
        /// <summary>Planar movement request, magnitude clamped to one.</summary>
        Vector2 Move { get; }

        /// <summary>Frame delta of the look request, in device units.</summary>
        Vector2 Look { get; }
    }
}
