using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>
    /// Shared weapon data plus the factory method that turns it into a live
    /// <see cref="IWeapon"/>. Adding a weapon kind means adding a subclass, never
    /// editing a switch statement in the holder.
    /// </summary>
    public abstract class WeaponConfig : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string displayName = "Weapon";

        [Header("Combat")]
        [SerializeField, Min(0f)] private float damage = 25f;
        [SerializeField, Min(0.05f)] private float attackInterval = 0.4f;
        [SerializeField] private bool isAutomatic;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;

        public float Damage => damage;

        /// <summary>Seconds between two attacks.</summary>
        public float AttackInterval => attackInterval;

        public bool IsAutomatic => isAutomatic;

        public abstract IWeapon CreateWeapon(in WeaponContext context);
    }
}
