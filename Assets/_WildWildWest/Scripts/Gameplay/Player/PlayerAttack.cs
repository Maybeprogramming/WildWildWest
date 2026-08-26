using UnityEngine;
using WildWildWest.Core.Animation;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Input;
using WildWildWest.Gameplay.Weapons;

namespace WildWildWest.Gameplay.Player
{
    /// <summary>
    /// Connects attack input to whichever weapon is equipped. Contains no weapon
    /// logic of its own, so adding a weapon kind never touches this class.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Player/Player Attack")]
    public sealed class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private WeaponHolder weaponHolder;

        private IAttackInput input;
        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;

        public void Construct(IAttackInput input, IAnimationDriver animationDriver)
        {
            Unsubscribe();

            this.input = input;
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;

            Subscribe();
        }

        private IWeaponSwitcher Switcher => weaponHolder != null ? weaponHolder.Switcher : null;

        private void Update()
        {
            if (!isActiveAndEnabled || input == null) return;
            if (!input.IsAttackHeld) return;

            IWeapon current = Switcher?.Current;
            if (current == null || !current.IsAutomatic) return;

            Attack(current);
        }

        private void OnAttackPressed()
        {
            if (!isActiveAndEnabled) return;

            IWeapon current = Switcher?.Current;
            if (current == null) return;

            Attack(current);
        }

        private void OnWeaponSwitchPressed()
        {
            if (!isActiveAndEnabled) return;

            Switcher?.SwitchNext();
        }

        private void Attack(IWeapon weapon)
        {
            if (weapon.TryAttack()) animationDriver.PlayAttack();
        }

        private void Subscribe()
        {
            if (input == null) return;

            input.AttackPressed += OnAttackPressed;
            input.WeaponSwitchPressed += OnWeaponSwitchPressed;
        }

        private void Unsubscribe()
        {
            if (input == null) return;

            input.AttackPressed -= OnAttackPressed;
            input.WeaponSwitchPressed -= OnWeaponSwitchPressed;
        }

        private void OnDestroy() => Unsubscribe();
    }
}
