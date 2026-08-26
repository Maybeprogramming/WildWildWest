namespace WildWildWest.Core.Combat
{
    /// <summary>
    /// Anything a weapon can hurt. Weapons look for this interface and never for
    /// concrete player or enemy types.
    /// </summary>
    public interface IDamageable
    {
        bool IsAlive { get; }

        void TakeDamage(float amount);
    }
}
