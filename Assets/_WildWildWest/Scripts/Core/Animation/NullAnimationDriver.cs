namespace WildWildWest.Core.Animation
{
    /// <summary>
    /// Does nothing. Lets callers skip null checks when a character has no
    /// animator yet, and serves as the default in unit tests.
    /// </summary>
    public sealed class NullAnimationDriver : IAnimationDriver
    {
        public static readonly IAnimationDriver Instance = new NullAnimationDriver();

        private NullAnimationDriver()
        {
        }

        public void SetLocomotion(float normalizedSpeed)
        {
        }

        public void PlayAttack()
        {
        }

        public void PlayHit()
        {
        }

        public void PlayDeath()
        {
        }
    }
}
