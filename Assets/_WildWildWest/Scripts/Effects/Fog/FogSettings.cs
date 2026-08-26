using System;
using UnityEngine;
using WildWildWest.Core.Effects;

namespace WildWildWest.Effects.Fog
{
    /// <summary>
    /// Single source of truth for the radial fog appearance. Renderers and editor
    /// tools read from this asset instead of holding their own copies of the values.
    /// </summary>
    [CreateAssetMenu(
        fileName = "FogSettings",
        menuName = "Wild Wild West/Effects/Fog Settings",
        order = 0)]
    public sealed class FogSettings : ScriptableObject
    {
        private const float DefaultRadiusStart = 24f;
        private const float DefaultStepOffset = 6f;
        private const float DefaultAlphaFactor = 1f;
        private const float DefaultFogDensity = 1f;
        private const float DefaultScatterStrength = 1.5f;
        private const float DefaultScatterPower = 8f;

        [Header("Radial Geometry")]
        [SerializeField, Min(0f)] private float radiusStart = DefaultRadiusStart;
        [SerializeField, Min(0f)] private float firstStepOffset = DefaultStepOffset;
        [SerializeField, Min(0f)] private float secondStepOffset = DefaultStepOffset;

        [Header("Appearance")]
        [SerializeField, ColorUsage(showAlpha: true, hdr: true)]
        private Color fogColor = Color.white;
        [SerializeField] private Color ambientColor = new Color(0.25f, 0.25f, 0.32f, 1f);
        [SerializeField, Range(0f, 1f)] private float alphaFactor = DefaultAlphaFactor;
        [SerializeField, Range(0f, 5f)] private float fogDensity = DefaultFogDensity;

        [Header("Lighting")]
        [SerializeField] private bool useMainLight = true;
        [SerializeField, Range(0f, 5f)] private float scatterStrength = DefaultScatterStrength;
        [SerializeField, Range(1f, 32f)] private float scatterPower = DefaultScatterPower;

        /// <summary>Raised when the asset is edited so live views can refresh.</summary>
        public event Action Changed;

        public FogRadii Radii => new FogRadii(radiusStart, firstStepOffset, secondStepOffset);

        public Color FogColor => fogColor;

        public Color AmbientColor => ambientColor;

        public float AlphaFactor => alphaFactor;

        public float FogDensity => fogDensity;

        public bool UseMainLight => useMainLight;

        public float ScatterStrength => scatterStrength;

        public float ScatterPower => scatterPower;

        /// <summary>
        /// Overwrites the geometry values. Used by generator tools; gameplay code
        /// treats the asset as read-only.
        /// </summary>
        public void SetRadii(float start, float firstOffset, float secondOffset)
        {
            radiusStart = Mathf.Max(0f, start);
            firstStepOffset = Mathf.Max(0f, firstOffset);
            secondStepOffset = Mathf.Max(0f, secondOffset);
            RaiseChanged();
        }

        public void RaiseChanged() => Changed?.Invoke();

        private void OnValidate()
        {
            radiusStart = Mathf.Max(0f, radiusStart);
            firstStepOffset = Mathf.Max(0f, firstStepOffset);
            secondStepOffset = Mathf.Max(0f, secondStepOffset);
            scatterPower = Mathf.Max(1f, scatterPower);

            RaiseChanged();
        }
    }
}
