using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Waves;

namespace WildWildWest.UI.Hud
{
    /// <summary>
    /// Composition root of the HUD. The game bootstrapper talks to this single entry
    /// point instead of reaching into individual widgets.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/UI/Hud Root")]
    public sealed class HudRoot : MonoBehaviour
    {
        [SerializeField] private HealthBarView healthBar;
        [SerializeField] private WeaponHudView weaponHud;
        [SerializeField] private WaveHudView waveHud;

        public void Construct(IHealth playerHealth, IWeaponSwitcher weaponSwitcher, IWaveRunner waveRunner)
        {
            if (healthBar != null) healthBar.Construct(playerHealth);
            if (weaponHud != null) weaponHud.Construct(weaponSwitcher);
            if (waveHud != null) waveHud.Construct(waveRunner);
        }
    }
}
