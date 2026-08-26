using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Gameplay.Weapons
{
    [CreateAssetMenu(
        fileName = "HitscanWeaponConfig",
        menuName = "Wild Wild West/Weapons/Hitscan Weapon",
        order = 0)]
    public sealed class HitscanWeaponConfig : WeaponConfig
    {
        [Header("Hitscan")]
        [SerializeField, Min(1f)] private float range = 60f;

        public float Range => range;

        public override IWeapon CreateWeapon(in WeaponContext context) => new HitscanWeapon(this, context);
    }
}
