using UnityEngine;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>
    /// Visual feedback for an attack. Weapons describe what happened and never
    /// instantiate effects themselves, which keeps their logic testable and lets the
    /// primitive placeholders be swapped for real VFX without touching combat code.
    /// </summary>
    public interface IWeaponPresentation
    {
        void PlayShot(Vector3 from, Vector3 to);

        void PlayImpact(Vector3 point, Vector3 normal);
    }
}
