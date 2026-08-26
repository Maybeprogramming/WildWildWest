using UnityEngine;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>Silent presentation, used when a weapon has no effects wired up.</summary>
    public sealed class NullWeaponPresentation : IWeaponPresentation
    {
        public static readonly IWeaponPresentation Instance = new NullWeaponPresentation();

        private NullWeaponPresentation()
        {
        }

        public void PlayShot(Vector3 from, Vector3 to)
        {
        }

        public void PlayImpact(Vector3 point, Vector3 normal)
        {
        }
    }
}
