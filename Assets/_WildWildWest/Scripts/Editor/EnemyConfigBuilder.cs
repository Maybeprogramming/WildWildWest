using UnityEditor;
using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Gameplay.Enemies;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Creates the enemy roster. All three entries are the same asset type: the boss
    /// differs only in its numbers, which is the point of the stats contract.
    /// </summary>
    public static class EnemyConfigBuilder
    {
        public static EnemyConfig BuildBandit() => Build(
            ProjectAssetPaths.BanditConfig,
            HealthBarStyle.RegularEnemy(),
            writer => writer
                .Text("displayName", "Bandit")
                .Float("maxHealth", 60f)
                .Float("attackDamage", 10f)
                .Float("attackInterval", 1.2f)
                .Float("attackRange", 2.2f)
                .Float("moveSpeed", 3.6f)
                .Float("bodyScale", 1f)
                .Color("bodyColor", new Color(0.66f, 0.26f, 0.20f)));

        public static EnemyConfig BuildBruiser() => Build(
            ProjectAssetPaths.BruiserConfig,
            HealthBarStyle.RegularEnemy(),
            writer => writer
                .Text("displayName", "Bruiser")
                .Float("maxHealth", 140f)
                .Float("attackDamage", 18f)
                .Float("attackInterval", 1.6f)
                .Float("attackRange", 2.6f)
                .Float("moveSpeed", 2.8f)
                .Float("bodyScale", 1.35f)
                .Color("bodyColor", new Color(0.45f, 0.33f, 0.16f)));

        public static EnemyConfig BuildBoss() => Build(
            ProjectAssetPaths.BossConfig,
            HealthBarStyle.Boss(),
            writer => writer
                .Text("displayName", "Sheriff Bones")
                .Float("maxHealth", 900f)
                .Float("attackDamage", 28f)
                .Float("attackInterval", 1.4f)
                .Float("attackRange", 3.4f)
                .Float("moveSpeed", 3.2f)
                .Float("bodyScale", 2.1f)
                .Color("bodyColor", new Color(0.16f, 0.14f, 0.20f)));

        public static void BuildAll()
        {
            BuildBandit();
            BuildBruiser();
            BuildBoss();
        }

        private static EnemyConfig Build(
            string assetPath,
            HealthBarStyle barStyle,
            System.Action<SerializedFieldWriter> writeCombat)
        {
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.EnemyConfigsFolder);

            bool isNew = AssetDatabase.LoadAssetAtPath<EnemyConfig>(assetPath) == null;

            EnemyConfig config = AssetDatabaseUtility.LoadOrCreate(
                assetPath,
                ScriptableObject.CreateInstance<EnemyConfig>);

            if (config == null) return null;

            using (var writer = new SerializedFieldWriter(config))
            {
                // Style is always rewritten so a schema change (bars on every enemy)
                // reaches assets that were generated before it existed.
                writer.Style("healthBar", barStyle);

                if (isNew) writeCombat(writer);
            }

            EditorUtility.SetDirty(config);
            return config;
        }
    }
}
