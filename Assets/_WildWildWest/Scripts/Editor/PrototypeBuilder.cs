using UnityEditor;
using UnityEngine;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Menu façade over the individual asset generators. Every entry point is a
    /// parameterless static method so it can also be driven from the command line:
    /// <c>Unity.exe -batchmode -quit -executeMethod WildWildWest.EditorTools.PrototypeBuilder.BuildAll</c>
    /// </summary>
    public static class PrototypeBuilder
    {
        private const string MenuRoot = "Tools/Wild Wild West/";

        [MenuItem(MenuRoot + "Build All", priority = 0)]
        public static void BuildAll()
        {
            LayerSetup.EnsureLayers();
            FogAssetBuilder.BuildAll();
            AnimatorControllerBuilder.BuildAll();
            WeaponConfigBuilder.BuildAll();
            EnemyConfigBuilder.BuildAll();
            WaveConfigBuilder.BuildAll();
            PlayerPrefabBuilder.Build();
            EnemyPrefabBuilder.Build();
            ArenaSceneBuilder.Build();

            Save();
            Debug.Log("[PrototypeBuilder] Build All finished.");
        }

        /// <summary>
        /// Imports TextMeshPro essentials. Kept as its own entry point because the
        /// import only becomes visible after the editor reloads.
        /// </summary>
        [MenuItem(MenuRoot + "Import TextMeshPro Essentials", priority = 1)]
        public static void ImportTextMeshProEssentials()
        {
            TextMeshProSetup.EnsureEssentials();

            Save();
        }

        [MenuItem(MenuRoot + "Build Arena Scene", priority = 20)]
        public static void BuildArenaScene()
        {
            ArenaSceneBuilder.Build();

            Save();
            Debug.Log("[PrototypeBuilder] Arena scene rebuilt.");
        }

        [MenuItem(MenuRoot + "Build Player Prefab", priority = 21)]
        public static void BuildPlayerPrefab()
        {
            PlayerPrefabBuilder.Build();

            Save();
            Debug.Log("[PrototypeBuilder] Player prefab rebuilt.");
        }

        [MenuItem(MenuRoot + "Build Enemy Prefab", priority = 22)]
        public static void BuildEnemyPrefab()
        {
            EnemyConfigBuilder.BuildAll();
            EnemyPrefabBuilder.Build();

            Save();
            Debug.Log("[PrototypeBuilder] Enemy prefab rebuilt.");
        }

        [MenuItem(MenuRoot + "Build Weapon Configs", priority = 23)]
        public static void BuildWeaponConfigs()
        {
            WeaponConfigBuilder.BuildAll();

            Save();
            Debug.Log("[PrototypeBuilder] Weapon configs are up to date.");
        }

        [MenuItem(MenuRoot + "Build Wave Configs", priority = 24)]
        public static void BuildWaveConfigs()
        {
            WaveConfigBuilder.BuildAll();

            Save();
            Debug.Log("[PrototypeBuilder] Wave configs are up to date.");
        }

        [MenuItem(MenuRoot + "Build Fog Assets", priority = 25)]
        public static void BuildFogAssets()
        {
            FogAssetBuilder.BuildAll();

            Save();
            Debug.Log("[PrototypeBuilder] Fog material and settings are up to date.");
        }

        [MenuItem(MenuRoot + "Build Animator Controllers", priority = 26)]
        public static void BuildAnimatorControllers()
        {
            AnimatorControllerBuilder.BuildAll();

            Save();
            Debug.Log("[PrototypeBuilder] Animator controllers are up to date.");
        }

        [MenuItem(MenuRoot + "Rebuild Animator Controllers (discard clips)", priority = 40)]
        public static void RebuildAnimatorControllers()
        {
            AnimatorControllerBuilder.BuildAll(overwriteExisting: true);

            Save();
            Debug.Log("[PrototypeBuilder] Animator controllers rebuilt from scratch.");
        }

        private static void Save()
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
