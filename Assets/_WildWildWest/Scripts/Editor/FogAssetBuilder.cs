using UnityEditor;
using UnityEngine;
using WildWildWest.Effects.Fog;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Generates the fog material and the <see cref="FogSettings"/> asset the
    /// arena dome reads from.
    /// </summary>
    public static class FogAssetBuilder
    {
        /// <summary>
        /// Clear radius of the 60×60-ish arena, then two 8 m ramps so the fog is
        /// fully opaque at 40 m — the same ring the spawn points sit on.
        /// </summary>
        public const float ArenaFogRadiusStart = 24f;
        public const float ArenaFogFirstStep = 8f;
        public const float ArenaFogSecondStep = 8f;

        public static Material BuildMaterial()
        {
            Shader shader = Shader.Find(RadialFogShaderIds.ShaderName);
            if (shader == null)
            {
                Debug.LogError(
                    $"[FogAssetBuilder] Shader '{RadialFogShaderIds.ShaderName}' not found. " +
                    "Check that RadialFog.shader compiled without errors.");
                return null;
            }

            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.FogMaterialFolder);

            Material material = AssetDatabaseUtility.LoadOrCreate(
                ProjectAssetPaths.FogMaterial,
                () => new Material(shader) { name = "RadialFog" });

            if (material == null) return null;

            if (material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        public static FogSettings BuildSettings()
        {
            FogSettings settings = AssetDatabaseUtility.LoadOrCreate(
                ProjectAssetPaths.FogSettings,
                ScriptableObject.CreateInstance<FogSettings>);

            if (settings != null)
            {
                settings.SetRadii(ArenaFogRadiusStart, ArenaFogFirstStep, ArenaFogSecondStep);
                EditorUtility.SetDirty(settings);
            }

            return settings;
        }

        public static void BuildAll()
        {
            BuildMaterial();
            BuildSettings();
        }
    }
}
