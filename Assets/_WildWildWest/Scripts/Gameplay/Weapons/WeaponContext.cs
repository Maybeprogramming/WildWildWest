using UnityEngine;
using WildWildWest.Core.Time;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>
    /// Everything a weapon needs from its owner, gathered once at construction so
    /// weapons never search the scene.
    /// </summary>
    public readonly struct WeaponContext
    {
        public WeaponContext(
            Transform muzzle,
            Transform aimSource,
            LayerMask hitMask,
            ITimeProvider time,
            IWeaponPresentation presentation)
        {
            Muzzle = muzzle;
            AimSource = aimSource;
            HitMask = hitMask;
            Time = time;
            Presentation = presentation ?? NullWeaponPresentation.Instance;
        }

        /// <summary>Where the shot visually starts. May be null.</summary>
        public Transform Muzzle { get; }

        /// <summary>Where the shot is aimed from, normally the camera.</summary>
        public Transform AimSource { get; }

        public LayerMask HitMask { get; }

        public ITimeProvider Time { get; }

        public IWeaponPresentation Presentation { get; }
    }
}
