using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Input;
using WildWildWest.Core.Time;
using WildWildWest.Gameplay.Characters;
using WildWildWest.Gameplay.Weapons;
using WildWildWest.Infrastructure.Input;

namespace WildWildWest.Gameplay.Player
{
    /// <summary>
    /// Composition root of the player prefab. Holds the concrete components as
    /// serialized fields and hands them to each other as interfaces, so no player
    /// component ever depends on another concrete class.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Player/Player Composition")]
    public sealed class PlayerComposition : MonoBehaviour
    {
        [Header("Input and Animation")]
        [SerializeField] private PlayerInputAdapter inputAdapter;
        [SerializeField] private MecanimAnimationDriver animationDriver;

        [Header("Behaviour")]
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerDeathHandler deathHandler;
        [SerializeField] private HitReaction hitReaction;

        [Header("Combat")]
        [SerializeField] private HealthComponent health;
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private PrimitiveWeaponPresentation weaponPresentation;

        [Header("Rig")]
        [SerializeField] private Transform cameraTarget;

        public IMoveInput MoveInput => inputAdapter;

        public IHealth Health => health != null ? health.Health : null;

        /// <summary>Target enemies hit. Exposed for the spawner, which must not know the concrete component.</summary>
        public IDamageable Damageable => health;

        /// <summary>Available only after <see cref="Construct"/> has run.</summary>
        public IWeaponSwitcher WeaponSwitcher => weaponHolder != null ? weaponHolder.Switcher : null;

        public PlayerDeathHandler DeathHandler => deathHandler;

        public Transform CameraTarget => cameraTarget != null ? cameraTarget : transform;

        /// <summary>
        /// Injects the services the prefab cannot resolve on its own.
        /// </summary>
        /// <param name="time">Clock used by weapon cooldowns.</param>
        /// <param name="aimSource">Camera transform the player aims and moves relative to.</param>
        public void Construct(ITimeProvider time, Transform aimSource)
        {
            if (weaponHolder != null) weaponHolder.Construct(time, aimSource, weaponPresentation);
            if (movement != null) movement.Construct(inputAdapter, animationDriver, aimSource);
            if (attack != null) attack.Construct(inputAdapter, animationDriver);
            if (deathHandler != null) deathHandler.Construct(animationDriver);
            if (hitReaction != null) hitReaction.Construct(animationDriver);
        }
    }
}
