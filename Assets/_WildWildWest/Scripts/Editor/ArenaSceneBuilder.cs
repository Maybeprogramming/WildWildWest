using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using WildWildWest.Bootstrap;
using WildWildWest.Effects.Fog;
using WildWildWest.Gameplay.Cameras;
using WildWildWest.Gameplay.Enemies;
using WildWildWest.Gameplay.Navigation;
using WildWildWest.Gameplay.Player;
using WildWildWest.Gameplay.Spawning;
using WildWildWest.Gameplay.Waves;
using WildWildWest.UI.Hud;
using WildWildWest.UI.Screens;
using Object = UnityEngine.Object;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Generates the playable arena from primitives: ground, a ring of walls, the
    /// fog dome, spawn markers, the player, the camera rig, the HUD and the
    /// composition root. Running it again rebuilds the scene from scratch.
    /// </summary>
    public static class ArenaSceneBuilder
    {
        private const float GroundPlaneScale = 10f;
        private const float WallRadius = 44f;
        private const float WallHeight = 6f;
        private const float WallThickness = 1.5f;
        private const int WallSegments = 28;
        private const int SpawnPointCount = 8;

        /// <summary>Waves drive the arena now, so the spawner's own preview stays off.</summary>
        private const int PreviewEnemyCount = 0;

        /// <summary>
        /// Spawn ring sits on the fog's opaque radius, so enemies appear already
        /// hidden. The value comes from FogSettings, not a second constant.
        /// </summary>
        private static float SpawnRadius
        {
            get
            {
                FogSettings settings = AssetDatabase.LoadAssetAtPath<FogSettings>(ProjectAssetPaths.FogSettings);
                return settings != null ? settings.Radii.Outer : FogAssetBuilder.ArenaFogRadiusStart
                    + FogAssetBuilder.ArenaFogFirstStep
                    + FogAssetBuilder.ArenaFogSecondStep;
            }
        }

        public static void Build()
        {
            LayerSetup.EnsureLayers();
            FogAssetBuilder.BuildAll();
            AnimatorControllerBuilder.BuildAll();

            GameObject playerPrefab = PlayerPrefabBuilder.Build();
            EnemyConfigBuilder.BuildAll();
            GameObject enemyPrefab = EnemyPrefabBuilder.Build();
            WaveConfigBuilder.BuildAll();
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            NavMeshSurface surface = CreateEnvironment();
            CreateFogDome();
            SpawnPointProvider spawnPoints = CreateSpawnPoints();
            CreateEventSystem();

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = Vector3.zero;

            ThirdPersonCameraRig cameraRig = CreateCameraRig();
            HudBuildResult hud = HudBuilder.Build(null);
            ArenaSpawner spawner = CreateSpawner(enemyPrefab, spawnPoints);
            WaveDirector waveDirector = CreateWaveDirector();
            CreateBootstrapper(
                player.GetComponent<PlayerComposition>(),
                cameraRig,
                hud.Hud,
                spawner,
                waveDirector,
                hud.Victory,
                hud.Defeat);

            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.ScenesFolder);
            EditorSceneManager.SaveScene(scene, ProjectAssetPaths.ArenaScene);

            BakeNavMesh(surface);
            EditorSceneManager.SaveScene(scene, ProjectAssetPaths.ArenaScene);

            RegisterInBuildSettings();
        }

        private static void CreateLighting()
        {
            var lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(48f, 40f, 0f);

            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.94f, 0.82f);
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;

            RenderSettings.sun = light;
            RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.32f, 0.31f, 0.36f);
        }

        private static NavMeshSurface CreateEnvironment()
        {
            Material groundMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Ground.mat",
                new Color(0.62f, 0.51f, 0.34f));
            Material wallMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Wall.mat",
                new Color(0.36f, 0.28f, 0.22f));

            var environment = new GameObject("Environment");

            GameObject ground = PrimitiveFactory.CreateMesh(
                PrimitiveType.Plane, "Ground", environment.transform, groundMaterial, keepCollider: true);
            ground.transform.localScale = Vector3.one * GroundPlaneScale;

            GameObject walls = PrimitiveFactory.CreateEmpty("Walls", environment.transform);
            float segmentWidth = 2f * Mathf.PI * WallRadius / WallSegments * 1.08f;

            for (int i = 0; i < WallSegments; i++)
            {
                float angle = i * Mathf.PI * 2f / WallSegments;
                var position = new Vector3(Mathf.Cos(angle) * WallRadius, WallHeight * 0.5f, Mathf.Sin(angle) * WallRadius);

                GameObject wall = PrimitiveFactory.CreateMesh(
                    PrimitiveType.Cube, $"Wall_{i:00}", walls.transform, wallMaterial, keepCollider: true);
                wall.transform.position = position;
                wall.transform.rotation = Quaternion.LookRotation(new Vector3(position.x, 0f, position.z));
                wall.transform.localScale = new Vector3(segmentWidth, WallHeight, WallThickness);
            }

            // Built before the layer pass so rocks and trees end up on Ground too,
            // which is what makes the NavMesh carve around them and bullets stop on them.
            ObstacleBuilder.Build(environment.transform);

            PrimitiveFactory.SetLayerRecursively(environment, LayerSetup.LayerIndex(LayerSetup.Ground));

            NavMeshSurface surface = environment.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;

            var baker = environment.AddComponent<RuntimeNavMeshBaker>();
            using (var writer = new SerializedFieldWriter(baker)) writer.Reference("surface", surface);

            return surface;
        }

        private static void CreateFogDome()
        {
            Material fogMaterial = AssetDatabase.LoadAssetAtPath<Material>(ProjectAssetPaths.FogMaterial);
            FogSettings settings = AssetDatabase.LoadAssetAtPath<FogSettings>(ProjectAssetPaths.FogSettings);

            GameObject dome = PrimitiveFactory.CreateMesh(PrimitiveType.Sphere, "ArenaFogDome", null, fogMaterial);
            dome.transform.position = Vector3.zero;

            var view = dome.AddComponent<RadialFogView>();
            using (var writer = new SerializedFieldWriter(view))
            {
                writer
                    .Reference("settings", settings)
                    .Bool("matchScaleToRadius", true)
                    .Bool("drawGizmos", true);
            }

            view.Apply();
        }

        private static SpawnPointProvider CreateSpawnPoints()
        {
            var root = new GameObject("SpawnPoints");
            var points = new List<Object>(SpawnPointCount);

            for (int i = 0; i < SpawnPointCount; i++)
            {
                float angle = i * Mathf.PI * 2f / SpawnPointCount;
                var position = new Vector3(Mathf.Cos(angle) * SpawnRadius, 0f, Mathf.Sin(angle) * SpawnRadius);

                GameObject pointObject = PrimitiveFactory.CreateEmpty($"SpawnPoint_{i:00}", root.transform);
                pointObject.transform.position = position;
                pointObject.transform.rotation = Quaternion.LookRotation(-position.normalized);

                points.Add(pointObject.AddComponent<SpawnPoint>());
            }

            var provider = root.AddComponent<SpawnPointProvider>();
            using (var writer = new SerializedFieldWriter(provider))
            {
                writer
                    .ReferenceArray("points", points.ToArray())
                    .Float("visibleDotThreshold", 0.35f)
                    .Float("navMeshSampleRadius", 5f);
            }

            return provider;
        }

        private static ArenaSpawner CreateSpawner(GameObject enemyPrefab, SpawnPointProvider spawnPoints)
        {
            var root = new GameObject("EnemySpawner");
            GameObject poolParent = PrimitiveFactory.CreateEmpty("Pool", root.transform);

            var spawner = root.AddComponent<ArenaSpawner>();
            SpawnVfxPlayer spawnVfx = BuildSpawnVfx(root.transform);
            EnemyConfig bandit = AssetDatabase.LoadAssetAtPath<EnemyConfig>(ProjectAssetPaths.BanditConfig);

            using var writer = new SerializedFieldWriter(spawner);
            writer
                .Reference("enemyPrefab", enemyPrefab.GetComponent<EnemyComposition>())
                .Reference("poolParent", poolParent.transform)
                .Int("prewarmCount", 8)
                .Reference("spawnPoints", spawnPoints)
                .Float("corpseLifetime", 4f)
                .Int("previewSpawnCount", PreviewEnemyCount)
                .Reference("previewConfig", bandit)
                .Reference("spawnVfx", spawnVfx);

            return spawner;
        }

        private static SpawnVfxPlayer BuildSpawnVfx(Transform parent)
        {
            Material smokeMaterial = PrimitiveFactory.UnlitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Smoke.mat",
                new Color(0.45f, 0.42f, 0.38f, 0.7f));

            GameObject holder = PrimitiveFactory.CreateEmpty("SpawnSmoke", parent);
            var particles = holder.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = particles.main;
            main.duration = 1.4f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 1.2f;
            main.startSpeed = 1.6f;
            main.startSize = 1.4f;
            main.startColor = new Color(0.5f, 0.48f, 0.44f, 0.65f);
            main.gravityModifier = -0.15f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 64;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 18f;
            shape.radius = 0.35f;

            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(new Gradient
            {
                alphaKeys = new[]
                {
                    new GradientAlphaKey(0.7f, 0f),
                    new GradientAlphaKey(0f, 1f)
                },
                colorKeys = new[]
                {
                    new GradientColorKey(new Color(0.55f, 0.52f, 0.48f), 0f),
                    new GradientColorKey(new Color(0.35f, 0.33f, 0.3f), 1f)
                }
            });

            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = smokeMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            var player = holder.AddComponent<SpawnVfxPlayer>();
            using (var writer = new SerializedFieldWriter(player))
            {
                writer.Reference("particles", particles).Int("burstCount", 22);
            }

            return player;
        }

        private static ThirdPersonCameraRig CreateCameraRig()
        {
            var rigObject = new GameObject("CameraRig");

            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.SetParent(rigObject.transform, worldPositionStays: false);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 300f;
            camera.fieldOfView = 65f;
            cameraObject.AddComponent<AudioListener>();

            var rig = rigObject.AddComponent<ThirdPersonCameraRig>();
            using (var writer = new SerializedFieldWriter(rig))
            {
                writer
                    .Reference("cameraTransform", cameraObject.transform)
                    .Vector3("targetOffset", new Vector3(0f, 1.6f, 0f))
                    .Float("distance", 4.5f)
                    .Float("sensitivity", 0.15f)
                    .Float("minPitch", -35f)
                    .Float("maxPitch", 65f)
                    .Mask("obstacleMask", LayerSetup.MaskOf(LayerSetup.Ground));
            }

            return rig;
        }

        private static void CreateEventSystem()
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        private static WaveDirector CreateWaveDirector()
        {
            var root = new GameObject("WaveDirector");
            var director = root.AddComponent<WaveDirector>();

            // Loaded by path rather than reused from the builder: creating the scene
            // reimports freshly created assets, which leaves the earlier instances dangling.
            var waves = new Object[]
            {
                AssetDatabase.LoadAssetAtPath<WaveConfig>(ProjectAssetPaths.WaveOneConfig),
                AssetDatabase.LoadAssetAtPath<WaveConfig>(ProjectAssetPaths.WaveTwoConfig),
                AssetDatabase.LoadAssetAtPath<WaveConfig>(ProjectAssetPaths.WaveThreeConfig)
            };

            using var writer = new SerializedFieldWriter(director);
            writer.ReferenceArray("waves", waves).Bool("beginOnConstruct", false);

            return director;
        }

        private static void CreateBootstrapper(
            PlayerComposition player,
            ThirdPersonCameraRig cameraRig,
            HudRoot hud,
            ArenaSpawner spawner,
            WaveDirector waveDirector,
            EndScreenView victoryScreen,
            EndScreenView defeatScreen)
        {
            var bootstrapObject = new GameObject("GameBootstrapper");
            var bootstrapper = bootstrapObject.AddComponent<GameBootstrapper>();

            using var writer = new SerializedFieldWriter(bootstrapper);
            writer
                .Reference("player", player)
                .Reference("cameraRig", cameraRig)
                .Reference("hud", hud)
                .Reference("spawner", spawner)
                .Reference("waveDirector", waveDirector)
                .Reference("victoryScreen", victoryScreen)
                .Reference("defeatScreen", defeatScreen);
        }

        private static void BakeNavMesh(NavMeshSurface surface)
        {
            if (surface == null) return;

            surface.BuildNavMesh();

            if (surface.navMeshData == null)
            {
                Debug.LogWarning("[ArenaSceneBuilder] NavMesh bake produced no data; the runtime baker will handle it.");
                return;
            }

            AssetDatabase.DeleteAsset(ProjectAssetPaths.ArenaNavMesh);
            AssetDatabase.CreateAsset(surface.navMeshData, ProjectAssetPaths.ArenaNavMesh);
            AssetDatabase.SaveAssets();
        }

        private static void RegisterInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ProjectAssetPaths.ArenaScene, enabled: true)
            };

            foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
            {
                if (existing.path == ProjectAssetPaths.ArenaScene) continue;

                scenes.Add(new EditorBuildSettingsScene(existing.path, enabled: false));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
