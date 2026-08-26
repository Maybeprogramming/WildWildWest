using TMPro;
using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.UI.Hud
{
    /// <summary>Shows which weapon is equipped right now.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/UI/Weapon Hud View")]
    public sealed class WeaponHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private IWeaponSwitcher switcher;

        public void Construct(IWeaponSwitcher switcher)
        {
            Unsubscribe();

            this.switcher = switcher;

            Subscribe();
            Refresh();
        }

        private void Subscribe()
        {
            if (switcher != null) switcher.CurrentChanged += OnCurrentChanged;
        }

        private void Unsubscribe()
        {
            if (switcher != null) switcher.CurrentChanged -= OnCurrentChanged;
        }

        private void OnCurrentChanged(IWeapon weapon) => Refresh();

        private void Refresh()
        {
            if (label == null) return;

            label.text = switcher?.Current != null ? switcher.Current.DisplayName : string.Empty;
        }

        private void OnDestroy() => Unsubscribe();
    }
}
