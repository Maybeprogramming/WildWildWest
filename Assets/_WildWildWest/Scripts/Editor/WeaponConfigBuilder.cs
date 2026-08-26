using UnityEditor;
using UnityEngine;
using WildWildWest.Gameplay.Weapons;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Creates the two starting weapon configs from the design brief: a firearm as
    /// the primary weapon and a blade as the secondary one.
    /// </summary>
    public static class WeaponConfigBuilder
    {
        public static HitscanWeaponConfig BuildRevolver()
        {
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.WeaponConfigsFolder);

            bool isNew = AssetDatabase.LoadAssetAtPath<HitscanWeaponConfig>(ProjectAssetPaths.RevolverConfig) == null;

            HitscanWeaponConfig config = AssetDatabaseUtility.LoadOrCreate(
                ProjectAssetPaths.RevolverConfig,
                ScriptableObject.CreateInstance<HitscanWeaponConfig>);

            if (config == null || !isNew) return config;

            using (var writer = new SerializedFieldWriter(config))
            {
                writer
                    .Text("displayName", "Revolver")
                    .Float("damage", 34f)
                    .Float("attackInterval", 0.35f)
                    .Bool("isAutomatic", false)
                    .Float("range", 70f);
            }

            EditorUtility.SetDirty(config);
            return config;
        }

        public static MeleeWeaponConfig BuildKnife()
        {
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.WeaponConfigsFolder);

            bool isNew = AssetDatabase.LoadAssetAtPath<MeleeWeaponConfig>(ProjectAssetPaths.KnifeConfig) == null;

            MeleeWeaponConfig config = AssetDatabaseUtility.LoadOrCreate(
                ProjectAssetPaths.KnifeConfig,
                ScriptableObject.CreateInstance<MeleeWeaponConfig>);

            if (config == null || !isNew) return config;

            using (var writer = new SerializedFieldWriter(config))
            {
                writer
                    .Text("displayName", "Bowie Knife")
                    .Float("damage", 55f)
                    .Float("attackInterval", 0.5f)
                    .Bool("isAutomatic", false)
                    .Float("reach", 1.5f)
                    .Float("radius", 1.2f);
            }

            EditorUtility.SetDirty(config);
            return config;
        }

        public static void BuildAll()
        {
            BuildRevolver();
            BuildKnife();
        }
    }
}
