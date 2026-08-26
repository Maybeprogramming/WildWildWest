using System;
using System.Collections.Generic;
using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Time;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>
    /// Builds the player's weapons from their configs and keeps the visible model in
    /// sync with the equipped one. Knows nothing about concrete weapon kinds: each
    /// config creates its own instance.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Weapons/Weapon Holder")]
    public sealed class WeaponHolder : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private WeaponSlot[] slots = Array.Empty<WeaponSlot>();

        private WeaponSwitcher switcher;

        public IWeaponSwitcher Switcher => switcher;

        /// <summary>
        /// Creates the weapon instances. Called by the player composition root,
        /// which supplies the services weapons cannot resolve on their own.
        /// </summary>
        public void Construct(ITimeProvider time, Transform aimSource, IWeaponPresentation presentation)
        {
            if (time == null) throw new ArgumentNullException(nameof(time));

            var context = new WeaponContext(muzzle, aimSource, hitMask, time, presentation);
            var weapons = new List<IWeapon>(slots.Length);

            foreach (WeaponSlot slot in slots)
            {
                if (slot?.Config == null) continue;

                weapons.Add(slot.Config.CreateWeapon(context));
            }

            if (weapons.Count == 0)
            {
                Debug.LogError("[WeaponHolder] No weapon configs assigned; the player cannot attack.", this);
                return;
            }

            switcher = new WeaponSwitcher(weapons);
            switcher.CurrentChanged += OnCurrentChanged;
            RefreshVisibleModel();
        }

        private void OnCurrentChanged(IWeapon weapon) => RefreshVisibleModel();

        private void RefreshVisibleModel()
        {
            if (switcher == null) return;

            for (int i = 0; i < slots.Length; i++)
            {
                GameObject view = slots[i]?.View;
                if (view != null) view.SetActive(i == switcher.CurrentIndex);
            }
        }

        private void OnDestroy()
        {
            if (switcher != null) switcher.CurrentChanged -= OnCurrentChanged;
        }

        /// <summary>Pairs a weapon config with the placeholder model shown while it is equipped.</summary>
        [Serializable]
        public sealed class WeaponSlot
        {
            public WeaponConfig Config;
            public GameObject View;
        }
    }
}
