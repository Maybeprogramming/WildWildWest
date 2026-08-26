using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WildWildWest.Core.Input;

namespace WildWildWest.Infrastructure.Input
{
    /// <summary>
    /// The only type in the project that knows the Input System exists. Everything
    /// else depends on <see cref="IMoveInput"/> and <see cref="IAttackInput"/>,
    /// which keeps rebinding and device support out of gameplay code.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Input/Player Input Adapter")]
    public sealed class PlayerInputAdapter : MonoBehaviour, IMoveInput, IAttackInput
    {
        private InputSystem_Actions actions;

        public Vector2 Move => actions?.Player.Move.ReadValue<Vector2>() ?? Vector2.zero;

        public Vector2 Look => actions?.Player.Look.ReadValue<Vector2>() ?? Vector2.zero;

        public bool IsAttackHeld => actions?.Player.Attack.IsPressed() ?? false;

        public event Action AttackPressed;

        public event Action WeaponSwitchPressed;

        private void Awake() => actions = new InputSystem_Actions();

        private void OnEnable()
        {
            actions.Player.Enable();
            actions.Player.Attack.performed += OnAttackPerformed;
            actions.Player.SwitchWeapon.performed += OnSwitchWeaponPerformed;
        }

        private void OnDisable()
        {
            actions.Player.Attack.performed -= OnAttackPerformed;
            actions.Player.SwitchWeapon.performed -= OnSwitchWeaponPerformed;
            actions.Player.Disable();
        }

        private void OnDestroy()
        {
            actions?.Dispose();
            actions = null;
        }

        private void OnAttackPerformed(InputAction.CallbackContext context) => AttackPressed?.Invoke();

        private void OnSwitchWeaponPerformed(InputAction.CallbackContext context) => WeaponSwitchPressed?.Invoke();
    }
}
