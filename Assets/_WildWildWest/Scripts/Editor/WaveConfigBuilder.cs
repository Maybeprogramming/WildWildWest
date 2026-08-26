using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using WildWildWest.Gameplay.Enemies;
using WildWildWest.Gameplay.Waves;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Creates the three waves of the run. Difficulty grows through numbers and
    /// enemy mix; each wave ends with a boss because groups spawn in order.
    /// </summary>
    public static class WaveConfigBuilder
    {
        private readonly struct GroupSpec
        {
            public GroupSpec(EnemyConfig enemy, int count)
            {
                Enemy = enemy;
                Count = count;
            }

            public EnemyConfig Enemy { get; }

            public int Count { get; }
        }

        public static WaveConfig[] BuildAll()
        {
            EnemyConfig bandit = EnemyConfigBuilder.BuildBandit();
            EnemyConfig bruiser = EnemyConfigBuilder.BuildBruiser();
            EnemyConfig boss = EnemyConfigBuilder.BuildBoss();

            return new[]
            {
                Build(
                    ProjectAssetPaths.WaveOneConfig,
                    "Wave 1",
                    delayBeforeStart: 4f,
                    spawnInterval: 1f,
                    new GroupSpec(bandit, 6),
                    new GroupSpec(boss, 1)),

                Build(
                    ProjectAssetPaths.WaveTwoConfig,
                    "Wave 2",
                    delayBeforeStart: 6f,
                    spawnInterval: 0.85f,
                    new GroupSpec(bandit, 8),
                    new GroupSpec(bruiser, 3),
                    new GroupSpec(boss, 1)),

                Build(
                    ProjectAssetPaths.WaveThreeConfig,
                    "Wave 3",
                    delayBeforeStart: 6f,
                    spawnInterval: 0.7f,
                    new GroupSpec(bandit, 10),
                    new GroupSpec(bruiser, 6),
                    new GroupSpec(boss, 2))
            };
        }

        private static WaveConfig Build(
            string assetPath,
            string displayName,
            float delayBeforeStart,
            float spawnInterval,
            params GroupSpec[] specs)
        {
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.WaveConfigsFolder);

            bool isNew = AssetDatabase.LoadAssetAtPath<WaveConfig>(assetPath) == null;

            WaveConfig config = AssetDatabaseUtility.LoadOrCreate(
                assetPath,
                ScriptableObject.CreateInstance<WaveConfig>);

            // Existing assets keep hand-tuned values across a rebuild.
            if (config == null || !isNew) return config;

            using (var writer = new SerializedFieldWriter(config))
            {
                writer
                    .Text("displayName", displayName)
                    .Float("delayBeforeStart", delayBeforeStart)
                    .Float("spawnInterval", spawnInterval);

                SerializedProperty groups = writer.Array("groups", specs.Length);
                if (groups != null) WriteGroups(groups, specs);
            }

            EditorUtility.SetDirty(config);
            return config;
        }

        private static void WriteGroups(SerializedProperty groups, IReadOnlyList<GroupSpec> specs)
        {
            for (int i = 0; i < specs.Count; i++)
            {
                SerializedProperty group = groups.GetArrayElementAtIndex(i);

                group.FindPropertyRelative("enemy").objectReferenceValue = specs[i].Enemy;
                group.FindPropertyRelative("count").intValue = specs[i].Count;
            }
        }
    }
}
