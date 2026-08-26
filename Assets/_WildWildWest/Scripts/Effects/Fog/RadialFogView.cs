using UnityEngine;
using WildWildWest.Core.Effects;

namespace WildWildWest.Effects.Fog
{
    /// <summary>
    /// Renders the arena fog dome. The arena center is this transform's position,
    /// and every visual value comes from <see cref="FogSettings"/>, so no parameter
    /// is stored twice. Shader values are pushed through a property block, which
    /// leaves the shared material asset untouched.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshRenderer))]
    [AddComponentMenu("Wild Wild West/Effects/Radial Fog View")]
    public sealed class RadialFogView : MonoBehaviour, IFogRadiusProvider
    {
        private const float SphereScalePadding = 1.05f;

        [SerializeField] private FogSettings settings;
        [SerializeField] private bool matchScaleToRadius = true;
        [SerializeField] private bool drawGizmos = true;

        private MeshRenderer meshRenderer;
        private MaterialPropertyBlock propertyBlock;

        public Vector3 Center => transform.position;

        public FogRadii Radii => settings != null ? settings.Radii : default;

        public FogSettings Settings
        {
            get => settings;
            set
            {
                if (settings == value) return;

                Unsubscribe();
                settings = value;
                Subscribe();
                Apply();
            }
        }

        /// <summary>Pushes the current settings to the renderer and resizes the dome.</summary>
        public void Apply()
        {
            if (settings == null) return;
            if (!TryCacheRenderer()) return;

            FogRadii radii = settings.Radii;

            if (matchScaleToRadius)
            {
                float diameter = radii.OuterDiameter * SphereScalePadding;
                transform.localScale = new Vector3(diameter, diameter, diameter);
            }

            meshRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetVector(RadialFogShaderIds.Center, Center);
            propertyBlock.SetFloat(RadialFogShaderIds.RadiusStart, radii.Start);
            propertyBlock.SetFloat(RadialFogShaderIds.Step1Offset, radii.FirstOffset);
            propertyBlock.SetFloat(RadialFogShaderIds.Step2Offset, radii.SecondOffset);
            propertyBlock.SetColor(RadialFogShaderIds.FogColor, settings.FogColor);
            propertyBlock.SetColor(RadialFogShaderIds.AmbientColor, settings.AmbientColor);
            propertyBlock.SetFloat(RadialFogShaderIds.AlphaFactor, settings.AlphaFactor);
            propertyBlock.SetFloat(RadialFogShaderIds.FogDensity, settings.FogDensity);
            propertyBlock.SetFloat(RadialFogShaderIds.UseMainLight, settings.UseMainLight ? 1f : 0f);
            propertyBlock.SetFloat(RadialFogShaderIds.ScatterStrength, settings.ScatterStrength);
            propertyBlock.SetFloat(RadialFogShaderIds.ScatterPower, settings.ScatterPower);
            meshRenderer.SetPropertyBlock(propertyBlock);
        }

        private bool TryCacheRenderer()
        {
            if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
            propertyBlock ??= new MaterialPropertyBlock();

            return meshRenderer != null;
        }

        private void Subscribe()
        {
            if (settings != null) settings.Changed += Apply;
        }

        private void Unsubscribe()
        {
            if (settings != null) settings.Changed -= Apply;
        }

        private void OnEnable()
        {
            Subscribe();
            Apply();
        }

        private void OnDisable() => Unsubscribe();

        private void OnValidate() => Apply();

        private void OnDrawGizmosSelected()
        {
            if (!drawGizmos || settings == null) return;

            FogRadii radii = settings.Radii;
            DrawCircle(radii.Start, new Color(0.2f, 0.8f, 0.2f, 0.7f));
            DrawCircle(radii.Middle, new Color(0.9f, 0.8f, 0.2f, 0.7f));
            DrawCircle(radii.Outer, new Color(0.9f, 0.3f, 0.2f, 0.7f));
        }

        private void DrawCircle(float radius, Color color)
        {
            const int segments = 64;

            if (radius < FogRadii.MinimumRadius) return;

            Gizmos.color = color;
            Vector3 center = Center;
            float step = 2f * Mathf.PI / segments;
            Vector3 previous = center + new Vector3(radius, 0f, 0f);

            for (int i = 1; i <= segments; i++)
            {
                float angle = step * i;
                Vector3 next = center + new Vector3(
                    Mathf.Cos(angle) * radius,
                    0f,
                    Mathf.Sin(angle) * radius);

                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}
