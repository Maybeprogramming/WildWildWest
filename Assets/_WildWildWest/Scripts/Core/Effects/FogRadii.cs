using System;

namespace WildWildWest.Core.Effects
{
    /// <summary>
    /// Boundaries of the three-stage radial fog ramp, measured from the arena center.
    /// Alpha is zero inside <see cref="Start"/>, ramps up to <see cref="Middle"/>,
    /// and reaches full opacity at <see cref="Outer"/>.
    /// </summary>
    public readonly struct FogRadii : IEquatable<FogRadii>
    {
        public const float MinimumRadius = 0.01f;

        public FogRadii(float start, float firstOffset, float secondOffset)
        {
            Start = Math.Max(start, 0f);
            FirstOffset = Math.Max(firstOffset, 0f);
            SecondOffset = Math.Max(secondOffset, 0f);
        }

        public float Start { get; }

        public float FirstOffset { get; }

        public float SecondOffset { get; }

        public float Middle => Start + FirstOffset;

        /// <summary>Distance at which the fog becomes fully opaque.</summary>
        public float Outer => Start + FirstOffset + SecondOffset;

        /// <summary>Diameter of a sphere that fully encloses the fog volume.</summary>
        public float OuterDiameter => Math.Max(Outer, MinimumRadius) * 2f;

        public bool IsHidden(float distanceFromCenter) => distanceFromCenter >= Outer;

        public bool Equals(FogRadii other) =>
            Start.Equals(other.Start) &&
            FirstOffset.Equals(other.FirstOffset) &&
            SecondOffset.Equals(other.SecondOffset);

        public override bool Equals(object obj) => obj is FogRadii other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Start, FirstOffset, SecondOffset);

        public override string ToString() =>
            $"FogRadii(start: {Start}, middle: {Middle}, outer: {Outer})";
    }
}
