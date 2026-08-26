using WildWildWest.Core.Time;

namespace WildWildWest.Infrastructure.Time
{
    /// <summary>
    /// Engine-backed clock handed to domain objects such as weapon cooldowns and
    /// wave timers, so those can run against a fake clock in tests.
    /// </summary>
    public sealed class UnityTimeProvider : ITimeProvider
    {
        public float Time => UnityEngine.Time.time;

        public float DeltaTime => UnityEngine.Time.deltaTime;
    }
}
