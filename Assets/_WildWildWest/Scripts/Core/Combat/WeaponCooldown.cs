using System;
using WildWildWest.Core.Time;

namespace WildWildWest.Core.Combat
{
    /// <summary>
    /// Rate-of-fire gate shared by every weapon. Depends on <see cref="ITimeProvider"/>
    /// rather than <c>UnityEngine.Time</c>, which makes the timing unit testable.
    /// </summary>
    public sealed class WeaponCooldown
    {
        private readonly ITimeProvider time;
        private float nextReadyTime;

        public WeaponCooldown(ITimeProvider time, float interval)
        {
            this.time = time ?? throw new ArgumentNullException(nameof(time));
            Interval = Math.Max(0f, interval);
            nextReadyTime = float.NegativeInfinity;
        }

        public float Interval { get; }

        public bool IsReady => time.Time >= nextReadyTime;

        /// <summary>
        /// Starts a new cooldown and reports whether it was allowed to start.
        /// </summary>
        public bool TryConsume()
        {
            if (!IsReady) return false;

            nextReadyTime = time.Time + Interval;
            return true;
        }

        public void Reset() => nextReadyTime = float.NegativeInfinity;
    }
}
