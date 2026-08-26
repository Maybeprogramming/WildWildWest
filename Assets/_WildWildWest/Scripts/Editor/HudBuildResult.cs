using WildWildWest.UI.Hud;
using WildWildWest.UI.Screens;

namespace WildWildWest.EditorTools
{
    /// <summary>Everything <see cref="HudBuilder"/> places on the overlay canvas.</summary>
    internal sealed class HudBuildResult
    {
        public HudBuildResult(HudRoot hud, EndScreenView victory, EndScreenView defeat)
        {
            Hud = hud;
            Victory = victory;
            Defeat = defeat;
        }

        public HudRoot Hud { get; }

        public EndScreenView Victory { get; }

        public EndScreenView Defeat { get; }
    }
}
