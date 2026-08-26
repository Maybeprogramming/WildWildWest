using System;
using System.Collections.Generic;
using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>
    /// Close-quarters weapon: a sphere sweep in front of the attacker. Every target
    /// inside the sphere is hit once per swing.
    /// </summary>
    public sealed class MeleeWeapon : IWeapon
    {
        private const int MaxTargetsPerSwing = 16;

        private readonly MeleeWeaponConfig config;
        private readonly WeaponContext context;
        private readonly WeaponCooldown cooldown;
        private readonly Collider[] overlapBuffer = new Collider[MaxTargetsPerSwing];
        private readonly HashSet<IDamageable> hitThisSwing = new HashSet<IDamageable>();

        public MeleeWeapon(MeleeWeaponConfig config, in WeaponContext context)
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

            Vector3 forward = Vector3.ProjectOnPlane(context.AimSource.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < Mathf.Epsilon) forward = context.AimSource.forward;

            Vector3 origin = context.Muzzle != null ? context.Muzzle.position : context.AimSource.position;
            Vector3 center = origin + forward * config.Reach;

            int count = Physics.OverlapSphereNonAlloc(
                center,
                config.Radius,
                overlapBuffer,
                context.HitMask,
                QueryTriggerInteraction.Ignore);

            hitThisSwing.Clear();

            for (int i = 0; i < count; i++)
            {
                IDamageable target = overlapBuffer[i].GetComponentInParent<IDamageable>();
                if (target == null || !target.IsAlive) continue;
                if (!hitThisSwing.Add(target)) continue;

                target.TakeDamage(config.Damage);
                context.Presentation.PlayImpact(overlapBuffer[i].ClosestPoint(center), -forward);
            }

            context.Presentation.PlayShot(origin, center);
            return true;
        }

        public void Equip() => cooldown.Reset();

        public void Unequip() => hitThisSwing.Clear();
    }
}
