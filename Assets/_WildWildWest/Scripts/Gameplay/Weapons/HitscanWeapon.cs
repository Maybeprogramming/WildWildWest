using System;
using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>Instant-hit firearm: one raycast from the aim source per shot.</summary>
    public sealed class HitscanWeapon : IWeapon
    {
        private readonly HitscanWeaponConfig config;
        private readonly WeaponContext context;
        private readonly WeaponCooldown cooldown;

        public HitscanWeapon(HitscanWeaponConfig config, in WeaponContext context)
        {
            this.config = config != null ? config : throw new ArgumentNullException(nameof(config));
            this.context = context;
            cooldown = new WeaponCooldown(context.Time, config.AttackInterval);
        }

        public string DisplayName => config.DisplayName;

        public bool IsAutomatic => config.IsAutomatic;

        public bool IsReady => cooldown.IsReady;

        public bool TryAttack()
        {
            if (context.AimSource == null) return false;
            if (!cooldown.TryConsume()) return false;

            Vector3 origin = context.AimSource.position;
            Vector3 direction = context.AimSource.forward;
            Vector3 muzzle = context.Muzzle != null ? context.Muzzle.position : origin;
            Vector3 endPoint = origin + direction * config.Range;

            bool blocked = Physics.Raycast(
                origin,
                direction,
                out RaycastHit hit,
                config.Range,
                context.HitMask,
                QueryTriggerInteraction.Ignore);

            if (blocked)
            {
                endPoint = hit.point;

                IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null && target.IsAlive) target.TakeDamage(config.Damage);

                context.Presentation.PlayImpact(hit.point, hit.normal);
            }

            context.Presentation.PlayShot(muzzle, endPoint);
            return true;
        }

        public void Equip() => cooldown.Reset();

        public void Unequip()
        {
        }
    }
}
