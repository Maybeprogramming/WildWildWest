using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Gameplay.Weapons
{
    [CreateAssetMenu(
        fileName = "MeleeWeaponConfig",
        menuName = "Wild Wild West/Weapons/Melee Weapon",
        order = 1)]
    public sealed class MeleeWeaponConfig : WeaponConfig
    {
        [Header("Melee")]
        [SerializeField, Min(0f)] private float reach = 1.6f;
        [SerializeField, Min(0.1f)] private float radius = 1.1f;

        /// <summary>Distance from the attacker to the center of the damage sphere.</summary>
        public float Reach => reach;

        public float Radius => radius;

        public override IWeapon CreateWeapon(in WeaponContext context) => new MeleeWeapon(this, context);
    }
}
