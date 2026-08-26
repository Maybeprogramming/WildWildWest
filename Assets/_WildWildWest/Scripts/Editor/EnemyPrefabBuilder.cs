using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using WildWildWest.Gameplay.Characters;
using WildWildWest.Gameplay.Enemies;
using WildWildWest.UI.Hud;
using Object = UnityEngine.Object;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Assembles the single enemy prefab used by every kind. Body size and color are
    /// applied at spawn time from the config, so one prefab covers bandits and the
    /// boss alike and the pool can hand the same instance to either.
    /// </summary>
    public static class EnemyPrefabBuilder
    {
        private const float CapsuleHeight = 2f;
        private const float CapsuleRadius = 0.4f;

        public static GameObject Build()
        {
            LayerSetup.EnsureLayers();
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.PrefabsFolder);
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.MaterialsFolder);

            Material bodyMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/EnemyBody.mat",
                new Color(0.66f, 0.26f, 0.20f));
            Material gearMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Gear.mat",
                new Color(0.18f, 0.16f, 0.14f));

            var root = new GameObject("Enemy");

            var body = root.AddComponent<CapsuleCollider>();
            body.center = new Vector3(0f, CapsuleHeight * 0.5f, 0f);
            body.height = CapsuleHeight;
            body.radius = CapsuleRadius;

            // Kinematic so the NavMeshAgent keeps full control while physics queries
            // still treat the enemy as a moving collider.
            var rigidbody = root.AddComponent<Rigidbody>();
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;

            NavMeshAgent agent = BuildAgent(root);
            GameObject view = BuildView(root.transform, bodyMaterial, gearMaterial, out Renderer bodyRenderer);
            Animator animator = view.GetComponent<Animator>();
            HealthBarView healthBar = HealthBarFactory.CreateWorld(
                root.transform,
                "HealthBar",
                includeLabel: TextMeshProSetup.EnsureEssentials(),
                localPosition: new Vector3(0f, CapsuleHeight + 0.55f, 0f));
            healthBar.gameObject.SetActive(false);

            var health = root.AddComponent<HealthComponent>();
            var animationDriver = root.AddComponent<MecanimAnimationDriver>();
            var hitReaction = root.AddComponent<HitReaction>();
            var bodyTint = root.AddComponent<BodyTint>();
            var chaser = root.AddComponent<NavMeshChaser>();
            var attacker = root.AddComponent<MeleeAttacker>();
            var deathHandler = root.AddComponent<EnemyDeathHandler>();
            var composition = root.AddComponent<EnemyComposition>();

            using (var writer = new SerializedFieldWriter(health)) writer.Float("maxHealth", 60f);
            using (var writer = new SerializedFieldWriter(animationDriver)) writer.Reference("animator", animator);
            using (var writer = new SerializedFieldWriter(hitReaction)) writer.Reference("health", health);
            using (var writer = new SerializedFieldWriter(bodyTint)) writer.ReferenceArray("targets", bodyRenderer);

            using (var writer = new SerializedFieldWriter(chaser))
            {
                writer.Reference("agent", agent).Float("repathInterval", 0.25f);
            }

            using (var writer = new SerializedFieldWriter(deathHandler))
            {
                writer
                    .Reference("health", health)
                    .Reference("chaser", chaser)
                    .Reference("hitbox", body)
                    .ReferenceArray("disableOnDeath", attacker, agent);
            }

            using (var writer = new SerializedFieldWriter(composition))
            {
                writer
                    .Reference("health", health)
                    .Reference("animationDriver", animationDriver)
                    .Reference("hitReaction", hitReaction)
                    .Reference("bodyTint", bodyTint)
                    .Reference("chaser", chaser)
                    .Reference("attacker", attacker)
                    .Reference("deathHandler", deathHandler)
                    .Reference("agent", agent)
                    .Reference("hitbox", body)
                    .Reference("view", view.transform)
                    .Reference("healthBar", healthBar);
            }

            PrimitiveFactory.SetLayerRecursively(root, LayerSetup.LayerIndex(LayerSetup.Enemy));

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, ProjectAssetPaths.EnemyPrefab);
            Object.DestroyImmediate(root);

            return prefab;
        }

        private static NavMeshAgent BuildAgent(GameObject root)
        {
            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = CapsuleRadius;
            agent.height = CapsuleHeight;
            agent.baseOffset = 0f;
            agent.speed = 3.6f;
            agent.acceleration = 14f;
            agent.angularSpeed = 720f;
            agent.stoppingDistance = 1.8f;
            agent.autoBraking = true;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;

            return agent;
        }

        private static GameObject BuildView(
            Transform parent,
            Material bodyMaterial,
            Material gearMaterial,
            out Renderer bodyRenderer)
        {
            GameObject view = PrimitiveFactory.CreateEmpty(PrimitiveFactory.ViewObjectName, parent);

            GameObject body = PrimitiveFactory.CreateMesh(
                PrimitiveType.Capsule, "Body", view.transform, bodyMaterial);
            body.transform.localPosition = new Vector3(0f, CapsuleHeight * 0.5f, 0f);
            body.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            bodyRenderer = body.GetComponent<MeshRenderer>();

            // Hat brim: reads as a bandit silhouette and shows which way it faces.
            GameObject brim = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cylinder, "HatBrim", view.transform, gearMaterial);
            brim.transform.localPosition = new Vector3(0f, 1.82f, 0f);
            brim.transform.localScale = new Vector3(0.72f, 0.02f, 0.72f);

            GameObject crown = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cylinder, "HatCrown", view.transform, gearMaterial);
            crown.transform.localPosition = new Vector3(0f, 1.94f, 0f);
            crown.transform.localScale = new Vector3(0.42f, 0.12f, 0.42f);

            GameObject nose = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cube, "Nose", view.transform, gearMaterial);
            nose.transform.localPosition = new Vector3(0f, 1.62f, 0.34f);
            nose.transform.localScale = new Vector3(0.1f, 0.1f, 0.14f);

            Animator animator = view.AddComponent<Animator>();
            animator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ProjectAssetPaths.EnemyAnimator);
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            return view;
        }
    }
}
