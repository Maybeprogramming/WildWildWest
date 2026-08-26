using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WildWildWest.Bootstrap;
using WildWildWest.Effects.Fog;
using WildWildWest.Gameplay.Cameras;
using WildWildWest.Gameplay.Player;
using WildWildWest.Gameplay.Spawning;
using WildWildWest.Gameplay.Waves;
using WildWildWest.Gameplay.Weapons;
using WildWildWest.UI.Hud;
using WildWildWest.UI.Screens;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Opens the generated arena and reports any serialized reference the builders
    /// failed to assign. Cheap insurance against a silent rename breaking the wiring.
    /// </summary>
    public static class PrototypeValidator
    {
        [MenuItem("Tools/Wild Wild West/Validate Arena Scene", priority = 60)]
        public static void ValidateArenaScene()
        {
            Scene scene = EditorSceneManager.OpenScene(ProjectAssetPaths.ArenaScene, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                Debug.LogError($"[PrototypeValidator] Could not open {ProjectAssetPaths.ArenaScene}.");
                return;
            }

            var problems = new List<string>();

            RequireSingle<GameBootstrapper>(problems);
            RequireSingle<ThirdPersonCameraRig>(problems);
            RequireSingle<HudRoot>(problems);
            RequireSingle<PlayerComposition>(problems);
            RequireSingle<RadialFogView>(problems);
            RequireSingle<SpawnPointProvider>(problems);
            RequireSingle<ArenaSpawner>(problems);
            RequireSingle<WaveDirector>(problems);
            RequireSingle<SpawnVfxPlayer>(problems);
            RequireSingle<NavMeshSurface>(problems);

            int endScreens = Object.FindObjectsByType<EndScreenView>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            if (endScreens != 2) problems.Add($"Expected exactly two EndScreenView in the scene, found {endScreens}.");

            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None))
            {
                if (behaviour == null) continue;
                if (!IsProjectComponent(behaviour)) continue;

                CollectUnassignedReferences(behaviour, problems);
            }

            CheckWeaponSlots(problems);
            CheckSpawnPoints(problems);
            CheckNavMesh(problems);
            CheckEnemyPrefab(problems);
            CheckWaves(problems);

            if (problems.Count == 0)
            {
                Debug.Log("[PrototypeValidator] Arena scene is fully wired.");
                return;
            }

            foreach (string problem in problems) Debug.LogWarning($"[PrototypeValidator] {problem}");
            Debug.LogError($"[PrototypeValidator] {problems.Count} problem(s) found in the arena scene.");
        }

        private static bool IsProjectComponent(MonoBehaviour behaviour) =>
            behaviour.GetType().Namespace?.StartsWith("WildWildWest", System.StringComparison.Ordinal) == true;

        private static void RequireSingle<T>(ICollection<string> problems) where T : Component
        {
            int count = Object.FindObjectsByType<T>(FindObjectsSortMode.None).Length;
            if (count != 1) problems.Add($"Expected exactly one {typeof(T).Name} in the scene, found {count}.");
        }

        private static void CollectUnassignedReferences(MonoBehaviour behaviour, ICollection<string> problems)
        {
            var serialized = new SerializedObject(behaviour);
            SerializedProperty property = serialized.GetIterator();

            while (property.NextVisible(enterChildren: true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                if (property.objectReferenceValue != null) continue;

                problems.Add($"{behaviour.GetType().Name}.{property.propertyPath} is not assigned.");
            }
        }

        private static void CheckWeaponSlots(ICollection<string> problems)
        {
            WeaponHolder holder = Object.FindFirstObjectByType<WeaponHolder>();
            if (holder == null)
            {
                problems.Add("No WeaponHolder in the scene.");
                return;
            }

            var serialized = new SerializedObject(holder);
            SerializedProperty slots = serialized.FindProperty("slots");

            if (slots == null || slots.arraySize < 2)
            {
                problems.Add($"WeaponHolder needs two weapon slots, found {slots?.arraySize ?? 0}.");
            }
        }

        private static void CheckSpawnPoints(ICollection<string> problems)
        {
            int count = Object.FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None).Length;
            if (count == 0) problems.Add("No spawn points in the scene.");
        }

        /// <summary>
        /// The enemy lives in a prefab rather than the scene, so the generic scene
        /// sweep never sees it.
        /// </summary>
        private static void CheckEnemyPrefab(ICollection<string> problems)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectAssetPaths.EnemyPrefab);
            if (prefab == null)
            {
                problems.Add($"Enemy prefab is missing at {ProjectAssetPaths.EnemyPrefab}.");
                return;
            }

            foreach (MonoBehaviour behaviour in prefab.GetComponentsInChildren<MonoBehaviour>(includeInactive: true))
            {
                if (behaviour == null || !IsProjectComponent(behaviour)) continue;

                CollectUnassignedReferences(behaviour, problems);
            }
        }

        /// <summary>
        /// Enemy references inside a wave live in nested serialized objects, which
        /// the top-level reference sweep does not reach.
        /// </summary>
        private static void CheckWaves(ICollection<string> problems)
        {
            WaveDirector director = Object.FindFirstObjectByType<WaveDirector>();
            if (director == null) return;

            var serialized = new SerializedObject(director);
            SerializedProperty waves = serialized.FindProperty("waves");

            if (waves == null || waves.arraySize == 0)
            {
                problems.Add("WaveDirector has no waves assigned.");
                return;
            }

            for (int i = 0; i < waves.arraySize; i++)
            {
                var wave = waves.GetArrayElementAtIndex(i).objectReferenceValue as WaveConfig;
                if (wave == null)
                {
                    problems.Add($"WaveDirector.waves[{i}] is not assigned.");
                    continue;
                }

                CheckWaveGroups(wave, problems);
            }
        }

        private static void CheckWaveGroups(WaveConfig wave, ICollection<string> problems)
        {
            var serialized = new SerializedObject(wave);
            SerializedProperty groups = serialized.FindProperty("groups");

            if (groups == null || groups.arraySize == 0)
            {
                problems.Add($"{wave.name} has no enemy groups.");
                return;
            }

            for (int i = 0; i < groups.arraySize; i++)
            {
                SerializedProperty enemy = groups.GetArrayElementAtIndex(i).FindPropertyRelative("enemy");
                if (enemy == null || enemy.objectReferenceValue == null)
                {
                    problems.Add($"{wave.name}.groups[{i}] has no enemy config.");
                }
            }
        }

        private static void CheckNavMesh(ICollection<string> problems)
        {
            NavMeshSurface surface = Object.FindFirstObjectByType<NavMeshSurface>();
            if (surface == null) return;

            if (surface.navMeshData == null) problems.Add("NavMeshSurface has no baked data.");
        }
    }
}
