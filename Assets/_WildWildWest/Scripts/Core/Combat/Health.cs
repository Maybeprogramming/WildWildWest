using System;

namespace WildWildWest.Core.Combat
{
    /// <summary>
    /// Hit point pool. Plain C# on purpose: the same class backs the player, every
    /// enemy and the boss, and is covered by unit tests without a scene.
    /// </summary>
    public sealed class Health : IHealth, IDamageable
    {
        private float current;
        private float max;

        public Health(float max)
        {
            if (max <= 0f) throw new ArgumentOutOfRangeException(nameof(max), max, "Max health must be positive.");

            this.max = max;
            current = max;
        }

        public float Current => current;

        public float Max => max;

        public float Normalized => max > 0f ? current / max : 0f;

        public bool IsAlive => current > 0f;

        public event Action<float, float> Changed;

        public event Action Died;

        public void TakeDamage(float amount)
        {
            if (amount <= 0f) return;
            if (!IsAlive) return;

            SetCurrent(current - amount);

            if (!IsAlive) Died?.Invoke();
        }

        public void Heal(float amount)
        {
            if (amount <= 0f) return;
            if (!IsAlive) return;

            SetCurrent(current + amount);
        }

        /// <summary>
        /// Refills the pool and optionally changes its capacity. Used when a pooled
        /// enemy is reused, so a fresh <see cref="Health"/> allocation is not needed.
        /// </summary>
        public void Restore(float newMax)
        {
            if (newMax <= 0f) throw new ArgumentOutOfRangeException(nameof(newMax), newMax, "Max health must be positive.");

            max = newMax;
            SetCurrent(newMax);
        }

        private void SetCurrent(float value)
        {
            float clamped = Math.Clamp(value, 0f, max);
            if (clamped.Equals(current)) return;

            current = clamped;
            Changed?.Invoke(current, max);
        }
    }
}
