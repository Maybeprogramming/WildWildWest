using UnityEngine;

namespace WildWildWest.Effects.Fog
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Fog/Radial Fog Sphere Setup")]
    public sealed class RadialFogSphereSetup : MonoBehaviour
    {
        private const string SphereName           = "ArenaFogSphere";
        private const string ShaderName           = "WildWildWest/Effects/Fog/RadialFog";
        private const string DefaultMaterialPath  = "Assets/_WildWildWest/Effects/Material/RadialFog.mat";
        private const float  SphereSizePadding    = 1.05f;
        private const float  MinStageOffset       = 0.01f;

        [Header("Mesh Target")]
        [SerializeField] private Material fogMaterial;

        [Header("Radial Parameters")]
        [SerializeField] private Vector3 arenaCenter = Vector3.zero;
        [SerializeField, Min(0f)]  private float radiusStart = 10f;
        [SerializeField, Min(0f)]  private float step1Offset = 5f;
        [SerializeField, Min(0f)]  private float step2Offset = 5f;

        public Material FogMaterial
        {
            get => fogMaterial;
            set => fogMaterial = value;
        }

        public Vector3 ArenaCenter
        {
            get => arenaCenter;
            set
            {
                arenaCenter = value;
                ApplyTransform();
                ApplyMaterialParams();
            }
        }

        public float RadiusStart
        {
            get => radiusStart;
            set
            {
                radiusStart = Mathf.Max(0f, value);
                ApplyTransform();
                ApplyMaterialParams();
            }
        }

        public float Step1Offset
        {
            get => step1Offset;
            set
            {
                step1Offset = Mathf.Max(0f, value);
                ApplyTransform();
                ApplyMaterialParams();
            }
        }

        public float Step2Offset
        {
            get => step2Offset;
            set
            {
                step2Offset = Mathf.Max(0f, value);
                ApplyTransform();
                ApplyMaterialParams();
            }
        }

        public float OuterRadius => radiusStart + step1Offset + step2Offset;

        [ContextMenu("Setup Fog Sphere in Scene")]
        public void SetupFogSphere()
        {
            EnsureMaterial();
            GameObject sphere = EnsureSphere();
            ApplyTransform();
            ApplyMaterialParams();

            Debug.Log($"[RadialFogSphereSetup] Sphere '{sphere.name}' ready at {arenaCenter} with outer radius {OuterRadius:F2}m", this);
        }

        [ContextMenu("Sync Material Parameters")]
        public void ApplyMaterialParams()
        {
            if (fogMaterial == null) return;

            fogMaterial.SetVector(ShaderIds.Center,      arenaCenter);
            fogMaterial.SetFloat(ShaderIds.RadiusStart,  radiusStart);
            fogMaterial.SetFloat(ShaderIds.Step1Offset,  step1Offset);
            fogMaterial.SetFloat(ShaderIds.Step2Offset,  step2Offset);
        }

        private static class ShaderIds
        {
            public static readonly int Center      = Shader.PropertyToID("_Center");
            public static readonly int RadiusStart = Shader.PropertyToID("_RadiusStart");
            public static readonly int Step1Offset = Shader.PropertyToID("_Step1Offset");
            public static readonly int Step2Offset = Shader.PropertyToID("_Step2Offset");
        }

        private void EnsureMaterial()
        {
            if (fogMaterial != null) return;

            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError($"[RadialFogSphereSetup] Shader '{ShaderName}' not found. Make sure RadialFog.shader compiled successfully.", this);
                return;
            }

            fogMaterial = new Material(shader) { name = "RadialFog" };
        }

        private GameObject EnsureSphere()
        {
            GameObject sphere = GameObject.Find(SphereName);
            if (sphere == null)
            {
                sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = SphereName;
            }

            Collider collider = sphere.GetComponent<Collider>();
            if (collider != null)
            {
                if (Application.isPlaying) Destroy(collider);
                else                       DestroyImmediate(collider);
            }

            MeshRenderer renderer = sphere.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sharedMaterial = fogMaterial;

            return sphere;
        }

        private void ApplyTransform()
        {
            Transform sphereTransform = FindSphereTransform();
            if (sphereTransform == null) return;

            sphereTransform.position = arenaCenter;

            float diameter = Mathf.Max(OuterRadius, MinStageOffset) * 2f * SphereSizePadding;
            sphereTransform.localScale = new Vector3(diameter, diameter, diameter);
        }

        private Transform FindSphereTransform()
        {
            GameObject sphere = GameObject.Find(SphereName);
            return sphere != null ? sphere.transform : null;
        }

        private void OnValidate()
        {
            radiusStart = Mathf.Max(0f, radiusStart);
            step1Offset = Mathf.Max(0f, step1Offset);
            step2Offset = Mathf.Max(0f, step2Offset);
        }

        private void Reset()
        {
            fogMaterial = null;
            arenaCenter = Vector3.zero;
            radiusStart = 10f;
            step1Offset = 5f;
            step2Offset = 5f;
        }
    }
}
