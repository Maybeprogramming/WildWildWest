using UnityEngine;
using WildWildWest.Core.Animation;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Time;

namespace WildWildWest.Gameplay.Enemies
{
    /// <summary>
    /// Hits the target whenever it is within reach and the cooldown allows it.
    /// Reuses the same <see cref="WeaponCooldown"/> as player weapons, so enemy and
    /// player rate-of-fire behave identically and are covered by the same tests.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Enemies/Melee Attacker")]
    public sealed class MeleeAttacker : MonoBehaviour
    {
        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;
        private WeaponCooldown cooldown;
        private Transform target;
        private IDamageable damageable;
        private float damage;
        private float range;

        public void Construct(
            ITimeProvider time,
            Transform target,
            IDamageable damageable,
            IAnimationDriver animationDriver,
            float damage,
            float attackInterval,
            float range)
        {
            this.target = target;
            this.damageable = damageable;
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;
            this.damage = damage;
            this.range = range;

            cooldown = new WeaponCooldown(time, attackInterval);
        }

        private void Update()
        {
            if (!isActiveAndEnabled) return;
            if (cooldown == null || target == null || damageable == null) return;
            if (!damageable.IsAlive) return;

            Vector3 offset = target.position - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude > range * range) return;
            if (!cooldown.TryConsume()) return;

            animationDriver.PlayAttack();
            damageable.TakeDamage(damage);
        }
    }
}
