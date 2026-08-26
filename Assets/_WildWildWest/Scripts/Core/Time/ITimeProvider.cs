namespace WildWildWest.Core.Time
{
    /// <summary>
    /// Abstracts the engine clock so cooldowns and timers can be unit tested
    /// without entering Play Mode.
    /// </summary>
    public interface ITimeProvider
    {
        /// <summary>Seconds since the game started, affected by time scale.</summary>
        float Time { get; }

        float DeltaTime { get; }
    }
}
