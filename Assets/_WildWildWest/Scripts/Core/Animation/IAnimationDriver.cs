namespace WildWildWest.Core.Animation
{
    /// <summary>
    /// Everything gameplay code is allowed to say to an animation system.
    /// No consumer references <c>UnityEngine.Animator</c> directly, so characters
    /// stay playable while animation clips are still missing.
    /// </summary>
    public interface IAnimationDriver
    {
        /// <summary>Locomotion blend value in the 0..1 range.</summary>
        void SetLocomotion(float normalizedSpeed);

        void PlayAttack();

        void PlayHit();

        void PlayDeath();
    }
}
