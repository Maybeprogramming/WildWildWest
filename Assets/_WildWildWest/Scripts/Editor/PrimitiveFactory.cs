using UnityEditor;
using UnityEngine;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Builds the placeholder geometry the prototype runs on. Every mesh lives under
    /// a child object named <c>View</c>, so replacing a capsule with a real model is
    /// a matter of swapping that child; no component reference breaks.
    /// </summary>
    internal static class PrimitiveFactory
    {
        public const string ViewObjectName = "View";

        private const string LitShaderName = "Universal Render Pipeline/Lit";
        private const string UnlitShaderName = "Universal Render Pipeline/Unlit";

        public static GameObject CreateEmpty(string name, Transform parent, Vector3 localPosition = default)
        {
            var instance = new GameObject(name);
            instance.transform.SetParent(parent, worldPositionStays: false);
            instance.transform.localPosition = localPosition;

            return instance;
        }

        public static GameObject CreateMesh(
            PrimitiveType type,
            string name,
            Transform parent,
            Material material,
            bool keepCollider = false)
        {
            GameObject instance = GameObject.CreatePrimitive(type);
            instance.name = name;
            instance.transform.SetParent(parent, worldPositionStays: false);

            if (!keepCollider)
            {
                Collider collider = instance.GetComponent<Collider>();
                if (collider != null) Object.DestroyImmediate(collider);
            }

            if (material != null) instance.GetComponent<MeshRenderer>().sharedMaterial = material;

            return instance;
        }

        public static Material LitMaterial(string assetPath, Color color, float smoothness = 0.1f)
        {
            Material material = CreateMaterial(assetPath, LitShaderName, color);
            if (material == null) return null;

            material.SetFloat(SmoothnessId, smoothness);
            EditorUtility.SetDirty(material);

            return material;
        }

        public static Material UnlitMaterial(string assetPath, Color color) =>
            CreateMaterial(assetPath, UnlitShaderName, color);

        private static Material CreateMaterial(string assetPath, string shaderName, Color color)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError($"[PrimitiveFactory] Shader '{shaderName}' not found.");
                return null;
            }

            Material material = AssetDatabaseUtility.LoadOrCreate(assetPath, () => new Material(shader));
            if (material == null) return null;

            material.shader = shader;
            material.SetColor(BaseColorId, color);
            EditorUtility.SetDirty(material);

            return material;
        }

        public static void SetLayerRecursively(GameObject root, int layer)
        {
            if (layer < 0) return;

            root.layer = layer;
            foreach (Transform child in root.transform) SetLayerRecursively(child.gameObject, layer);
        }

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
    }
}
