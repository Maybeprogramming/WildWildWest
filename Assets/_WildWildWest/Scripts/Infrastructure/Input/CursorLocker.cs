using UnityEngine;

namespace WildWildWest.Infrastructure.Input
{
    /// <summary>Hides and locks the hardware cursor while the game is being played.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Input/Cursor Locker")]
    public sealed class CursorLocker : MonoBehaviour
    {
        [SerializeField] private bool lockOnEnable = true;

        public void Lock() => Apply(CursorLockMode.Locked, visible: false);

        public void Release() => Apply(CursorLockMode.None, visible: true);

        private void OnEnable()
        {
            if (lockOnEnable) Lock();
        }

        private void OnDisable() => Release();

        private static void Apply(CursorLockMode mode, bool visible)
        {
            Cursor.lockState = mode;
            Cursor.visible = visible;
        }
    }
}
