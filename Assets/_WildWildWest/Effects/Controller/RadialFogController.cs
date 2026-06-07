using UnityEngine;

namespace WildWildWest.Effects.Fog
{
    [DisallowMultipleComponent]
    [ExecuteAlways]
    [AddComponentMenu("Wild Wild West/Fog/Radial Fog Controller")]
    public sealed class RadialFogController : MonoBehaviour
    {
        private const string ShaderName              = "WildWildWest/Effects/Fog/RadialFog";
        private const float  MinStageOffset          = 0.01f;
        private const float  DefaultRadiusStart      = 10f;
        private const float  DefaultStepOffset       = 5f;
        private const float  DefaultAlphaFactor      = 1f;
        private const float  DefaultFogDensity       = 1f;
        private const float  DefaultScatterStrength  = 1.5f;
        private const float  DefaultScatterPower     = 8f;
        private static readonly Color DefaultFogColor      = new Color(1f, 1f, 1f, 1f);
        private static readonly Color DefaultAmbientColor  = new Color(0.25f, 0.25f, 0.32f, 1f);

        [Header("Target")]
        [SerializeField] private Material targetMaterial;
        [SerializeField] private RadialFogSphereSetup setup;

        [Header("Radial Parameters")]
        [SerializeField] private Vector3 arenaCenter = Vector3.zero;
        [SerializeField, Min(0f)]  private float radiusStart = DefaultRadiusStart;
        [SerializeField, Min(0f)]  private float step1Offset = DefaultStepOffset;
        [SerializeField, Min(0f)]  private float step2Offset = DefaultStepOffset;

        [Header("Appearance")]
        [SerializeField, ColorUsage(showAlpha: true, hdr: true)]
        private Color fogColor = DefaultFogColor;
        [SerializeField] private Color ambientColor = DefaultAmbientColor;
        [SerializeField, Range(0f, 1f)] private float alphaFactor = DefaultAlphaFactor;
        [SerializeField, Range(0f, 5f)] private float fogDensity  = DefaultFogDensity;

        [Header("Lighting")]
        [SerializeField] private bool  useMainLight      = true;
        [SerializeField, Range(0f, 5f)]  private float scatterStrength = DefaultScatterStrength;
        [SerializeField, Range(1f, 32f)] private float scatterPower    = DefaultScatterPower;

        [Header("Gizmos")]
        [SerializeField] private bool drawGizmos = true;
        [SerializeField] private Color gizmoColorStage0 = new Color(0.2f, 0.8f, 0.2f, 0.6f);
        [SerializeField] private Color gizmoColorStage1 = new Color(0.8f, 0.8f, 0.2f, 0.6f);
        [SerializeField] private Color gizmoColorStage2 = new Color(0.8f, 0.4f, 0.2f, 0.6f);
        [SerializeField] private Color gizmoColorStage3 = new Color(0.8f, 0.2f, 0.2f, 0.6f);

        public Material TargetMaterial
        {
            get => targetMaterial;
            set
            {
                targetMaterial = value;
                ApplyToMaterial();
            }
        }

        public float OuterRadius => radiusStart + step1Offset + step2Offset;

        [ContextMenu("Apply Parameters to Material")]
        public void ApplyToMaterial()
        {
            if (targetMaterial == null) return;

            targetMaterial.SetVector(ShaderIds.Center,          arenaCenter);
            targetMaterial.SetFloat (ShaderIds.RadiusStart,      radiusStart);
            targetMaterial.SetFloat (ShaderIds.Step1Offset,      step1Offset);
            targetMaterial.SetFloat (ShaderIds.Step2Offset,      step2Offset);
            targetMaterial.SetColor (ShaderIds.FogColor,         fogColor);
            targetMaterial.SetColor (ShaderIds.AmbientColor,     ambientColor);
            targetMaterial.SetFloat (ShaderIds.AlphaFactor,      alphaFactor);
            targetMaterial.SetFloat (ShaderIds.FogDensity,       fogDensity);
            targetMaterial.SetFloat (ShaderIds.UseMainLight,     useMainLight ? 1f : 0f);
            targetMaterial.SetFloat (ShaderIds.ScatterStrength,  scatterStrength);
            targetMaterial.SetFloat (ShaderIds.ScatterPower,     scatterPower);
        }

        [ContextMenu("Auto-Find Material On ArenaFogSphere")]
        public void AutoFindMaterial()
        {
            GameObject sphere = GameObject.Find("ArenaFogSphere");
            if (sphere == null)
            {
                Debug.LogWarning("[RadialFogController] ArenaFogSphere not found in scene. Run setup helper first.", this);
                return;
            }

            MeshRenderer renderer = sphere.GetComponent<MeshRenderer>();
            if (renderer == null || renderer.sharedMaterial == null)
            {
                Debug.LogWarning("[RadialFogController] ArenaFogSphere has no material assigned.", this);
                return;
            }

            targetMaterial = renderer.sharedMaterial;
            ApplyToMaterial();
        }

        private static class ShaderIds
        {
            public static readonly int Center         = Shader.PropertyToID("_Center");
            public static readonly int RadiusStart    = Shader.PropertyToID("_RadiusStart");
            public static readonly int Step1Offset    = Shader.PropertyToID("_Step1Offset");
            public static readonly int Step2Offset    = Shader.PropertyToID("_Step2Offset");
            public static readonly int FogColor       = Shader.PropertyToID("_FogColor");
            public static readonly int AmbientColor   = Shader.PropertyToID("_AmbientColor");
            public static readonly int AlphaFactor    = Shader.PropertyToID("_AlphaFactor");
            public static readonly int FogDensity     = Shader.PropertyToID("_FogDensity");
            public static readonly int UseMainLight   = Shader.PropertyToID("_UseMainLight");
            public static readonly int ScatterStrength= Shader.PropertyToID("_ScatterStrength");
            public static readonly int ScatterPower   = Shader.PropertyToID("_ScatterPower");
        }

        private void OnEnable()
        {
            ApplyToMaterial();
            if (setup != null) setup.ArenaCenter = arenaCenter;
        }

        private void OnValidate()
        {
            radiusStart   = Mathf.Max(0f, radiusStart);
            step1Offset   = Mathf.Max(0f, step1Offset);
            step2Offset   = Mathf.Max(0f, step2Offset);
            alphaFactor   = Mathf.Clamp01(alphaFactor);
            fogDensity    = Mathf.Max(0f, fogDensity);
            scatterStrength = Mathf.Max(0f, scatterStrength);
            scatterPower    = Mathf.Max(1f, scatterPower);

            ApplyToMaterial();
        }

        private void Update()
        {
            if (setup != null && setup.ArenaCenter != arenaCenter)
            {
                arenaCenter = setup.ArenaCenter;
                ApplyToMaterial();
            }
        }

        private void OnDrawGizmos()
        {
            if (!drawGizmos) return;
            if (OuterRadius < MinStageOffset) return;

            float r0 = radiusStart;
            float r1 = radiusStart + step1Offset;
            float r2 = radiusStart + step1Offset + step2Offset;

            DrawCircle(arenaCenter, r0, gizmoColorStage1);
            DrawCircle(arenaCenter, r1, gizmoColorStage2);
            DrawCircle(arenaCenter, r2, gizmoColorStage3);
            DrawCenterMarker(arenaCenter, gizmoColorStage0);
        }

        private static void DrawCircle(Vector3 center, float radius, Color color)
        {
            const int segments = 64;
            Gizmos.color = color;
            Vector3 prev = center + new Vector3(radius, 0f, 0f);
            float step = (2f * Mathf.PI) / segments;
            for (int i = 1; i <= segments; i++)
            {
                float angle = step * i;
                Vector3 next = center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }

        private static void DrawCenterMarker(Vector3 center, Color color)
        {
            Gizmos.color = color;
            const float size = 1f;
            Gizmos.DrawLine(center + Vector3.up * size, center + Vector3.down * size);
            Gizmos.DrawLine(center + Vector3.left * size, center + Vector3.right * size);
            Gizmos.DrawLine(center + Vector3.forward * size, center + Vector3.back * size);
        }
    }
}
