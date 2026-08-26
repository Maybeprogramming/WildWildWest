using WildWildWest.Core.Time;

namespace WildWildWest.Tests.EditMode.Doubles
{
    /// <summary>Manually advanced clock, so timing tests never wait in real time.</summary>
    internal sealed class FakeTimeProvider : ITimeProvider
    {
        public float Time { get; private set; }

        public float DeltaTime { get; private set; }

        public void Advance(float seconds)
        {
            DeltaTime = seconds;
            Time += seconds;
        }
    }
}
