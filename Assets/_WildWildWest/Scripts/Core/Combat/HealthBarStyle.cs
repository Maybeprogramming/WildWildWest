using System;
using UnityEngine;

namespace WildWildWest.Core.Combat
{
    /// <summary>
    /// Look of a health bar: size, colors and label. Authored once per owner — the
    /// player HUD, a bandit, the boss — and handed to the same bar widget, so the
    /// bar itself carries no knowledge of who it belongs to.
    /// </summary>
    [Serializable]
    public sealed class HealthBarStyle
    {
        [SerializeField] private Vector2 size = new Vector2(180f, 18f);
        [SerializeField] private Color fillColor = new Color(0.78f, 0.22f, 0.18f);
        [SerializeField] private Color backgroundColor = new Color(0f, 0f, 0f, 0.6f);
        [SerializeField] private Color labelColor = Color.white;
        [SerializeField, Min(1f)] private float fontSize = 12f;
        [SerializeField] private bool showsLabel = true;

        public HealthBarStyle()
        {
        }

        public HealthBarStyle(
            Vector2 size,
            Color fillColor,
            Color backgroundColor,
            Color labelColor,
            float fontSize,
            bool showsLabel)
        {
            this.size = size;
            this.fillColor = fillColor;
            this.backgroundColor = backgroundColor;
            this.labelColor = labelColor;
            this.fontSize = fontSize;
            this.showsLabel = showsLabel;
        }

        public Vector2 Size => size;

        public Color FillColor => fillColor;

        public Color BackgroundColor => backgroundColor;

        public Color LabelColor => labelColor;

        public float FontSize => fontSize;

        public bool ShowsLabel => showsLabel;

        /// <summary>
        /// Pixel width of the fill at the given normalized health. Image.Type.Filled
        /// is not used: without a sprite Unity ignores fillAmount, so the bar is
        /// sized through this value instead.
        /// </summary>
        public float FillWidth(float normalized)
        {
            float clamped = Math.Clamp(normalized, 0f, 1f);
            return size.x * clamped;
        }

        public static HealthBarStyle Hud() => new HealthBarStyle(
            new Vector2(420f, 34f),
            new Color(0.75f, 0.2f, 0.18f),
            new Color(0f, 0f, 0f, 0.55f),
            Color.white,
            fontSize: 22f,
            showsLabel: true);

        public static HealthBarStyle RegularEnemy() => new HealthBarStyle(
            new Vector2(110f, 16f),
            new Color(0.82f, 0.32f, 0.18f),
            new Color(0f, 0f, 0f, 0.7f),
            Color.white,
            fontSize: 11f,
            showsLabel: true);

        public static HealthBarStyle Boss() => new HealthBarStyle(
            new Vector2(240f, 28f),
            new Color(0.85f, 0.16f, 0.12f),
            new Color(0.08f, 0.04f, 0.02f, 0.8f),
            new Color(1f, 0.92f, 0.75f),
            fontSize: 16f,
            showsLabel: true);
    }
}
