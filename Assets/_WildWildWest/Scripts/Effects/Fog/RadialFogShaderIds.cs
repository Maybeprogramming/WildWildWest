using UnityEngine;

namespace WildWildWest.Effects.Fog
{
    /// <summary>
    /// Cached property identifiers for <c>WildWildWest/Effects/Fog/RadialFog</c>.
    /// Kept in one place so shader property names are never duplicated across components.
    /// </summary>
    public static class RadialFogShaderIds
    {
        public const string ShaderName = "WildWildWest/Effects/Fog/RadialFog";

        public static readonly int Center = Shader.PropertyToID("_Center");
        public static readonly int RadiusStart = Shader.PropertyToID("_RadiusStart");
        public static readonly int Step1Offset = Shader.PropertyToID("_Step1Offset");
        public static readonly int Step2Offset = Shader.PropertyToID("_Step2Offset");
        public static readonly int FogColor = Shader.PropertyToID("_FogColor");
        public static readonly int AmbientColor = Shader.PropertyToID("_AmbientColor");
        public static readonly int AlphaFactor = Shader.PropertyToID("_AlphaFactor");
        public static readonly int FogDensity = Shader.PropertyToID("_FogDensity");
        public static readonly int UseMainLight = Shader.PropertyToID("_UseMainLight");
        public static readonly int ScatterStrength = Shader.PropertyToID("_ScatterStrength");
        public static readonly int ScatterPower = Shader.PropertyToID("_ScatterPower");
    }
}
